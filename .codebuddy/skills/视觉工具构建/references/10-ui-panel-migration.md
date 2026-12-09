# 10 UI 面板迁移（模块专属 Control.dll）

> 适用：原厂模块包里有 `<模块名>Control.dll`。判断依据（2026-12-09 实测）：原厂 `Module(sp)/x64` 共 164 个模块包，其中 **65 个带专属 Control.dll**，另外 99 个没有。

## 0 先判层：UI 到底要不要迁

| 情况 | 结论 | 成本 |
|---|---|---|
| 包内**没有** `Control.dll` | 参数页完全由 `AlgorithmTab.xml` 的控件声明驱动，公共控件库已接入 → **只需拷声明包 + 补齐缺失的公共控件类** | ≈0 |
| 包内有 `Control.dll`，且其中只有一个薄子类（例：`Enumeration_CameraSelector : Enumeration_ModuleSelector`，只重写 `OpenGlobalCamera`） | **手写同名子类**，不搬 XAML | 低 |
| 包内有 `Control.dll`，且含复合面板（训练窗、多页签、数据管理器） | 走下面 1→6 的迁移流程 | 中，靠工具摊薄 |

## 1 取 UI 源：直接反编译模块包里的 Control.dll

**权威源是安装目录，不是 `legacy/docs/07-工具逆向/decompiled/`**（后者可能不全）：

```
C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\<分类>\<模块>\<模块>Control.dll
ilspycmd -p -o artifacts\tmp\<模块>-ctl "<Control.dll>"
```

ILSpy 会把 BAML 反编译成 `.xaml` + `.xaml.cs`。实测 `IMVSInspectModuControl.dll` 产出 7 个 XAML：`InspectPanel` / `ModelTrainDialog` / `TrainRegionPage` / `BatchTrainPage` / `LocationModelPage` / `ImageView` / `paramusercontroldatatemplate`。

## 2 机械迁移：用现成脚本，不手抄

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File utilities\migrate\Invoke-ControlXamlMigration.ps1 `
  -ControlDll "C:\Program Files\VisionMaster4.4.0\Applications\Module(sp)\x64\<分类>\<模块>\<模块>Control.dll" `
  -TargetDir "controls\SunEyeVision.<域>UI\Sev<域>UI\<面板>" `
  -NamespaceMapSpec "<模块>Control=SunEyeVision.<域>UI.<面板>","VM.Controls=SunEyeVision.Controls","Apps.Localization=SunEyeVision.Localization","Apps.XmlUI=SunEyeVision.XmlUi" `
  -RenameMapFile "utilities\migrate\control-rename-map.json" `
  -FixLocalNames [-DryRun]
```

- `-DryRun` 只输出「将要拷的文件 + 未解析的程序集/资源引用」，先看清单再落盘。
- `-FixLocalNames` 把自定义前缀元素上的 `Name=` 改成 `x:Name=`（同程序集自定义控件必须用 `x:Name`，否则 XAML 编译报 MC6023）。
- `-RenameMapFile` 应用 `namespaces / types / members / resources` 四段映射（原厂类型名 → 中性名）。

## 3 编译错误按三类处置，不要改布局

| 症状 | 处置 |
|---|---|
| `MC6023 …必须设置 x:Name 特性而不是 Name` | 该元素改用 `x:Name`（脚本 `-FixLocalNames` 可批量处理） |
| `CS0246 未能找到类型 NameValueItem / IVmModule / ModuleTrainData / TrainDataMgr…` | 属**原厂控件侧基类**，补到 `framework/SunEyeVision.ControlCompat/`（中性命名），不逐个面板各写一份 |
| `CS0308 DelegateCommand<T> 非泛型`、`CS0102 setBtn 已包含定义` 等签名冲突 | 在垫层或映射表里统一（泛型化/改名），面板侧只改引用名 |

**禁止**：为编译通过删控件、改布局、改触发器、简化面板。缺依赖就补依赖或登记缺口。

## 4 资源与语言键

原厂 XAML 常写死 `/Apps.XmlUI;component/Resources/xxx.png` 与 `{DynamicResource …}` 键。按 `control-rename-map.json` 的 `resources` 段映射；映射不到的列入「需新增资源」，不得静默删掉 Image/文案节点。

## 5 结构对比（UI「一致」的机器判据）

迁移后与原厂 XAML 逐项比：

- 元素总数、控件类型直方图
- `x:Name` 集合（是否缺失/新增）
- `Trigger` / `DataTrigger` 数量与条件文本
- `Binding` / `DynamicResource` 路径集合
- 布局属性（`Grid.Row/Column`、`Margin`、`Width/Height`）差异

差异必须逐条解释；「改简洁了」不算理由。

## 6 验收

| 级别 | 判据 |
|---|---|
| L1 | 面板工程与所属控件库 `dotnet build` 0 错误 0 新增警告 |
| L2 | 端口/参数/控件元素名与声明包一致；结构对比差异清单完成 |
| L3 | 实机点参数页 / 训练窗（**用户统一安排，AI 不自行启动**） |

> 2026-12-09 用户指令：迁移期**不做联调、不启 GUI/原厂 VM**，只保证 UI 与算法对标原厂 + 构建通过；报告不得写「已联调」。

## 7 已踩过的坑

- 以 `legacy` 反编译树为源 → 面板可能缺页/旧版；**一律从模块包里的 Control.dll 反编译**。
- 直接把 `-NamespaceMapSpec` 传成 PowerShell 哈希表 → `-File` 调用会参数转换失败；用 `From=To` 字符串数组。
- 脚本文件需 UTF-8 **带 BOM**，否则 Windows PowerShell 5.1 会把中文注释读成乱码并解析失败。
- 面板基类/模板在共享库（`SunEyeVision.XmlUi/styles/paramusercontroldatatemplate.xaml`）里已存在时，不要再造一份；先 grep 资源键。
