using System;
using System.IO;
using System.Reflection;

namespace MyMassiveHeatSink
{
    /// <summary>
    /// 通用工具类：
    /// 当前提供本地化加载。
    /// </summary>
    internal class Utils
    {
        /// <summary>
        /// 回退语言：游戏为默认英文，或当前语言没有对应翻译文件时使用。
        /// </summary>
        private const string FallbackLanguageCode = "en";

        /// <summary>
        /// 加载并注册本地化字符串：
        /// 1) 注册类型中的 LocString 键；
        /// 2) 读取 translations 目录中对应语言的 .po 文件；
        /// 3) 覆盖游戏字符串表。
        /// </summary>
        /// <param name="root">包含 LocString 字段的根类型（通常是 STRINGS）。</param>
        public static void Localize(Type root)
        {
            // 向游戏注册待翻译字符串键。
            ModUtil.RegisterForTranslation(root);
            Assembly executingAssembly = Assembly.GetExecutingAssembly();
            string name = executingAssembly.GetName().Name;
            // 约定目录：Mod 根目录/translations
            string path = Path.Combine(Path.GetDirectoryName(executingAssembly.Location), "translations");
            // 游戏使用默认英文时 GetLocale() 返回 null，此时按英文处理。
            string code = Localization.GetLocale()?.Code;
            if (string.IsNullOrEmpty(code))
            {
                code = FallbackLanguageCode;
            }
            try
            {
                // 根据当前语言代码拼装文件名，如 zh.po / en.po；没有对应翻译时回退到英文。
                string file = Path.Combine(path, code + ".po");
                if (!File.Exists(file))
                {
                    file = Path.Combine(path, FallbackLanguageCode + ".po");
                }
                if (File.Exists(file))
                {
                    // 如果文件存在，载入并覆盖对应字符串。
                    Debug.Log(name + ": Localize file found " + file);
                    Localization.OverloadStrings(Localization.LoadStringsFile(file, false));
                }
                else
                {
                    Debug.LogWarning(name + ": Localize file not found " + file);
                }
            }
            catch (Exception e)
            {
                // 本地化失败时仅告警，不阻断 Mod 主流程。
                Debug.LogWarning(name + " Failed to load localization. " + e);
            }
            // 根据 root 类型生成 LocString 键，确保代码侧引用有效。
            LocString.CreateLocStringKeys(root, "");
        }
    }
}
