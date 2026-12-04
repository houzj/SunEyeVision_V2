# 工具代码模板（占位符替换即可用）

来源：`tools/SunEyeVision.Tool.ContourMatch/`（当前唯一打通执行链的工具）。
每个模板里的 `<...>` 占位符必须全部替换，**不许留占位符提交**。| 模板 | 落点 | 说明 |
|---|---|---|
| `Tool.csproj.template` | `tools/SunEyeVision.Tool.<工具>/SunEyeVision.Tool.<工具>.csproj` | 引用 + 部署目标 |
| `Module.cs.template` | 同目录 `<工具>Module.cs` | 模块类：构造签名、创建钩子、执行入口 |
| `Param.cs.template` | 同目录 `<工具>Param.cs` | 参数类：ROI 管理器 + 默认值 |
| `Algorithm.cs.template` | 同目录 `<工具>Algorithm.cs` | 算法类：图像转换 + 算子链骨架 |

> 模板从**已构建通过**的轮廓匹配工程抽取；尚未单独编译过一次模板工程。
> 首次使用模板时，构建通过后回填本文件（记录工具名与构建结果）。

配套：

1. 声明包不提供模板文件——**直接从原厂模块目录复制**再改名（见 `02-declaration.md`），
   逐字符手抄会漏元素。
2. 复制清单（6 + 3）：

```
modules/<分类>/<工具>/
  <工具>.xml                 ← 原厂 <模块>.xml
  <工具>Algorithm.xml        ← 原厂 <模块>Algorithm.xml
  <工具>AlgorithmTab.xml     ← 原厂 <模块>AlgorithmTab.xml
  <工具>Display.xml          ← 原厂 <模块>Display.xml
  ToolItemInfo.xml           ← 改 name / toolTip / customInstanceFullName
  Librarys.Config            ← 直接复制，不改内容
  <工具>_NormalLogo.png / <工具>_StateLogo.png / <工具>ImageEnable.png
```

3. 改名规则见 `01-evidence.md` §5；参数名、端口名、`Mapping` **不改**。
4. 模板使用后立刻做 `06-acceptance.md` 的 L2 静态核对。
