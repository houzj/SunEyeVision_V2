# 05 工程、部署与构建验收

> **本仓当前纪律：每个分支做到"构建通过"即完成本分支的交付；不自行启动程序做验证。**
> 启动验证由用户统一安排（见 06-acceptance.md），AI 不代为启动。

## 1 csproj（照抄 `tools/SunEyeVision.Tool.ContourMatch/` 的现有写法）

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0-windows</TargetFramework>
    <AssemblyName>SunEyeVision.Tool.<工具></AssemblyName>
    <RootNamespace>SunEyeVision.Tool.<工具></RootNamespace>
    <Nullable>disable</Nullable>
    <ImplicitUsings>disable</ImplicitUsings>
    <PackageDir>$(MSBuildThisFileDirectory)..\..\artifacts\Release\SunEyeVision.Host\Modules\<分类>\<工具>\</PackageDir>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="..\..\framework\SunEyeVision.Core\SunEyeVision.Core.csproj" />
    <ProjectReference Include="..\..\contracts\SunEyeVision.Contracts\SunEyeVision.Contracts.csproj" />
    <ProjectReference Include="..\..\framework\SunEyeVision.Data\SunEyeVision.Data.csproj" />
  </ItemGroup>

  <ItemGroup>
    <Reference Include="halcondotnetxl">
      <HintPath>../../libs/halcon/net/halcondotnetxl.dll</HintPath>
      <Private>false</Private>
    </Reference>
  </ItemGroup>

  <Target Name="DeployToolPackage" AfterTargets="Build">
    <MakeDir Directories="$(PackageDir)" />
    <Copy SourceFiles="$(TargetPath)" DestinationFolder="$(PackageDir)" />
  </Target>
</Project>
```

约束：

1. **只引三个框架工程 + HALCON**。要引 `SunEyeVision.PlatformSDKCS`（`CModuleParamBase`/`RoiManager`）时，
   确认 `SunEyeVision.Core` 是否已传递；没有就直接加引用，不要改 `Directory.Build.*`。
2. `Private=false`：HALCON 由宿主目录提供，工具输出目录不许出现第二份。
3. 部署路径必须与声明包同目录（`Modules/<分类>/<工具>/`），否则框架找不到声明或类型。
4. **不要**在 csproj 里加 `OutDir`（历史规则：输出目录由统一规则控制）。

## 2 两个登记

| 登记 | 位置 | 说明 |
|---|---|---|
| 解决方案 | 根 `SunEyeVision.slnx`（`tools/...csproj` 现登记在第 55-56 行附近） | 不登记 = 全量构建不编它 |
| 声明包 | `host/SunEyeVision.Host/SunEyeVision.Host.csproj:194` 的 `modules\**\*` 通配 | 只要放进 `modules/<分类>/<工具>/` 自动复制，无需逐文件登记 |

## 3 构建命令与判定

```bash
# 单工具（开发中反复跑）
dotnet build tools/SunEyeVision.Tool.<工具>/SunEyeVision.Tool.<工具>.csproj -c Release --no-restore

# 宿主（改了声明包或要确认部署产物）
dotnet build host/SunEyeVision.Host/SunEyeVision.Host.csproj -c Release --no-restore

# 全量（发布前 / 契约与序列化边界改动 / 合并集成时，一次即可）
dotnet build SunEyeVision.slnx -c Release --no-restore
```

判定：

- **0 错误**为通过；新增警告要逐条看，不许用 `NoWarn` 压掉。
- 单工具通过不代表宿主能加载：改了 `modules/**` 或工具对外类型名时，必须再构建宿主一次。
- 构建失败先看是不是载荷/引用问题，不要连续重试三次以上（rule-024）。

## 4 部署产物检查（不启动程序）

```powershell
$p = "artifacts\Release\SunEyeVision.Host\Modules\<分类>\<工具>"
Get-ChildItem $p | Select-Object Name, Length
```

通过标准：

- 工具 dll 在包目录内；
- 六个声明文件与图标齐全（`<工具>.xml`、`Algorithm.xml`、`AlgorithmTab.xml`、`Display.xml`、`ToolItemInfo.xml`、`Librarys.Config`）；
- 包目录里**没有**框架 dll、`runtimes/`、语言子目录等污染（规则见 rule-016）。

## 5 分支纪律

| 项 | 约定 |
|---|---|
| 每条线自己的构建产物 | 在自己的工作树/分支里构建，不复制别人的 `artifacts/` |
| 构建通过即分支交付 | 不需要为本分支启动程序 |
| **禁止自行启动** | 产品是单实例：AI 启动会顶掉其它分支正在验收的窗口（实测两台工作树实例互相顶掉）。只能由用户明确要求时启动，并核对 `ExecutablePath` 属于哪个工作树 |
| 合并 | 主线统一集成；集成后按 rule-024 的全量准入条件再跑一次全量构建 |
