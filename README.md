# FORM SoftBody · 软体物理

**接触与回弹计算 · 预计算形变场 · 可复现的数值基准**

FORM 将离线有限元位移场和实时接触修正结合起来。可以单独读取数据、在 Unity 中调用数值函数，或用相同输入比较算法改动。

**[在线体验 · 打开软体交互台](https://yuyexili.github.io/FORM-SoftBody/)**　无需安装 Unity。建议使用支持 WebGL 2 的电脑浏览器，首次加载约 18 MB。进入「动作实验」选择「按下再释放」，即可观察接触范围和回弹曲线。

**English** · [Try the browser demo](https://yuyexili.github.io/FORM-SoftBody/) · Soft-body math, precomputed displacement fields and reproducible benchmarks. Read the fields with [Python](Examples/Python) or run the [Unity example](Examples/Unity). Clone the entire repository and open `Examples/Unity` in Unity Hub.

| 入口 | 包含内容 | 运行条件 |
| --- | --- | --- |
| [Core](Core) | 阻尼回弹积分、点到三角形最近点、平面接触修正、有向体积计算 | Unity C# 包，可独立于交互台使用 |
| [Data](Data) | 30 组局部响应、6 组重力场、5 组形态增量及跑步位移 | [二进制格式](Docs/Data.md) |
| [Benchmarks](Benchmarks) | 13 组交互、17 组动作、3,706 帧动作数据及 288 帧瞬态数据 | CSV，电子表格可读 |
| [Tools](Tools) | 网格处理、场映射、离线计算、曲线生成 | [重建说明](Docs/Data.md) |
| [Examples](Examples) | Python 数据读取和 Unity 交互实验 | 各示例独立说明 |

## 从数据开始

在仓库根目录运行，只需要 Python 3.10 或更新版本。下面两条命令导出同一个网格的站姿基准和重力朝胸壁时的原始形变。

```sh
python Examples/Python/read_fields.py standing --obj standing.obj
python Examples/Python/read_fields.py back --obj back.obj
```

两份 OBJ 使用相同的顶点顺序，可以逐点比较。原始重力场还没有叠加示例中的接触、姿势和体积修正。

## 回弹曲线

![同一个前端参考点在球压和板压撤离前后的有符号位移曲线](Docs/release.svg)

按压时，前端向胸壁移动，曲线为正。工具撤离后，前端短暂越过站姿位置，曲线变为负值，再逐渐回稳。两张图采用同一时间轴，零点左侧保留了撤离前 100 毫秒。

| 90% 体型测试 | 工具实际推进 | 撤离后首次反向峰值 | 0.5 秒后全网格最大偏移 |
| --- | ---: | ---: | ---: |
| 球压 · 半径 50 mm | 47.9 mm | −14.8 mm | 0.47 mm |
| 正面板压 | 47.0 mm | −15.9 mm | 0.81 mm |

曲线使用脚本固定输入，反向峰值取右侧前端参考点。动图演示使用了额外的拖动和视角变化。可用 [绘图脚本](Tools/plot_release.py) 从测试输出重新生成曲线。

## Unity 示例 · 软体交互台

![球压、玻璃板压与仰卧回落的实机对照](Docs/interactions.gif)

下载完整仓库，在 Unity Hub 中添加 **Examples/Unity**，用 Unity 6000.7.1f1 打开 SampleScene 并按 Play。[查看交互指南和界面截图](Examples/Unity) · [运行回归测试](CONTRIBUTING.md)

## 适用范围

核心包提供可复用的计算函数。双侧体积分区、躯干锚点和碰撞限位仍由示例实现。预计算数据绑定 Siroino 示例拓扑，无法直接套用任意角色或史莱姆。所有记录均为模拟结果，不能代替人体测量。欢迎提交同输入下的实验对照，详情见 [协作指南](CONTRIBUTING.md)。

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
