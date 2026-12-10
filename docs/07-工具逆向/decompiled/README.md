# 反编译证据索引（本工作区）

本目录是原厂 VisionMaster 4.4.0 托管程序集的反编译结果，**不是产品代码，不参与构建、不被打包**；产品源码不得引用本目录任何文件。

## 一、来源与锚点

| 项 | 值 |
|---|---|
| 源程序集目录 | `C:\Program Files\VisionMaster4.4.0\Applications\myLibs\` |
| 反编译工具 | `ilspycmd`（`~/.dotnet/tools/ilspycmd.cmd`，`-p` 项目模式） |
| 入库日期 | 2026-12-09（运行界面设计与运行模式两批） |

源程序集哈希（换机后用它核对「反编译产物是否对应同一版原件」）：

| 源 DLL | 大小 | SHA-256 |
|---|---|---|
| `FrontendUI.Design.dll` | 2,981,376 B | `0ED30C106BD3B4D5F75DB4A108B7D01F88FEB55910E2621148660F3DBD2C2098` |
| `FrontendUI.WPF.dll` | 715,776 B | `6AFC096AA9BCF2DD4034D35F019E1D9E5B7182EF2CC8DC0E043414E745A06629` |

## 二、已入库内容

| 本目录 | 源程序集 | 用途 | .cs | .xaml | 文件总数 | 体积 |
|---|---|---|---|---|---|---|
| `FrontendUIDesign/` | FrontendUI.Design | 运行界面**设计器**（`EditFrontendUI` 拉起的窗口、工具箱、属性面板、方案内 `DESIGNERBUFFER` 写入） | 331 | 110 | 457 | 3.70 MB |
| `FrontendUIWpf/` | FrontendUI.WPF | 运行界面**运行时**（`Root`/`RootControl` 控件族、`FrontendRootControl` 把 `DESIGNERBUFFER` 解析成界面、二次开发宿主模板） | 130 | 53 | 184 | 1.03 MB |
| `Managed/` | 各工具/启动链程序集 | 既有证据（启动链、全局变量、代码生成等），本批未改动 | — | — | — | — |

> 原厂 `FrontendUI.WPF\Config\` 下的 `App.Config.xaml`、`MainWindow.xaml`、`DefaultDesign.xaml`、`DefaultSubDesign.xaml`、`toolboxcontrol2.xml`、`localized.xml` 是运行界面配置证据，位于安装目录而非本目录；引用时写安装路径原文。

## 三、与产品源码的对应

| 反编译证据 | 本方工程 | 状态 |
|---|---|---|
| `FrontendUIWpf/` | `controls/SunEyeVision.FrontendUI.WPF` | 已批量改名迁入，编译修复中 |
| `FrontendUIDesign/` | `controls/SunEyeVision.FrontendUI.Design` | 已批量改名迁入，编译修复中 |

迁移机械改名表见 `utilities/migrate/rename-table.json`，导入脚本 `utilities/migrate/Import-ManagedPanel.ps1`。
