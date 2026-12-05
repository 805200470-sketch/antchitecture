# Tools/uploads · 访客上传用的工具

访客上传的真实内容（照片、文字、用它们做的模型）**不进仓库**。它们放在本机的 `08_Uploads.nosync/`，见主 README 第 1.2 节。这个文件夹里只有工具和一份测试样例：

- `glb_to_mesh.py`：把 Tripo 生成的 GLB 转成游戏读的 `.mesh`，加一张 `_tex` 贴图（最大 2048）。
  `python3 Tools/uploads/glb_to_mesh.py <model.glb> <输出路径不带扩展名>`
- `ply_to_points.py`（11-27 加）：把高斯泼溅 `.ply` 转成游戏读的 `.points`，另出一张正面的 `_card.png` 可当卡片图。
  - 命令：`python3 Tools/uploads/ply_to_points.py <splat.ply> <输出路径不带扩展名> --up=-y --turn 90`
  - `--up` 是泼溅自己哪个轴朝上（很多生成器是 -y），`--turn` 把正面转向 +z，也就是朝向路。
  - 在 `placement.json` 里写 `"make": "points", "model": "models/xxx.points"`。
- `sample_collection/`：一份测试样例，格式和访客导出一样（`manifest.json`、`cutouts/`），另加 `placement.json`。只有两件项目自己画的测试物件：一张测试卡片（做成薄板）、三块测试卵石（做成石头），都放在蓝色世界。用它检查摆放、光圈、潮汐的光和卡片，不需要任何访客内容：
  - 电脑：`-world lab:path-012@blue -uploads Tools/uploads/sample_collection`
  - 头显：推到应用 files 目录下的 `Uploads/` 里。有的 adb（32.0.0）一次推一个新文件夹会失败，报 "failed to read copy response"，头显里留下空文件夹。所以先建好各级文件夹，再推里面的内容：
    `adb shell mkdir -p /sdcard/Android/data/<包名>/files/Uploads/sample_collection/cutouts`
    `adb push Tools/uploads/sample_collection/. /sdcard/Android/data/<包名>/files/Uploads/sample_collection/`
    Windows 那台电脑上的 `05_Builds.nosync/AntGarden_Quest/push_uploads.ps1` 会自动做这几步，最后还会核对文件数。

`placement.json` 的字段写在 `Scripts/Runtime/Uploads.cs` 的 `Entry` 里。
