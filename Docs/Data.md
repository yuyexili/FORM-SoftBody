# 示例数据与离线重建

克隆后的默认运行路径只读 `Data/Resources` 中的四个二进制文件和 Unity 示例中的 Weave 着色器。坐标以米为单位，Y 朝上，+Z 朝向胸壁。数值是小端 float32 或 int32，一个向量含连续的 x、y、z 三个浮点数。

| 文件 | 顺序和数量 |
| --- | --- |
| Torso.bytes | 三个 int32 记录顶点数 N、三角形索引数 I、活动点数 K。接着依次为 N 个静止向量、I 个索引、K 个活动编号、K 个权重、两个前端点、十个定位点、30 × K 个按压向量、60 × K 个跑步向量 |
| SiroShapes.bytes | 5 × N 个形态增量，依次为 L、LL、LLL、内收、下垂 |
| Flow0.bytes | N 个向量，前两项表示棋盘格坐标，第三项表示混合权重 |
| GravityFields.bytes | 6 × K 个站姿相对位移，依次对应无重力、+X、−X、+Y、+Z、−Z。向下的 −Y 已包含在站姿参考里 |

这一版 N = 8242，I = 48552，K = 3650。任何顶点或活动编号重排都应当同步重建关联文件。更换模型时还要核对静止姿态、中央分区、固定腹壁、肩部和工具安全限位。

## 可选重建

以下只供修改模型和预计算数据时使用。先在独立工作目录准备 [SiroinoSotai 1.0 的 PC FBX](https://booth.pm/ja/items/8268676)、[evolved-bra](https://github.com/Yu-muimi/evolved-bra) 与 [NatuPy](https://github.com/mino-minomushi/NatuPy) 源码。将两个仓库根路径分别设为环境变量 `EVOLVED_DIR` 和 `NATUPY_DIR`，保留前者的 web/data 目录，后者需要 src/natupy。

从 FORM 根目录运行，使用 Blender 的后台进程和独立的 Python 环境。本次数据处理环境用到 NumPy 2.5.5、SciPy 1.18.1、trimesh 5.2.6，GPU 计算用到 warp-lang 1.18.0 和 CUDA。已生成的运行数据可直接使用，外部库和完整第三方工程没有打包。不同上游版本、硬件或浮点运算顺序可能改变生成结果。

```sh
blender --background --factory-startup --python-exit-code 1 --python Tools/extract.py -- "path/to/SiroinoSotai_PC.fbx"
python Tools/bake.py
python Tools/morphs.py
python Tools/flow.py
python Tools/response.py
python Tools/transfer.py
python Tools/gravity_fields.py
```

`extract.py` 导出形态键与权重。接着生成裁剪网格、形态增量和棋盘坐标。`response.py` 在 CUDA 上计算 30 组加载响应。`transfer.py` 将响应和跑步轨迹映射到活动点，最后一步生成重力场。

输出写入 `Tools/output`，不会自动覆盖运行示例。核对四个文件的顺序和尺寸后，以一组替换同名资源，保留原有 .meta 文件，然后运行 [回归测试](../CONTRIBUTING.md)。要更新 README 的曲线，先核对输出并将 response.csv 更新到 Benchmarks，再使用 Python 3.10 或更新版本运行 `python Tools/plot_release.py`。
