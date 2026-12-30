using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace MyMassiveHeatSink
{
    /// <summary>
    /// Mod 全局配置对象。
    /// 由 PLib 自动序列化到配置文件，并在游戏内“Mod 选项”菜单中显示。
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    [ConfigFile()]
    [RestartRequired]

    public class Config : SingletonOptions<Config>
    {
        /// <summary>
        /// 选项文本的本地化键前缀，对应 STRINGS.K24M24GG24H0_UI。
        /// PLib 会在打开选项菜单时用键查找当前语言的文本。
        /// </summary>
        private const string UiKey = "STRINGS.K24M24GG24H0_UI.";

        /// <summary>
        /// 选项分组名的本地化键，复用建筑名称。
        /// </summary>
        private const string CategoryKey = "STRINGS.BUILDINGS.PREFABS.MYMASSIVEHEATSINK.NAME";

        /// <summary>
        /// 建筑的换热功率（kW）。
        /// 负值代表“吸热/制冷”，正值代表“放热”。
        /// 
        /// 注意：
        /// 过小（过于负）的值会造成局部温度变化过激，
        /// 因此下限限制在 -64，避免触发模拟温度断言。
        /// </summary>
        [Option(UiKey + "OPTION_COOLING", UiKey + "OPTION_COOLING_TOOLTIP", CategoryKey, Format = "F0")]
        [Limit(-64.0, 500.0)]
        [JsonProperty]
        public float ExhaustKilowattsWhenActive { get; set; }

        /// <summary>
        /// 建筑最低工作温度（摄氏度）。
        /// 当环境低于该温度时，建筑将不再继续工作（由 MinimumOperatingTemperature 控制）。
        /// 使用 JsonProperty("minimumTemperature") 兼容历史配置文件键名。
        /// </summary>
        [Option(UiKey + "UI_1", UiKey + "OPTION_MIN_TEMPERATURE_TOOLTIP", CategoryKey, Format = "F0")]
        [Limit(-173.0, 200.0)]
        [JsonProperty("minimumTemperature")]
        public float MinimumTemperatureC { get; set; }

        /// <summary>
        /// 默认配置构造函数。
        /// 当用户还未生成配置文件时，首次加载将使用这些默认值。
        /// </summary>
        public Config()
        {
            //默认选项内容
            // 默认换热功率：-16kW（相对温和，接近原版平衡）。
            this.ExhaustKilowattsWhenActive = -16f;
            // 默认最低工作温度：100℃（现有项目逻辑保持一致）。
            this.MinimumTemperatureC = 100f;
        }
    }
}
