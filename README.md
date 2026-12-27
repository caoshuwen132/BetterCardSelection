# Better Card Selection · 悬浮卡片点选增强

[下载最新版 / Download ZIP](https://github.com/caoshuwen132/BetterCardSelection/releases/latest/download/PinHover.zip) · [演示视频 / Demo](https://www.bilibili.com/video/BV1m1UCz3EE2/) · [更新记录 / Releases](https://github.com/caoshuwen132/BetterCardSelection/releases) · [English](#english)

在《缺氧》里，想从一堆物资中选中某一块矿石？**双击右键固定悬浮卡片，再左键点一下矿石的卡片**，就能打开它的详情。

<img src="Workshop/Better%20Card%20Selection.png" width="420" alt="鼠标点击带橙色边框的固态树脂卡片 / Clicking the highlighted solid resin card">

## 使用方法

先切回默认选择工具，把鼠标移到目标格。固定后的卡片会实时更新，也会跟随地图移动和缩放。

| 操作 | 效果 |
| --- | --- |
| 双击右键，或按一次已设置的快捷键 | 固定当前格的卡片 |
| 悬停在卡片上 | 白框标出可点击区域 |
| 左键点卡片 | 橙框标出选中项，打开原版详情 |
| 右键拖动或滚动滚轮 | 平移或缩放视角 |
| 单击右键 | 收起卡片，再点一次关闭详情 |

### 设置快捷键

启用模组并重启游戏后，打开 **主菜单 → 模组 → Better Card Selection → 选项**。选择「点击更改快捷键」，按下一个键并确认保存。「关闭」放弃本次修改。「使用双击右键」恢复默认操作。

键盘模式会替代双击右键。若提示冲突，建议换键。比如 R 默认打开研究界面，仍然绑定可能同时触发两项操作。其他模组直接监听的按键可能不会出现在提示中。

**按键没反应？** 先退出建造、挖掘等工具，关闭文本输入框，确认悬浮卡片已出现，再单独按下快捷键。额外按住 Ctrl、Alt 或 Shift 会阻止固定。

### 安装和升级

1. 退出游戏。创意工坊版与本地版只保留一份。
2. 下载上方 ZIP，将其中的 PinHover 文件夹解压到下方目录。升级本地版时请替换旧文件夹，避免同时保留两个 DLL。
3. 启动游戏，在「模组」里启用 Better Card Selection，按提示重启。

    Documents\Klei\OxygenNotIncluded\mods\Local\

旧名为 Pin & Pick。模组 ID 仍为 CSW.PinHover，原有键位设置可继续使用。支持本体及 DLC，Better Info Cards 可选。

## English

**Double right-click a crowded tile, then left-click a hover card** to select the object and open its details. Start with the default selection tool active. A white outline marks the card under the pointer and an orange outline marks your selection.

Pinned cards update live and follow the map as you pan or zoom. Right-click once to dismiss the cards and again to close the details panel.

### Installation

Exit the game and use only one copy, either Steam Workshop or local. For a local install, extract the PinHover folder from the [latest ZIP](https://github.com/caoshuwen132/BetterCardSelection/releases/latest/download/PinHover.zip) into the directory below. Replace the old folder when upgrading. Enable Better Card Selection in Mods and restart when prompted.

    Documents\Klei\OxygenNotIncluded\mods\Local\

Formerly Pin & Pick. The mod ID and saved shortcut are unchanged. Supports the base game and DLCs. Better Info Cards is optional.

### Keyboard shortcut

Open **Mods → Better Card Selection → Options → Change shortcut**. Press one key and confirm. **Close** discards the pending change. **Double right-click** restores the default.

The key replaces double right-click. Conflicts with registered game controls appear before saving. Existing bindings stay active, so avoid shared keys such as R (Research). Mods reading keyboard input directly may go undetected.

If a key seems unresponsive, exit other tools and text fields, hover over a tile until the cards appear, then press the key without additional Ctrl, Alt or Shift modifiers.

## 编译 / Build

最低游戏版本 / Minimum game build **766861** · Mod API **2** · Windows PowerShell

    .\build.ps1 -Managed "D:\SteamLibrary\steamapps\common\OxygenNotIncluded\OxygenNotIncluded_Data\Managed" -Package

将路径换成游戏实际安装目录。-Package 生成 package/PinHover.zip。仅在需要安装本地版时添加 -Install。

Use your own game assembly path. -Package writes package/PinHover.zip. Add -Install only when you want a local installation.
