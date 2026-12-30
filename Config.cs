using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace MyMassiveHeatSink
{
    /// <summary>
    /// Mod 全局配置对象。
    /// 由 PLib 自动序列化到配置文件，并在游戏内“Mod 选项”菜单中显示。
    /// 配置保存在 mods/config/MyMassiveHeatSink/ 下，更新 Mod 时不会被覆盖。
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    [ConfigFile(SharedConfigLocation: true)]
    [RestartRequired]
    public class Config : SingletonOptions<Config>
    {
        /// <summary>
        /// 额外换热功率下限（kW）：过强的制冷可能触发模拟温度断言。
        /// </summary>
        internal const float MinExhaustKilowatts = -64f;

        /// <summary>
        /// 额外换热功率上限（kW）。
        /// </summary>
        internal const float MaxExhaustKilowatts = 500f;

        /// <summary>
        /// 最低工作温度的可设下限（摄氏度），约等于原版的 100 K。
        /// </summary>
        internal const float MinTemperatureC = -173f;

        /// <summary>
        /// 最低工作温度的可设上限（摄氏度）。
        /// </summary>
        internal const float MaxTemperatureC = 200f;

        /// <summary>
        /// 摄氏度转开尔文的偏移值。
        /// </summary>
        internal const float CelsiusToKelvin = 273.15f;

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
        [Limit(MinExhaustKilowatts, MaxExhaustKilowatts)]
        [JsonProperty]
        public float ExhaustKilowattsWhenActive { get; set; }

        /// <summary>
        /// 建筑最低工作温度（摄氏度）。
        /// 当环境低于该温度时，建筑将不再继续工作（由 MinimumOperatingTemperature 控制）。
        /// 使用 JsonProperty("minimumTemperature") 兼容历史配置文件键名。
        /// </summary>
        [Option(UiKey + "UI_1", UiKey + "OPTION_MIN_TEMPERATURE_TOOLTIP", CategoryKey, Format = "F0")]
        [Limit(MinTemperatureC, MaxTemperatureC)]
        [JsonProperty("minimumTemperature")]
        public float MinimumTemperatureC { get; set; }

        /// <summary>
        /// 默认配置构造函数。
        /// 当用户还未生成配置文件时，首次加载将使用这些默认值。
        /// </summary>
        public Config()
        {
            //默认选项内容
            // 默认换热功率：-64 kW（可设的最强制冷）。
            this.ExhaustKilowattsWhenActive = -64f;
            // 默认最低工作温度：-173℃（与原版的 100 K 基本一致）。
            this.MinimumTemperatureC = -173f;
        }
    }
}
