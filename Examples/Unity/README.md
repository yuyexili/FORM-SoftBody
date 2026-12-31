# FORM · Unity 交互示例

保留仓库完整目录结构。示例通过相对路径加载 [Core](../../Core) 与 [Data](../../Data)。

## 快速运行

1. 在 Unity Hub 中添加仓库中的 `Examples/Unity` 目录，使用 Unity **6000.7.1f1**。首次导入需要获取清单中的 Unity 软件包。
2. 打开 [SampleScene](Assets/Scenes/SampleScene.unity)，按 **Play** 并切换到 **Game**。模型和工具在运行时创建。
3. 点 **动作实验 → 按下再释放**，从侧面观察压入和回弹。再试 **仰卧静置** 和 **俯卧承托**。按 **R** 可恢复默认体型与视角。

仓库包含演示所需的四份预计算数据。直接运行不需要 Blender、Python、CUDA 或源 FBX。开发环境为 Windows，中文界面建议安装微软雅黑或黑体。

## 交互面板

![运行画面，包含球压与释放、动作列表和实时测量曲线](../../Docs/demo.png)

| 操作 | 效果 |
| --- | --- |
| 左键按住活动表面并拖动 | 使用球压或抓取，松开后观察回弹 |
| 右键拖动，滚轮缩放 | 转向和急停会引入虚拟惯性，缓慢旋转便于观察 |
| 玻璃板模式左拖、中键拖动 | 推进或撤回、旋转板面 |
| 球与板并用时按 Shift 左拖 | 单独移动玻璃板 |
| 暂停、正面、侧面 | 冻结动作或直接切换观察位置 |

## 当前边界

示例用 Siroino 成人上身网格。Unity 混合离线有限元位移场，再做接触投影、近似体积保持、惯性和防翻面修正。数据与拓扑、活动点次序和坐标系绑定，任意 FBX、VRM 和自由史莱姆尚不能直接替换。界面上的测量值用于比较模拟，不能用来推断真实人体参数或受力。部分倾斜和复合接触仍可能穿插。

## 从哪里开始改

- [交互入口](Assets/Studio/Interaction.cs) 和 [面板](Assets/Studio/Panel.cs) 处理鼠标、演示和曲线。
- [主循环](Assets/Studio/PressureStudio.cs)、[接触](Assets/Studio/Contact.cs) 和 [体积修正](Assets/Studio/Volume.cs) 负责局部形变。
- [姿态与惯性](Assets/Studio/Motion.cs) 和 [重力与承托](Assets/Studio/Gravity.cs) 分开处理躯干运动和局部响应。
- [协作与回归测试](../../CONTRIBUTING.md) 说明如何复现实验和比较结果。[数据与重建](../../Docs/Data.md) 说明各资源的含义和离线工具。

