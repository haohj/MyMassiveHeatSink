# 更新说明

## 1.1.0

### 更新前请注意

- 本次更新后，请在“Mod 选项”里重新设置一次，旧设置不会自动保留。
- 需要游戏版本 766861 或更高。
- 存档里已有的中和器会保留原来的最低工作温度（通常是 100℃）。想让它在更低温度下继续工作，请拖动建筑上的滑条，再用“复制设置”应用到其他中和器。

### 修复

- 新建的中和器现在会使用“Mod 选项”里设置的最低工作温度。以前不管怎么设置，新建后都是 100℃，低于这个温度就停机。
- 管道短暂断气时，中和器会先用完内部储存的氢气（约 10 秒），不再立即停机。
- 修复建筑滑条标题显示错误的问题，标题和提示改为“最低工作温度”。
- 修复英文界面下显示中文的问题。

### 改进

- “Mod 选项”菜单会跟随游戏语言显示，支持中文、英文、日文、韩文、俄文、德文和法文，其他语言显示英文。
- 从这个版本起，更新 Mod 不会再覆盖你的设置。
- “降温效果”的提示写明了用法：负数制冷，正数放热；建筑工作时另有固定的 64 kDTU/s 制冷。
- 移除多余的“拆毁”按钮，请使用“拆除”，会返还材料。

---

# Changelog

## 1.1.0

### Before you update

- Please set your preferences again in Mod Options after this update. Old settings are not carried over.
- Requires game build 766861 or later.
- Buildings already in your save keep their current minimum operating temperature (usually 100 °C). To let them run at lower temperatures, move the slider on one building, then use Copy Settings to apply it to the others.

### Fixes

- Newly built heat sinks now use the minimum operating temperature from Mod Options. Previously they always started at 100 °C and stopped working below that.
- When the gas pipe runs empty for a moment, the building now uses up its stored hydrogen (about 10 seconds) instead of stopping immediately.
- Fixed the broken slider title. The slider is now correctly labelled "Minimum Operating Temperature".
- Fixed Chinese text showing up when playing in English.

### Improvements

- The Mod Options menu now follows your game language: Chinese, English, Japanese, Korean, Russian, German and French. Other languages fall back to English.
- From this version on, mod updates no longer overwrite your settings.
- The "Cooling Effect" tooltip now explains how it works: negative values cool, positive values heat, and the building always adds a fixed 64 kDTU/s of cooling while active.
- Removed the redundant Demolish button. Use Deconstruct instead, which returns the materials.
