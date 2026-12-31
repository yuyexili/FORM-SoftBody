# 数值基准

统一步长 1/60 秒，输入由脚本指定。[复现步骤与判定条件](../CONTRIBUTING.md) · [输入轨迹](../Examples/Unity/Assets/Studio/Inspect.cs)

| 文件 | 记录 |
| --- | --- |
| [checks.csv](checks.csv) | 30 组汇总，短横线为未记录或不适用 |
| [motion.csv](motion.csv) | 17 组动作，每组 218 帧。按 demo 和 frame 定位，动作编号见复现步骤 |
| [response.csv](response.csv) | Turn 急停、Press 球压释放、Glass 撤板各 96 帧，frame 0 为撤除输入后的第一个步长 |

距离为 mm，时间为秒。用 (frame+1)/60 将瞬态记录转换为相对于释放的时间。tipZmm 为右侧前端向胸壁的有符号位移。sinkMM 为两侧前端区域平均回落，widthDeltaMM 为两侧间距变化，areaCM2 是近接触面积估计，lossML 为两侧体积变化绝对值之和。size 是造型百分比。

从仓库根目录执行 `python Tools/plot_release.py`，即可从本目录的 response.csv 重新生成 [回弹曲线](../Docs/release.svg)。测试输出保存在 Examples/Unity/Screenshots/Studio，不会覆盖这里的基准。
## 对比自己的结果

完成回归测试后，从仓库根目录执行 `python Tools/compare.py`。脚本逐行比较三份 CSV，列出每个指标变化最大的场景和帧号。也可以追加另一个结果目录作为参数。退出码 0 表示记录精度内文本一致，1 表示有变化，2 表示输入缺失或格式不匹配。出现变化时请结合目标判断改动是否合理。