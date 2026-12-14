[CmdletBinding()]
param(
    [switch]$CheckOnly,
    [switch]$RequireClean,
    [switch]$Tag,
    [string]$IsccPath,
    [string]$CertificateThumbprint,
    [string]$TimestampUrl = 'https://timestamp.digicert.com',
    [string]$SignToolPath
)

# 发布打包（v2 架构版）。
#
# 2026-12-08 按当前仓库结构重写。旧实现绑定的是 src/UI/SunEyeVision.UI.csproj 与
# SunEyeVision.UI.exe 时代的架构，其中「产品组件清单 product/ToolComponents.props」
# 「--emit-module-declarations」「--toolbox-probe」「载荷 Icons/ 目录」在当前仓库都已不存在，
# 载荷封存与框架来源记录也随之失效，因此这里改为面向 v2 的最小可信链路：
#
#   版本/渠道预检 -> 依赖锁齐全预检 -> 隔离就绪 -> 锁定还原 -> Release 构建
#     -> 自包含 publish -> 合并模块与数据目录 -> 载荷校验 -> 清单与 SHA256
#     -> ISCC 生成安装包 -> 产物哈希 -> 写回版本序号
#
# 明确未迁移（旧架构遗留）：程序内版本探针、载荷逐字节封存比对、产品组件清单、
# 安装验收脚本。代码签名默认关闭，传 -CertificateThumbprint 才启用。

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Release.Common.ps1"

$root = Split-Path -Parent $PSScriptRoot
$artifacts = Join-Path $root 'artifacts'
$slnx = Join-Path $root 'SunEyeVision.slnx'
$versionPath = Join-Path $root 'version.json'
$entryProject = Join-Path $root 'host/SunEyeVision/SunEyeVision.csproj'
$buildOutput = Join-Path $root 'artifacts/Release/SunEyeVision'
$entryExeName = 'SunEyeVision.exe'

# 载荷数据目录白名单：只搬产品自带的声明、语言、主题与配置，不搬运行时生成物
# （AppData.dat / *.sev / *.bak / GlobalUserScript / Temporary / 多语言资源目录）。
$dataDirs = @('Module(sp)', 'Lang', 'LangCFG', 'Config', 'Resources', 'ColorStyle', 'ColorCFG',
    'ErrorCode', 'CalibGuideSample', 'Applications', 'GateWay', 'SunEyeVision.GateWay', 'GlobalScript')
$dataFiles = @('ModulePathGenerate.txt')

$lock = $null; $stage = $null; $versionUpdated = $false; $nextHash = $null

try {
    if (!$CheckOnly) {
        New-Item -ItemType Directory -Force $artifacts | Out-Null
        $lock = [IO.File]::Open("$artifacts/pack-release.lock", 'OpenOrCreate', 'ReadWrite', 'None')
    }

    # ---- 1 预检 ----
    $source = Get-Content $versionPath -Raw | ConvertFrom-Json
    $current = Get-ReleaseIdentity $source
    if ($current.Channel -eq 'local') { throw '正常发布请将 version.json.channel 设为 alpha、beta、rc 或 stable。' }

    # 已存在的发布目录同样占用序号，避免中断后重发时撞号
    foreach ($directory in Get-ChildItem "$root/dist" -Directory -ErrorAction SilentlyContinue) {
        if ($directory.Name -match ('^' + [regex]::Escape($source.version) + '\.(\d+)(?:_|$)')) {
            $source.fileRevision = [math]::Max([int]$source.fileRevision, [int]$Matches[1])
        }
    }

    $head = (Invoke-ReleaseNative git @('-C', $root, 'rev-parse', 'HEAD') -Capture).Trim()
    $dirty = @((Invoke-ReleaseNative git @('-C', $root, 'status', '--porcelain') -Capture) -split "`n" | Where-Object { $_ })
    if ($RequireClean -and $dirty.Count) { throw '-RequireClean 要求先提交工作区改动。' }

    $identity = Get-ReleaseIdentity $source -Next
    $identity.ReleaseDate = Get-Date -Format 'yyyy-MM-dd'
    $releaseVersion = $identity.ReleaseVersion
    $artifactVersion = $identity.ArtifactVersion
    $channel = $identity.Channel
    $setupName = "SunEyeVision-Setup-$artifactVersion-x64"
    $signed = ![string]::IsNullOrWhiteSpace($CertificateThumbprint)

    if (!(Test-Path -LiteralPath $entryProject)) { throw "找不到载荷入口工程：$entryProject" }
    if (!(Test-Path -LiteralPath (Join-Path $buildOutput $entryExeName))) { throw "找不到已构建的主程序：$buildOutput\$entryExeName" }
    if (!$IsccPath) {
        $IsccPath = @('C:/Program Files (x86)/Inno Setup 6/ISCC.exe', 'C:/Program Files/Inno Setup 6/ISCC.exe',
            'D:/Program Files/Inno Setup 6/ISCC.exe', "$env:LOCALAPPDATA/Programs/Inno Setup 6/ISCC.exe") |
            Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
    }
    if (!$IsccPath -or !(Test-Path -LiteralPath $IsccPath)) { throw '找不到 Inno Setup 6；请指定 -IsccPath。' }

    if ($signed) {
        if (!$SignToolPath) { $SignToolPath = (Get-Command signtool.exe -ErrorAction Stop).Source }
        $certificate = Get-Item "Cert:/CurrentUser/My/$CertificateThumbprint" -ErrorAction Stop
        if (!$certificate.HasPrivateKey -or $certificate.NotAfter -le (Get-Date)) { throw '代码签名证书无私钥或已过期。' }
        $usage = @($certificate.Extensions | Where-Object { $_ -is [Security.Cryptography.X509Certificates.X509EnhancedKeyUsageExtension] } |
            ForEach-Object { $_.EnhancedKeyUsages } | Where-Object { $_.Value -eq '1.3.6.1.5.5.7.3.3' })
        if (!$usage.Count) { throw '指定证书不支持代码签名。' }
    }

    [xml]$solution = Get-Content $slnx -Raw
    $projects = @($solution.SelectNodes('//Project') | ForEach-Object { Get-Item (Join-Path $root $_.Path) })
    foreach ($project in $projects) {
        if (!(Test-Path (Join-Path $project.DirectoryName 'packages.lock.json'))) { throw "缺少依赖锁：$($project.FullName)" }
    }

    $hardcoded = @(Get-ChildItem $root -Recurse -File -Include '*.cs', '*.xaml', '*.csproj' -ErrorAction SilentlyContinue |
        Where-Object { $_.FullName -notmatch '[\\/](obj|artifacts|legacy|\.git)[\\/]' } |
        Select-String -SimpleMatch -Pattern $releaseVersion -List -ErrorAction SilentlyContinue).Count

    Write-Host "目标 $artifactVersion | 产品/文件版本 $releaseVersion | 渠道 $channel | 签名=$signed | Commit $($head.Substring(0,8)) | 工作区改动 $($dirty.Count) | 硬编码版本命中 $hardcoded"
    Write-Host "ISCC: $IsccPath"

    # artifacts 根目录整洁守卫：一次性验证文件散落在根即拒绝发布（2026-12-10 建立）。
    $layoutGuard = Join-Path $root 'build/Verify-ArtifactsLayout.ps1'
    & $layoutGuard -Root $artifacts -Quiet
    if ($LASTEXITCODE -ne 0) { throw 'artifacts 根目录整洁守卫未通过，拒绝发布（先清理散落文件）。' }

    # 声明包必须等于原厂模块包：改名或内容漂移直接拦住发布（2026-12-08 审核基线）。
    $verifyScript = Join-Path $root 'utilities/verify-module-packages.ps1'
    if (Test-Path -LiteralPath $verifyScript) {
        & $verifyScript -Root $root -OutDir (Join-Path $root '.builds\audit') -Strict
        if ($LASTEXITCODE -ne 0) { throw '声明包与原厂模块包不一致（见 .builds/audit/module-packages.csv），拒绝发布。' }
    }

    if ($CheckOnly) { Write-Host '只读预检通过；未递增版本。'; return }

    # ---- 2 隔离就绪 ----
    $buildId = (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + $head.Substring(0, 8)
    $stage = Join-Path $artifacts "staging/$buildId"
    # 单产品根形态（2026-12-10）：载荷根 = 安装目录本身 = 主程序目录。
    # 伴随进程在主程序目录下级 LogService\（宿主 Program.cs:89 按 BaseDirectory\LogService 定位）。
    # 安装后就是一个 SunEyeVision\ 根，与原厂 Applications\ 同构；打包只需复制这一个根。
    $payloadRoot = Join-Path $stage 'payload'
    $app = $payloadRoot
    $logServiceDir = Join-Path $app 'LogService'
    New-Item -ItemType Directory -Force $app, $logServiceDir | Out-Null
    Start-Transcript "$stage/pack.log" | Out-Null

    # 清掉本次构建输出下所有进程（主程序、服务端、日志服务三个目录都要覆盖），否则 pdb/dll 被占用
    Get-Process | Where-Object { $_.Path -like "*$([IO.Path]::DirectorySeparatorChar)artifacts$([IO.Path]::DirectorySeparatorChar)Release$([IO.Path]::DirectorySeparatorChar)*" } |
        Stop-Process -Force -ErrorAction SilentlyContinue
    Get-Process -Name 'SunEyeVision', 'SunEyeVision.Server', 'SunEyeVision.LogService' -ErrorAction SilentlyContinue |
        Where-Object { $_.Path -like "*artifacts*" } | Stop-Process -Force -ErrorAction SilentlyContinue
    Start-Sleep -Seconds 2

    $buildArgs = @("-p:Version=$releaseVersion", "-p:FileVersion=$releaseVersion", "-p:PackageVersion=$($identity.PackageVersion)",
        "-p:VersionChannel=$channel", "-p:VersionReleaseDate=$($identity.ReleaseDate)",
        '-p:ContinuousIntegrationBuild=true', '-p:UseSharedCompilation=false')

    # ---- 3 还原与构建 ----
    Invoke-ReleaseNative dotnet (@('restore', $slnx, '--locked-mode') + $buildArgs)
    Invoke-ReleaseNative dotnet (@('build', $slnx, '-c', 'Release', '--no-restore', '-m:1', '-v:minimal') + $buildArgs)

    # ---- 4 发布载荷（多进程，net10 框架依赖）----
    # 【net10 框架依赖】普通 publish（不带 -r/--self-contained），exe 不含运行时。
    # .NET 10 Desktop Runtime 由安装包内置离线包引导安装（见 iss 的 Net10 检测），
    # 避免自包含 exe 的 CET/Shadow Stack 在新旧系统上的兼容差异。
    Invoke-ReleaseNative dotnet (@('publish', $entryProject, '-c', 'Release',
        '--no-restore', "-p:PublishDir=$app/", '-p:PublishSingleFile=false') + $buildArgs)

    # 日志服务：与主程序同生共死，宿主按主程序根下 LogService\ 定位，单独发布
    $logServiceProject = Join-Path $root 'host/SunEyeVision.LogService/SunEyeVision.LogService.csproj'
    Invoke-ReleaseNative dotnet (@('publish', $logServiceProject, '-c', 'Release',
        '--no-restore', "-p:PublishDir=$logServiceDir/", '-p:PublishSingleFile=false') + $buildArgs)
    # 日志服务配置（LogConfig.ini）是输出目录里的内容文件，publish 不一定带，从构建输出补齐
    # 单产品根形态（2026-12-10）：构建输出在 SunEyeVision\LogService\ 子目录，不再是兄弟目录
    $logServiceBuild = Join-Path $root 'artifacts/Release/SunEyeVision/LogService'
    if (Test-Path $logServiceBuild) {
        foreach ($cfg in Get-ChildItem $logServiceBuild -File -Include '*.ini') {
            Copy-Item -LiteralPath $cfg.FullName -Destination $logServiceDir -Force
        }
    }

    # 双进程服务端：与控制台同目录，net10 框架依赖发布（运行时由安装包引导）
    $serverProject = Join-Path $root 'host/SunEyeVision.Server/SunEyeVision.Server.csproj'
    Invoke-ReleaseNative dotnet (@('publish', $serverProject, '-c', 'Release',
        '--no-restore', "-p:PublishDir=$app/", '-p:PublishSingleFile=false') + $buildArgs)

    foreach ($dir in $dataDirs) {
        $from = Join-Path $buildOutput $dir
        if (Test-Path -LiteralPath $from) { Copy-Item -LiteralPath $from -Destination $app -Recurse -Force }
        else { Write-Host "跳过不存在的数据目录：$dir" }
    }
    foreach ($file in $dataFiles) {
        $from = Join-Path $buildOutput $file
        if (Test-Path -LiteralPath $from) { Copy-Item -LiteralPath $from -Destination $app -Force }
    }
    Get-ChildItem $app -Recurse -File | Where-Object { $_.Extension -in '.pdb', '.log' } | Remove-Item -Force

    # ---- 5 载荷校验 ----
    # 【net10 框架依赖】runtimeconfig.json 是必需清单，恢复校验
    foreach ($required in @($entryExeName, 'SunEyeVision.Server.exe', 'SunEyeVision.runtimeconfig.json',
            'halcondotnetxl.dll', 'halcon.dll', 'ModulePathGenerate.txt', 'Module(sp)', 'Resources', 'Config')) {
        if (!(Test-Path -LiteralPath (Join-Path $app $required))) { throw "载荷缺失：$required" }
    }
    if (!(Test-Path -LiteralPath (Join-Path $logServiceDir 'SunEyeVision.LogService.exe'))) { throw '载荷缺失：SunEyeVision.LogService\SunEyeVision.LogService.exe' }
    $exeVersion = (Get-Item (Join-Path $app $entryExeName)).VersionInfo.FileVersion
    if ($exeVersion -ne $releaseVersion) { throw "载荷文件版本不一致：exe=$exeVersion 期望=$releaseVersion" }
    $logServiceVersion = (Get-Item (Join-Path $logServiceDir 'SunEyeVision.LogService.exe')).VersionInfo.FileVersion
    if ($logServiceVersion -ne $releaseVersion) { throw "日志服务版本不一致：$logServiceVersion 期望=$releaseVersion" }
    if (Test-Path -LiteralPath (Join-Path $app 'plugins')) { throw '旧 SDK 插件目录不得进入载荷' }
    foreach ($file in Get-ChildItem $app -Recurse -File) {
        if ($file.Name -match '\.Tests\.(dll|exe)$') { throw "测试程序集混入载荷：$($file.Name)" }
        if ($file.Name -match '^SunEyeVision.*\.dll$' -and $file.VersionInfo.FileVersion -and
            $file.VersionInfo.FileVersion -ne $releaseVersion) { throw "载荷版本不一致：$($file.Name)" }
    }
    $moduleRoot = Join-Path $app 'Module(sp)'
    $moduleCount = @(Get-ChildItem $moduleRoot -Recurse -Directory | Where-Object { Test-Path (Join-Path $_.FullName 'ToolItemInfo.xml') }).Count
    if ($moduleCount -eq 0) { throw '载荷缺少模块声明（Module(sp) 下没有 ToolItemInfo.xml）' }

    # ---- 6 清单与哈希（覆盖载荷根下全部进程目录）----
    $entries = @(Get-ChildItem $payloadRoot -Recurse -File | Sort-Object FullName | ForEach-Object {
            $rel = $_.FullName.Substring($payloadRoot.Length + 1).Replace('\', '/')
            "$rel|$((Get-FileHash $_.FullName -Algorithm SHA256).Hash)|$($_.Length)"
        })
    $payloadSha = [BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash(
            [Text.Encoding]::UTF8.GetBytes(($entries -join "`n")))).Replace('-', '')

    # ---- 7 生成安装包 ----
    $branding = Get-InstallerBranding $channel $artifactVersion
    $definitions = [ordered]@{
        AppVersion     = $releaseVersion
        ReleaseVersion = $artifactVersion
        Channel        = $channel
        AppDisplayName = $branding.DisplayName
        AppId          = $branding.AppId
        DefaultDir     = $branding.DefaultDir
        ReleaseDir     = $payloadRoot
        OutputDir      = "$stage/output"
        OutputBaseName = $setupName
        AppIcon        = (Join-Path $root 'host/SunEyeVision/app.ico')
        AssociationId  = $branding.AssociationId
    }
    # 【net10】.NET 10 Desktop Runtime 离线安装包（第三方不入库，需预先下载到 installer/third-party/）
    $netRuntimeInstaller = Join-Path $PSScriptRoot 'third-party/windowsdesktop-runtime-10.0.16-win-x64.exe'
    if (!(Test-Path -LiteralPath $netRuntimeInstaller)) {
        throw "缺少 .NET 10 Desktop Runtime 离线安装包：$netRuntimeInstaller。请从 https://dotnet.microsoft.com/download/dotnet-framework/net10 下载 Desktop Runtime 10.0.16 x64 离线版放入 installer/third-party/。"
    }
    $definitions['NetRuntimeInstaller'] = $netRuntimeInstaller
    New-Item -ItemType Directory -Force "$stage/output" | Out-Null
    $isccArgs = @('/Qp')
    foreach ($key in $definitions.Keys) { $isccArgs += "/D$key=$($definitions[$key])" }
    $isccArgs += "$PSScriptRoot/SunEyeVision.iss"
    Invoke-ReleaseNative $IsccPath $isccArgs

    $setup = "$stage/output/$setupName.exe"
    if (!(Test-Path -LiteralPath $setup)) { throw "安装包未生成：$setup" }
    if ($signed) {
        Invoke-ReleaseNative $SignToolPath @('sign', '/sha1', $CertificateThumbprint, '/fd', 'SHA256', '/tr', $TimestampUrl, '/td', 'SHA256', $setup)
        Invoke-ReleaseNative $SignToolPath @('verify', '/pa', $setup)
    }
    $setupSha = (Get-FileHash $setup -Algorithm SHA256).Hash
    [IO.File]::WriteAllText("$setup.sha256", $setupSha, [Text.UTF8Encoding]::new($false))

    $manifest = [ordered]@{
        productVersion       = $artifactVersion
        releaseVersion       = $releaseVersion
        fileVersion          = $releaseVersion
        packageVersion       = $identity.PackageVersion
        channel              = $channel
        releaseDate          = $identity.ReleaseDate
        commit               = $head
        workingTreeClean     = ($dirty.Count -eq 0)
        dirtyFiles           = $dirty
        buildId              = $buildId
        schemaVersion        = $identity.SchemaVersion
        runtime              = 'net10.0'
        selfContained        = $false
        signed               = $signed
        moduleCount          = $moduleCount
        payloadFileCount     = $entries.Count
        payloadSha256        = $payloadSha
        setupFile            = "$setupName.exe"
        setupSha256          = $setupSha
        installerAppId       = $branding.AppId
        associationId        = $branding.AssociationId
        displayName          = $branding.DisplayName
        processes            = @('SunEyeVision/SunEyeVision.exe', 'SunEyeVision/SunEyeVision.Server.exe',
            'SunEyeVision/LogService/SunEyeVision.LogService.exe')
        hardcodedVersionHits = $hardcoded
    }
    [IO.File]::WriteAllText("$stage/output/release-manifest-$artifactVersion.json",
        ($manifest | ConvertTo-Json -Depth 6) + "`n", [Text.UTF8Encoding]::new($false))

    # ---- 8 落库与版本写回 ----
    $destination = "$root/dist/$artifactVersion"
    if (Test-Path -LiteralPath $destination) { throw "目标已存在：$destination" }
    New-Item -ItemType Directory -Force (Split-Path $destination) | Out-Null

    $source.fileRevision = $identity.Revision
    $source.releaseDate = $identity.ReleaseDate
    [IO.File]::WriteAllText("$stage/version-next.json", ($source | ConvertTo-Json -Depth 6) + "`n", [Text.UTF8Encoding]::new($false))
    $nextHash = (Get-FileHash "$stage/version-next.json").Hash

    Move-Item -LiteralPath "$stage/output" -Destination $destination
    [IO.File]::Replace("$stage/version-next.json", $versionPath, "$stage/version-before.json")
    $versionUpdated = $true

    if ($Tag) {
        Invoke-ReleaseNative git @('-C', $root, 'tag', "v$artifactVersion")
        Write-Host "已创建标签 v$artifactVersion"
    }

    Write-Host ''
    Write-Host '== 发布结果 =='
    Write-Host "版本          : $artifactVersion（$channel）"
    Write-Host "安装包        : $destination/$setupName.exe"
    Write-Host "安装包 SHA256 : $setupSha"
    Write-Host "发布清单      : $destination/release-manifest-$artifactVersion.json"
    Write-Host "载荷文件数    : $($entries.Count)   模块声明数: $moduleCount"
    Write-Host "commit        : $head"
    Write-Host "硬编码版本    : $hardcoded"
    Write-Host "版本序号已写回 version.json（fileRevision=$($identity.Revision)），下次发布自动递增。"
} catch {
    if ($versionUpdated -and (Get-FileHash $versionPath).Hash -eq $nextHash) { [IO.File]::Replace("$stage/version-before.json", $versionPath, $null) }
    Write-Error "发布失败；诊断目录 $stage。$($_.Exception.Message)" -ErrorAction Continue
    exit 1
} finally {
    try { Stop-Transcript | Out-Null } catch { }
    if ($lock) { $lock.Dispose() }
}
