# 从 ServerSDKAPI/NativeMethods 生成托管内核的未实现函数桩，并把 ServerSDKAPI 的路由改到 PlatformKernel。
# 用法：powershell -NoProfile -ExecutionPolicy Bypass -File utilities\Gen-PlatformKernelStubs.ps1
# 仅在新增/调整 IMVS_* 导出面时重跑；已实现的函数列在 $Implemented，不会生成桩。
[Console]::OutputEncoding = [Text.Encoding]::UTF8
$ErrorActionPreference = 'Stop'

$root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$sdkDir = Join-Path $root 'src\SourceCommon\PlatformSDKCS'
$nativePath = Join-Path $sdkDir 'NativeMethods.cs'
$stubPath = Join-Path $sdkDir 'Kernel\PlatformKernel.Stubs.cs'

# 已在 PlatformKernel.*.cs 中实现的函数（不生成桩）
$Implemented = @(
    'IMVS_CreateHandle', 'IMVS_DestroyHandle', 'IMVS_PF_CreateHandle', 'IMVS_PF_DestroyHandle',
    'IMVS_RegisterOutputPlatformInfoCallBack', 'IMVS_PF_GetErrorMsg',
    'IMVS_SetParamValue', 'IMVS_GetParamValue',
    'IMVS_GetBinaryLength', 'IMVS_GetBinaryData', 'IMVS_SetBinaryData',
    'IMVS_SetModuDisplayName', 'IMVS_GetAllProcessList',
    'IMVS_GetBindGlobalVarParam', 'IMVS_SetModuleParamBinding', 'IMVS_DelModuleParamBinding', 'IMVS_GetModuleParamBindingList',
    'IMVS_BindGlobalVarParam', 'IMVS_UnBindGlobalVarParam',
    'IMVS_GetModuInputIOInfo', 'IMVS_SetModuInputIOInfo', 'IMVS_GetModuOutputIOInfo', 'IMVS_SetModuOutputIOInfo',
    'IMVS_SelfExecuteOneModule', 'IMVS_AddOneModule', 'IMVS_AddOneModuleWithProcId', 'IMVS_CheckUIParamExist',
    'IMVS_GetUIParamValueByKey', 'IMVS_SetUIParamValue', 'IMVS_ReleaseDynamicMemory', 'IMVS_QueryModuleHistoryResult',
    'IMVS_SyncSelfExecuteOneModule',
    'IMVS_AddOneProcess', 'IMVS_DeleteOneProcess', 'IMVS_SetProcName', 'IMVS_GetModuleListInProcess',
    'IMVS_ConnectOneModule', 'IMVS_DisConnectOneModule', 'IMVS_CloseOneModule',
    'IMVS_ExecuteOnce_V30', 'IMVS_ContinousRunStart_V30', 'IMVS_StopExecute_V30',
    'IMVS_SetContinousRunInterval', 'IMVS_SetContinousRunInterval_V30', 'IMVS_GetProcContinousRunInterval',
    'IMVS_QueryModuleRunningState',
    'IMVS_SubscribeResultEx', 'IMVS_UnSubscribeResultEx',
    'IMVS_SetInputInt', 'IMVS_SetInputFloat', 'IMVS_SetInputString', 'IMVS_SetInputImage', 'IMVS_SetInputBytes',
    'IMVS_SetParamValueForImageSource',
    'IMVS_EnableModule', 'IMVS_GetModuleState', 'IMVS_PF_ExecuteOnceEX_V30', 'IMVS_FuzzyQueryUIParamValue',
    'IMVS_CheckSolution', 'IMVS_CheckPassword', 'IMVS_GetSolutionVersion',
    'IMVS_CheckDataEncryptByDongle', 'IMVS_GetEncryptionFromDongle', 'IMVS_DataEncryptByDongle', 'IMVS_DataDecryptByDongle',
    'IMVS_GetDongleSeries', 'IMVS_GetDongleInfo', 'IMVS_PF_GetDongleAuthority', 'IMVS_MakeServerReportDongleInfo',
    'IMVS_SaveSolution', 'IMVS_LoadSolution', 'IMVS_CloseSolution', 'IMVS_GetSolutionPath',
    'IMVS_ShieldProcess', 'IMVS_GetProcedureShieldGlobalCtrl', 'IMVS_GetAllProcedureShieldState',
    'IMVS_SetProcRunParam', 'IMVS_GetProcRunParam', 'IMVS_SetProcedureWaitTime', 'IMVS_GetProcedureWaitTime',
    'IMVS_SetProcedureIO', 'IMVS_GetAllExecutableProcedure',
    'IMVS_GetFirstLayerModuleTree', 'IMVS_SetGroupIO', 'IMVS_GetMultiModuEnableState',
    'IMVS_GetMultiModuleConnect', 'IMVS_AddContainerRelateModule', 'IMVS_GetContainerRelateModuleInfo',
    'IMVS_GetMultiObjectLoadState'
)

if (-not (Test-Path $nativePath)) {
    # NativeMethods.cs 已删除：路由已改完，只需按 ServerSDKAPI 里实际调用的函数名核对桩覆盖
    $api = [IO.File]::ReadAllText((Join-Path $sdkDir 'ServerSDKAPI.cs'))
    $called = [regex]::Matches($api, 'PlatformKernel\.(\w+)\(') | ForEach-Object { $_.Groups[1].Value } | Sort-Object -Unique
    $stubs = [IO.File]::ReadAllText($stubPath)
    $missing = $called | Where-Object { $Implemented -notcontains $_ -and $stubs -notmatch "public static \S+ $_\(" }
    if ($missing) { throw "缺少桩: $($missing -join ', ')" }
    "OK: ServerSDKAPI 调用 $($called.Count) 个函数，桩与实现覆盖完整。"
    exit 0
}

$text = [IO.File]::ReadAllText($nativePath)
$pattern = '(?s)\[DllImport\([^\]]*\)\]\s*public static extern (\S+) (\w+)\(((?:[^()]|\([^()]*\))*)\);'
$decls = [regex]::Matches($text, $pattern)
"extern decls: $($decls.Count)"

$sb = New-Object Text.StringBuilder
[void]$sb.AppendLine('using System;')
[void]$sb.AppendLine('using System.Runtime.InteropServices;')
[void]$sb.AppendLine('using SunEyeVision.SourceCommon.PlatformSDKCS;')
[void]$sb.AppendLine('')
[void]$sb.AppendLine('namespace SunEyeVision.SourceCommon.PlatformSDKCS.Kernel;')
[void]$sb.AppendLine('')
[void]$sb.AppendLine('/// <summary>')
[void]$sb.AppendLine('/// 托管内核尚未实现的导出函数。')
[void]$sb.AppendLine('/// </summary>')
[void]$sb.AppendLine('/// <remarks>')
[void]$sb.AppendLine('/// 本文件由 <c>utilities/Gen-PlatformKernelStubs.ps1</c> 生成，签名与原厂 <c>iMVS-6000PlatformSDK.dll</c> 导出一致；')
[void]$sb.AppendLine('/// 调用任一函数都会显式抛出带函数名的 <see cref="KernelNotSupportedException"/>，不返回错误码，也不返回默认数据。')
[void]$sb.AppendLine('/// 新增实现时，把函数名加进生成脚本的已实现清单并删除对应桩，或直接重跑脚本。')
[void]$sb.AppendLine('/// </remarks>')
[void]$sb.AppendLine('public static partial class PlatformKernel')
[void]$sb.AppendLine('{')

$count = 0
$names = @()
foreach ($d in $decls) {
    $ret = $d.Groups[1].Value
    $name = $d.Groups[2].Value
    if ($Implemented -contains $name) { continue }
    $params = $d.Groups[3].Value
    # 去掉参数上的封送特性（如 [MarshalAs(...)]、[In]、[Out]），保留数组下标 [] 
    $params = [regex]::Replace($params, '\[\s*[A-Za-z][^\]]*\]\s*', '')
    $params = [regex]::Replace($params, '\s+', ' ').Trim()
    [void]$sb.AppendLine("`t/// <summary>未实现：原厂内核导出 <c>$name</c>。</summary>")
    [void]$sb.AppendLine("`tpublic static $ret $name($params) => throw KernelNotSupportedException.For(nameof($name));")
    [void]$sb.AppendLine()
    $count++
    $names += $name
}
[void]$sb.AppendLine('}')
[IO.Directory]::CreateDirectory((Split-Path $stubPath)) | Out-Null
[IO.File]::WriteAllText($stubPath, $sb.ToString(), [Text.UTF8Encoding]::new($false))
"stubs written: $count -> $stubPath"

# 改路由：ServerSDKAPI / GlobalModuleManager / SolutionManager 中的 NativeMethods. -> PlatformKernel.
foreach ($f in 'ServerSDKAPI.cs', 'GlobalModuleManager.cs', 'SolutionManager.cs') {
    $p = Join-Path $sdkDir $f
    $t = [IO.File]::ReadAllText($p)
    $t = $t.Replace('NativeMethods.', 'PlatformKernel.')
    if ($t -notmatch 'using SunEyeVision\.SourceCommon\.PlatformSDKCS\.Kernel;') {
        $t = $t.Replace("namespace SunEyeVision.SourceCommon.PlatformSDKCS;", "using SunEyeVision.SourceCommon.PlatformSDKCS.Kernel;`r`n`r`nnamespace SunEyeVision.SourceCommon.PlatformSDKCS;")
    }
    [IO.File]::WriteAllText($p, $t, [Text.UTF8Encoding]::new($false))
    "routed: $f"
}
