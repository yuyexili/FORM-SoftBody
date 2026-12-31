# FORM 数据包

在 [Resources](Resources) 里提供与 Siroino 示例拓扑绑定的四份数据。按压响应来自 evolved-bra 的离线计算，跑步轨迹使用 NatuPy，见 [来源](../THIRD_PARTY.md)。这些是模拟与映射结果，不是人体实测数据。

| 路径 | 内容 |
| --- | --- |
| [Torso.bytes](Resources/Torso.bytes) | 8,242 个顶点、3,650 个活动点、10 个位置各 3 个方向的按压响应、60 帧跑步位移 |
| [GravityFields.bytes](Resources/GravityFields.bytes) | 以站姿为基准的六组位移 |
| [SiroShapes.bytes](Resources/SiroShapes.bytes) | 五组形态增量 |
| [Flow0.bytes](Resources/Flow0.bytes) | 棋盘格坐标和混合权重 |

[字段顺序与重建](../Docs/Data.md) · [标准库读取示例](../Examples/Python/read_fields.py) · [CSV 基准](../Benchmarks)
