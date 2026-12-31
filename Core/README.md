# FORM.Core

可单独引入的 Unity C# 数值函数。通过 Package Manager 从磁盘选择本目录的 package.json。使用自定义程序集时引用 FORM.Core。只依赖 UnityEngine，无需示例资源、URP 或输入系统。

```csharp
using Form.Physics;
using UnityEngine;

public sealed class SpringPoint : MonoBehaviour
{
    public Transform target;
    Vector3 velocity;

    void FixedUpdate()
    {
        var p = transform.position;
        SoftBodyMath.Integrate(ref p, ref velocity, target.position,
            20f, 0.35f, Time.fixedDeltaTime / 4f, 4);
        transform.position = p;
    }
}
```

将脚本挂到一个物体上并指定另一个物体作为 target。移动目标观察滞后和回弹。

| 函数 | 约定 |
| --- | --- |
| Integrate | 半隐式欧拉。角频率用 rad/s，阻尼比无量纲，单个子步长度用秒。传入正子步数，频率越高越需缩短子步 |
| Nearest | 求非退化三角面到点的最近点，含顶点、边和内部 |
| PlaneCorrection | 传入单位法线、带符号间距和接触壳厚度。返回位置修正，原地消除指向板内的速度分量 |
| SignedVolume6 | 三角面与原点构成四面体的有向体积乘六。闭合网格应统一绕序，开放网格仅在固定边界条件下比较差值 |

完整的双侧分区、接触扩张、体积迭代和模型形态规则仍在 [Unity 示例](../Examples/Unity/Assets/Studio)。