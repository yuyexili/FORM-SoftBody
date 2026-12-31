<div align="center">

# FORM · 软体交互台

**压下去、松开手，看看形状如何恢复。**

Unity 6.7 LTS　·　URP　·　C#　·　中文交互界面

[快速运行](#快速运行)　/　[回弹曲线](#回弹曲线)　/　[如何参与](CONTRIBUTING.md)　/　[致谢](#致谢)

</div>

![三栏 Unity 实机动图，依次展示球压与释放、玻璃板挤压和仰卧回落](Docs/interactions.gif)

| 球压与释放 | 玻璃板挤压 | 仰卧回落 |
| --- | --- | --- |
| 沿表面拖动球体，观察接触边缘隆起和松手余摆。 | 从正面推进再撤板，观察接触面铺开及周围轮廓变化。 | 改变躯干姿态，观察重力方向变化后前端回落和两侧展开。 |

FORM 是一个可复现实验的 Unity 软体交互项目。用相同的模型和输入轨迹，比较不同算法产生的接触、位移和回弹。上方三组演示取自项目的 Unity Game 视图。

**English** · Open `Assets/Scenes/SampleScene.unity` in Unity 6000.7.1f1 and press **Play**. Drag with the left mouse button to interact, right-drag to orbit, scroll to zoom and press **R** to reset. The precomputed sample is included.

## 快速运行

1. 在 Unity Hub 中添加仓库根目录，使用 Unity **6000.7.1f1**。首次导入需要获取清单中的 Unity 软件包。
2. 打开 [SampleScene](Assets/Scenes/SampleScene.unity)，按 **Play** 并切换到 **Game**。模型和工具在运行时创建。
3. 点 **动作实验 → 按下再释放**，从侧面观察压入和回弹。再试 **仰卧静置** 和 **俯卧承托**。按 **R** 可恢复默认体型与视角。

仓库包含演示所需的四份预计算数据。直接运行不需要 Blender、Python、CUDA 或源 FBX。开发环境为 Windows，中文界面建议安装微软雅黑或黑体。

## 交互面板

![运行画面，包含球压与释放、动作列表和实时测量曲线](Docs/demo.png)

| 操作 | 效果 |
| --- | --- |
| 左键按住活动表面并拖动 | 使用球压或抓取，松开后观察回弹 |
| 右键拖动，滚轮缩放 | 转向和急停会引入虚拟惯性，缓慢旋转便于观察 |
| 玻璃板模式左拖、中键拖动 | 推进或撤回、旋转板面 |
| 球与板并用时按 Shift 左拖 | 单独移动玻璃板 |
| 暂停、正面、侧面 | 冻结动作或直接切换观察位置 |

## 回弹曲线

![同一个前端参考点在球压和板压撤离前后的有符号位移曲线](Docs/release.svg)

按压时，前端向胸壁移动，曲线为正。工具撤离后，前端短暂越过站姿位置，曲线变为负值，再逐渐回稳。两张图采用同一时间轴，零点左侧保留了撤离前 100 毫秒。

| 90% 体型测试 | 工具实际推进 | 撤离后首次反向峰值 | 0.5 秒后全网格最大偏移 |
| --- | ---: | ---: | ---: |
| 球压 · 半径 50 mm | 47.9 mm | −14.8 mm | 0.47 mm |
| 正面板压 | 47.0 mm | −15.9 mm | 0.81 mm |

曲线使用脚本固定输入，反向峰值取右侧前端参考点。动图演示使用了额外的拖动和视角变化。可用 [绘图脚本](Tools/plot_release.py) 从测试输出重新生成曲线。

## 当前边界

示例用 Siroino 成人上身网格。Unity 混合离线有限元位移场，再做接触投影、近似体积保持、惯性和防翻面修正。数据与拓扑、活动点次序和坐标系绑定，任意 FBX、VRM 和自由史莱姆尚不能直接替换。界面上的测量值用于比较模拟，不能用来推断真实人体参数或受力。部分倾斜和复合接触仍可能穿插。

## 从哪里开始改

- [交互入口](Assets/Studio/Interaction.cs) 和 [面板](Assets/Studio/Panel.cs) 处理鼠标、演示和曲线。
- [主循环](Assets/Studio/PressureStudio.cs)、[接触](Assets/Studio/Contact.cs) 和 [体积修正](Assets/Studio/Volume.cs) 负责局部形变。
- [姿态与惯性](Assets/Studio/Motion.cs) 和 [重力与承托](Assets/Studio/Gravity.cs) 分开处理躯干运动和局部响应。
- [协作与回归测试](CONTRIBUTING.md) 说明如何复现实验和比较结果。[数据与重建](Docs/Data.md) 说明各资源的含义和离线工具。

## 致谢

感谢提供代码、模型和演示的创作者。下列链接分别指向作者公开账号和具体项目，方便追溯方法或参与上游开发。

### 示例直接用到的工作

| 作者或团队 | 在 FORM 中的用途 | X / Twitter | GitHub 或发布页 |
| --- | --- | --- | --- |
| Yu-muimi | 用无衣物有限元求解生成局部按压和不同重力方向的位移场，提供胸廓动作输入 | [@Yu_muimi](https://x.com/Yu_muimi) | [evolved-bra](https://github.com/Yu-muimi/evolved-bra) |
| るー | 将跑步时的胸廓运动转换为表面参考点位移 | [@ru__ru__ru__ru](https://x.com/ru__ru__ru__ru) | [NatuPy](https://github.com/mino-minomushi/NatuPy) |
| Siroino Works · しろいの、ちゃかぽ、せらすずな | CC0 素体、形态和权重，裁剪为本项目的上身示例 | [@SiroinoWorks](https://x.com/SiroinoWorks) | [SiroinoSotai 1.0 · BOOTH](https://booth.pm/ja/items/8268676) |

### 工具与基础库

| 项目 | 用途 | 源码 | X / Twitter |
| --- | --- | --- | --- |
| Unity | 运行、URP 渲染、交互输入 | [Graphics](https://github.com/Unity-Technologies/Graphics) · [Input System](https://github.com/Unity-Technologies/InputSystem) | [@unity3d](https://x.com/unity3d) |
| NVIDIA Warp | 离线 GPU 计算 | [NVIDIA/warp](https://github.com/NVIDIA/warp) | [@NVIDIADeveloper](https://x.com/NVIDIADeveloper) |
| Blender | 提取网格、形态键和权重 | [主仓库](https://projects.blender.org/blender/blender) · [GitHub 镜像](https://github.com/blender/blender) | [@Blender](https://x.com/Blender) |
| trimesh | 裁剪和细分表面 | [mikedh/trimesh](https://github.com/mikedh/trimesh) | — |
| NumPy | 数组运算与二进制数据 | [numpy/numpy](https://github.com/numpy/numpy) | [@numpy_team](https://x.com/numpy_team) |
| SciPy | 近邻映射与稀疏求解 | [scipy/scipy](https://github.com/scipy/scipy) | [@SciPy_team](https://x.com/SciPy_team) |
| FFmpeg | 剪辑本项目实录并生成首页动图 | [FFmpeg/FFmpeg](https://github.com/FFmpeg/FFmpeg) | [@FFmpeg](https://x.com/FFmpeg) |

### 演示、资料和灵感

- [@GMstudent016](https://x.com/GMstudent016/status/2138348740184596951) · [@AIDispatchLab](https://x.com/AIDispatchLab/status/2138271645869707684) · [@noburin_0000](https://x.com/noburin_0000)　球压、板压、姿态测试和反馈面板的观察参考。
- [@tuzuminami](https://x.com/tuzuminami/status/2138222477323251769) · [symplect3d](https://github.com/tuzuminami/symplect3d)　其他物理求解与渲染方案的技术参考。
- [@AIStock0](https://x.com/AIStock0/status/2137881247997419839) · [@towa_aidev](https://x.com/towa_aidev/status/2138069375328673802) · [3D人](https://3dnchu.com/archives/evolved-bra/)　提供相关演示和项目线索。

上列演示仅作参考，仓库未包含这些帖子的原视频。链接指向分享来源，不代表每位分享者都是演示的原作者。感谢这些工作，也欢迎通过 [问题模板](.github/ISSUE_TEMPLATE/simulation.md) 补充来源或更正署名。

## 使用范围

当前为公开展示版，项目原创部分暂未授予公开开源许可。第三方素材及依赖分别遵循原有条款，见 [来源与声明](THIRD_PARTY.md)。
