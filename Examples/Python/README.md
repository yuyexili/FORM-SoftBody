# 读取原始重力场

从仓库根目录运行，使用 Python 3.10+，无需第三方包。保留 Data 和 Examples 的相对位置。

```sh
python Examples/Python/read_fields.py standing --obj standing.obj
python Examples/Python/read_fields.py back --obj back.obj
```

standing 为烘焙基准网格。zero、right、left、up、back、front 分别对应零重力、+X、−X、+Y、+Z、−Z。back 表示重力朝胸壁。导出时反转 Z 和面绕序，已有同名文件会拒绝覆盖。

示例仅叠加原始位移。Unity 还应用体型插值、姿势修正、接触与体积约束，两者轮廓会有差异。