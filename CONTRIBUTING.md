# 协作与回归测试

拿到仓库权限后，建议在独立分支上修改，每个拉取请求解决一个可复现的问题。先记录体型、操作方向、工具半径与推进深度，再对同一动作做前后比较。

## 运行测试

在 Unity Hub 添加完整仓库中的 `Examples/Unity`，进入编辑器后退出播放，选择 **Tools → FORM → Run regression checks**。这会打开示例场景并进入播放，执行完后回到手动球压。若要使用命令行，请先关闭这个副本的编辑器，在仓库的 `Examples/Unity` 目录运行以下 PowerShell 命令。将 `UNITY_EDITOR` 环境变量指向本机的 Unity.exe。

```powershell
& $env:UNITY_EDITOR -batchmode -nographics -projectPath "$PWD" -executeMethod FormChecks.Run -logFile "$PWD/form-check.log"
```

批处理由测试结束时退出，不加 `-quit`。检查日志末段的 `FORM checks passed` 或 `FORM checks failed`。无图形模式只写 CSV。编辑器图形模式同时导出截图。测试通过脚本注入状态，未覆盖系统鼠标事件、帧率和着色器画质。

| 输出位置 | 内容 |
| --- | --- |
| `Screenshots/Studio/checks.csv` | 13 组交互与 17 组动作的汇总。对照 [基准](Benchmarks/checks.csv) |
| `Screenshots/Studio/response.csv` | 转向急停、球压和玻璃板的瞬态曲线，帧 0 为撤除输入的第一帧 |
| `Screenshots/Studio/motion.csv` | 每组动作 218 帧，固定步长 1/60 秒。记录局部位移、翻面数、腹壁漂移、体积差等 |

`demo0` 至 `demo11` 对应动作面板顺序，12 为跑步，13 和 14 为不同体型站姿，15 为仰卧静置，16 为俯卧承托。动作名末尾的 True 表示相应测试期间未发现非有限峰值、非有限体积差、活动三角面翻转或超过 0.0001 mm 的指定腹壁区域局部漂移。球压记录最近三角面到球的间隙，非球压标为短横线。数值测试无法判断形变是否自然，请附同角度的短对照。

## 欢迎优先改进

1. 用相同半径和深度比较正压、斜压和从下方按压，减少卷边和突然退球。
2. 比较体型变化后仰卧时的回落、向两侧展开和稳定时间。
3. 把双侧分区、锚点和姿态规则移出求解器，再引入独立的闭合弹性体测试。

请保留 Unity 的 `.meta` 文件。不要提交本机缓存、账号和云项目配置、第三方原始模型或参考录像。涉及第三方数据时补充来源、授权和变换过程。
