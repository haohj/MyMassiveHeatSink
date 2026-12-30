using STRINGS;

namespace MyMassiveHeatSink
{
    /// <summary>
    /// 本地化字符串定义容器。
    /// 约定与 ONI 原生 STRINGS 层级保持一致，便于自动发现与覆盖。
    /// </summary>
    internal class STRINGS
    {
        /// <summary>
        /// 手动触发字符串键注册（通常由 Localize 流程间接调用）。
        /// </summary>
        public static void DoReplacement()
        {
            LocString.CreateLocStringKeys(typeof(STRINGS), "");
        }

        /// <summary>
        /// 建筑字符串命名空间。
        /// </summary>
        public class BUILDINGS
        {
            /// <summary>
            /// 预制体字符串命名空间。
            /// </summary>
            public class PREFABS
            {
                /// <summary>
                /// 自定义建筑 MyMassiveHeatSink 的显示文本。
                /// </summary>
                public class MYMASSIVEHEATSINK
                {
                    /// <summary>
                    /// 建筑名称（可点击链接样式）。
                    /// </summary>
                    public static LocString NAME = UI.FormatAsLink("反熵热量中和器", "MYMASSIVEHEATSINK");

                    /// <summary>
                    /// 建筑效果说明（建造菜单/信息面板显示）。
                    /// </summary>
                    public static LocString EFFECT = "一种自我维持的机器，似乎由精炼的中子质供能。\n当提供管道氢气时，会吸收并中和热量。";
                    /// <summary>
                    /// 建筑描述（当前为空，可按发布版本补充 lore 文本）。
                    /// </summary>
                    public static LocString DESC = "一个可配置的反熵热量中和器。";
                }
            }
        }

        /// <summary>
        /// 自定义 UI 文本分组（用于滑条标题、说明、单位等）。
        /// </summary>
        public static class K24M24GG24H0_UI
        {
            /// <summary>
            /// 滑条标题文本。
            /// </summary>
            public static LocString UI_1 = "最低工作温度";

            /// <summary>
            /// 滑条提示文本。
            /// </summary>
            public static LocString UI_2 = "设置反熵热量中和器的最低工作温度，低于该温度时停止工作";

            /// <summary>
            /// 滑条单位文本（摄氏度）。
            /// </summary>
            public static LocString UI_3 = "  ℃";

            /// <summary>
            /// Mod 选项：降温效果标题。
            /// </summary>
            public static LocString OPTION_COOLING = "降温效果";

            /// <summary>
            /// Mod 选项：降温效果提示。
            /// </summary>
            public static LocString OPTION_COOLING_TOOLTIP = "设置反熵热量中和器的每秒降温效果";

            /// <summary>
            /// Mod 选项：最低工作温度提示（标题复用 UI_1）。
            /// </summary>
            public static LocString OPTION_MIN_TEMPERATURE_TOOLTIP = "设置反熵热量中和器的最低工作温度，单位是℃";
        }
    }
}
