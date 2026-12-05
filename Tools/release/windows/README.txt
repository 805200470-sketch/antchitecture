antchitecture · Windows 展览版（2026-12-05）

【开始展示】双击 Start_Exhibition.bat
  - 全屏，用显示器自己的分辨率；左上角写着手柄操作。
  - 游戏如果被关掉或崩溃，5 秒后会自己重新打开。
  - 每次打开先是英文；访客按 X 可以切成中文。没人操作 90 秒后自动回到英文，等下一位访客。
  - 要彻底停下：先关掉黑色的命令行窗口，再按 Alt+F4 退出游戏。
  - 游戏开着时屏幕不会熄灭、电脑不会睡眠；退出游戏后恢复系统原来的设置。

【只想看一下】双击 antchitecture.exe（窗口模式，按 F 切换全屏）。

【第一次打开】
  - 弹出“Windows 已保护你的电脑”：点“更多信息”→“仍要运行”。
  - 最好在解压之前，先在 antchitecture_Windows.zip 上右键 → 属性 → 勾选“解除锁定”→ 确定，这样以后都不会再弹。

【长时间展示】
  - NVIDIA 显卡：NVIDIA App 每次开游戏会在右上角弹 Alt+Z 提示，在 NVIDIA App 的设置里关掉“游戏内覆盖”即可。
  - 设置 → Windows 更新 → 暂停更新，免得夜里自动重启。
  - 想开机就自动开始：按 Win+R，输入 shell:startup 回车，把 Start_Exhibition.bat 的快捷方式放进打开的文件夹。

【手柄】Xbox 手柄插上 USB 线就能用，不用装驱动。
  Y 打开地图，再按一次 Y 看全部六个世界，摇杆选择，A 前往；X 切换中文 / 英文（会记住）。
  按下右摇杆（键盘 V）：在蚂蚁的眼睛（第一人称）和它身后（第三人称）之间切换。

【访客物品】不在这个下载包里（不公开）。
  把单独拷来的 Uploads 文件夹整个放进这个文件夹（和 antchitecture.exe 放在一起），
  再用 Start_Exhibition.bat 打开，访客物品就会出现在各个世界里。

【出问题时看日志】
  %USERPROFILE%\AppData\LocalLow\UCL DFPI\antchitecture\Player.log
  （上一次运行的是同一文件夹里的 Player-prev.log）

----------------------------------------------------------------
antchitecture - Windows exhibition build (2026-12-05)
Start: double-click Start_Exhibition.bat (full screen, pad controls shown, reopens itself if closed).
Stop: close the black window first, then Alt+F4. Pad: Y map, A go, X language, right stick in = first / third person.
Visitors' things are not in this download: put the Uploads folder next to antchitecture.exe.
