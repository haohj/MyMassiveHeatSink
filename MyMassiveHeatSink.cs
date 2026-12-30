using PeterHan.PLib.Options;
using TUNING;
using UnityEngine;

namespace MyMassiveHeatSink
{
    /// <summary>
    /// 本文件负责“自定义反熵热量中和器”的建筑定义与组件装配。
    /// 主要职责：
    /// 1) 定义建筑基础参数（尺寸、材料、动画、建造规则等）；
    /// 2) 绑定运行组件（温度组件、功耗组件、管道输入、逻辑端口等）；
    /// 3) 统一约束关键温度参数，避免触发游戏温度模拟断言。
    /// </summary>
    public class Patches
    {//反熵热量中和器修改
        /// <summary>
        /// ONI 建筑配置入口类：
        /// 由游戏在加载建筑时回调其各生命周期方法，
        /// 用于创建 BuildingDef 并向预制体挂载运行时组件。
        /// </summary>
        public class MassiveHeatSinkConfig : IBuildingConfig
        {
            /// <summary>
            /// 创建建筑定义（BuildingDef）。
            /// 这里定义的是“静态属性”，例如大小、材质、建造位置、功耗外观等。
            /// </summary>
            public override BuildingDef CreateBuildingDef()
            {
                // ===== 基础标识与外观 =====
                string id = ID;
                int width = 4;
                int height = 4;
                string anim = "massiveheatsink_kanim";
                // ===== 建造与耐久 =====
                int hitpoints = 100;
                float construction_time = 120f;
                float[] tier = BUILDINGS.CONSTRUCTION_MASS_KG.TIER5;
                string[] raw_METALS = MATERIALS.RAW_METALS;
                float melting_point = 2400f;
                BuildLocationRule build_location_rule = BuildLocationRule.OnFloor;
                // ===== 噪音与装饰 =====
                EffectorValues tier2 = NOISE_POLLUTION.NOISY.TIER5;
                BuildingDef buildingDef = BuildingTemplates.CreateBuildingDef(id, width, height, anim, hitpoints, construction_time, tier, raw_METALS, melting_point, build_location_rule, BUILDINGS.DECOR.BONUS.TIER2, tier2, 0.2f);
                // 建筑物活动时的额外换热功率（负值表示吸热）；手改配置文件可能越界，因此再钳制一次。
                buildingDef.ExhaustKilowattsWhenActive = Mathf.Clamp(
                    SingletonOptions<Config>.Instance.ExhaustKilowattsWhenActive,
                    Config.MinExhaustKilowatts,
                    Config.MaxExhaustKilowatts
                );
                //建筑物活动时的自身发热功率（负值表示冷却）
                buildingDef.SelfHeatKilowattsWhenActive = -64f;
                //是否可淹没
                buildingDef.Floodable = false;
                //是否可掩埋
                buildingDef.Entombable = false;
                // 声音类别用于调用游戏现有音效分组。
                buildingDef.AudioCategory = "Metal";
                // 气体输入口坐标（以建筑原点为参考）。
                buildingDef.UtilityInputOffset = new CellOffset(0, 0);
                buildingDef.InputConduitType = ConduitType.Gas;
                buildingDef.ShowInBuildMenu = true;
                //添加信号输入，方便自动化控制温度
                buildingDef.LogicInputPorts = LogicOperationalController.CreateSingleInputPortList(new CellOffset(0, 0));
                return buildingDef;
            }

            /// <summary>
            /// 建筑完整配置：
            /// 此阶段向 GameObject 挂载运行组件，决定建筑实际“如何工作”。
            /// </summary>
            public override void DoPostConfigureComplete(GameObject go)
            {
                // 标记为工业机械，影响房间判定（例如某些房间类型会排斥工业设备）。
                go.GetComponent<KPrefabID>().AddTag(RoomConstraints.ConstraintTags.IndustrialMachinery, false);
                // 挂载核心功能组件（游戏原生 MassiveHeatSink 行为脚本）。
                go.AddOrGet<MassiveHeatSink>();
                //添加信号输入，方便自动化控制温度
                go.AddOrGet<LogicOperationalController>();
                // 最低工作温度取自全局配置（摄氏度），每台建筑可再用滑条单独调整。
                float minimumTemperatureC = Mathf.Clamp(
                    SingletonOptions<Config>.Instance.MinimumTemperatureC,
                    Config.MinTemperatureC,
                    Config.MaxTemperatureC
                );
                // 游戏内部温度单位是开尔文(K)，这里将摄氏度配置转换为 K。
                go.AddOrGet<MinimumOperatingTemperature>().minimumTemperature = minimumTemperatureC + Config.CelsiusToKelvin;
                PrimaryElement component = go.GetComponent<PrimaryElement>();
                // 建筑实体元素：铁。会影响导热和材质相关行为。
                component.SetElement(SimHashes.Iron, true);
                // 初始温度：294.15K（约 21℃），避免初始异常温度造成瞬态问题。
                component.Temperature = 294.15f;
                // 循环播放机械工作音效。
                go.AddOrGet<LoopingSounds>();
                // 小容量存储：满足转换器/管道消费者运行所需缓存。
                go.AddOrGet<Storage>().capacityKg = StorageCapacity;
                //设置消耗氢气
                go.AddOrGet<ElementConverter>().consumedElements = new ElementConverter.ConsumedElement[]
                {
                    new ElementConverter.ConsumedElement(ElementLoader.FindElementByHash(SimHashes.Hydrogen).tag, 0.01f,
                        true)
                };
                //管道输出消耗配置
                ConduitConsumer conduitConsumer = go.AddOrGet<ConduitConsumer>();
                conduitConsumer.conduitType = ConduitType.Gas;
                // 每秒尝试从管道中拉取质量（kg/s）。
                conduitConsumer.consumptionRate = 100f;
                //设置元素，其它元素输入则会提示元素错误
                conduitConsumer.capacityTag = GameTagExtensions.Create(SimHashes.Hydrogen);
                // 与原版一致：管道短暂断气时继续使用内部存储的氢气。
                // 氢气耗尽后 MassiveHeatSink 会自行停机，不会无输入持续工作。
                conduitConsumer.forceAlwaysSatisfied = true;
                // 错误元素处理策略：倾倒。
                conduitConsumer.wrongElementResult = ConduitConsumer.WrongElementResult.Dump;
                // 电力激活控制：显示工作状态并参与建筑功耗逻辑。
                go.AddOrGetDef<PoweredActiveController.Def>();
                go.GetComponent<Deconstructable>().allowDeconstruction = true;
                go.AddOrGetDef<PoweredActiveController.Def>().showWorkingStatus = true;
                Prioritizable.AddRef(go);
            }
            //配置建筑模板

            /// <summary>
            /// 模板配置阶段：
            /// 一般用于补充存储、标签、可复制设置等“模板级”特性。
            /// </summary>
            public override void ConfigureBuildingTemplate(GameObject go, Tag prefab_tag)
            {
                Prioritizable.AddRef(go);
                // 挂载建筑内滑条配置组件：允许每台建筑独立调整参数。
                go.AddOrGet<SetMassiveHeatSinkConfig>();
                go.AddOrGet<MassiveHeatSink>();
            }

            /// <summary>
            /// 建筑 ID（必须与添加到建造栏/科技栏的 ID 保持一致）。
            /// </summary>
            public const string ID = "MyMassiveHeatSink";

            /// <summary>
            /// 内部存储容量（kg）。
            /// </summary>
            private const float StorageCapacity = 0.099999994f;
        }
    }
}
