; 依赖：Inno Setup 6.7.3（编译器本体）。官方下载：https://jrsoftware.org/isdl.php
; 说明：第三方安装器体积 10.3MB，**不入库**（见 .gitignore 的 installer/third-party/），
;       本机自行安装 Inno Setup 6.7.3 后即可用本脚本编译生成安装包。
;
; 版本/渠道/显示名/AppId/安装目录/载荷目录/输出目录由本次打包调用的 /D 参数注入。
; releaseVersion 是发布语义版本；AppVersion 是四段 Windows 文件版本。

; All release definitions come from the current script invocation. Never load stale fragments.
#ifndef ReleaseVersion
  #error "Run installer/Pack-Release.ps1 to provide release definitions."
#endif
#ifndef AssociationId
  #error "AssociationId must be provided by Pack-Release.ps1."
#endif

#ifndef AppName
  #define AppName "SunEyeVision"
#endif

; 【net10】.NET 10 Desktop Runtime 离线安装包（由 Pack-Release.ps1 注入，第三方不入库）
#ifndef NetRuntimeInstaller
  #define NetRuntimeInstaller "..\third-party\windowsdesktop-runtime-10.0.16-win-x64.exe"
#endif

; 版本真源由打包脚本注入；默认值仅供本地自测，禁止作为发布版本
#ifndef AppVersion
  #define AppVersion "0.0.0-local"
#endif

; 渠道：local / alpha / beta / rc / stable
#ifndef Channel
  #define Channel "local"
#endif

; 安装显示名包含完整版本；目录与 AppId 不随版本变化
#ifndef AppDisplayName
  #define AppDisplayName AppName
#endif

; 正常渠道共享升级身份；仅 local 使用独立 AppId
#ifndef AppId
  #define AppId "{{7A2E9C41-3B58-4C7E-9E31-2F6D8B1A5C04}"
#endif

; 安装目录名（autopf 下）：正常发布 SunEyeVision，本地包 SunEyeVision Local
#ifndef DefaultDir
  #define DefaultDir AppName
#endif

#ifndef AppPublisher
  #define AppPublisher "SunEyeVision"
#endif

#ifndef AppExeName
  #define AppExeName "SunEyeVision.exe"
#endif

; 安装包图标来源 = 应用程序自身的图标（与 host/SunEyeVision/SunEyeVision.csproj 的 ApplicationIcon 一致）
#ifndef AppIcon
  #define AppIcon "..\host\SunEyeVision\app.ico"
#endif

; Release 载荷目录（由打包脚本注入；默认值仅供本地双击编译）
#ifndef ReleaseDir
  #define ReleaseDir "..\artifacts\Release\SunEyeVision"
#endif

#ifndef OutputDir
  #define OutputDir "..\dist"
#endif

; 产物名：正式版不带渠道名，其余带（由打包脚本注入；此处仅为本地双击编译的默认值）
#ifndef OutputBaseName
  #define OutputBaseName "SunEyeVision-Setup-" + AppVersion + "-" + Channel + "-x64"
#endif

[Setup]
AppId={#AppId}
; Runtime marker lives until process exit, including save/cleanup and cancelled close prompts.
AppMutex=Global\SunEyeVision.Running
AppName={#AppDisplayName}
AppVersion={#ReleaseVersion}
AppPublisher={#AppPublisher}
; 安装包自身的版本资源：不声明则右键属性"版本"为空
; （VersionInfoVersion 必须是四段纯数字，故产品版本采用四段方案，见 rule-022）
VersionInfoVersion={#AppVersion}
VersionInfoProductVersion={#AppVersion}
VersionInfoProductTextVersion={#ReleaseVersion}
VersionInfoProductName={#AppDisplayName}
VersionInfoCompany={#AppPublisher}
VersionInfoDescription={#AppDisplayName} 安装程序
VersionInfoCopyright=Copyright (C) SunEyeVision
DefaultDirName={autopf}\{#DefaultDir}
; 开始菜单组用固定名（不带版本），覆盖安装不产生多个菜单组。
DefaultGroupName={#AppName}
; 【覆盖安装】没装过→默认 {autopf}\SunEyeVision；装过→自动显示上次安装路径；用户也可 Browse 改。
UsePreviousAppDir=yes
; 菜单组沿用上次（与固定组名一致，保持升级体验连续）。
UsePreviousGroup=yes
OutputDir={#OutputDir}
OutputBaseFilename={#OutputBaseName}
; 启动速度权衡：max 用 64MB 字典，178MB 包在向导显示前的引导阶段初始化很慢（用户实测等待久）。
; normal 字典 16MB，引导明显加快；压缩率略低、包稍大，但安装体验优先。
Compression=lzma2/normal
SolidCompression=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin
WizardStyle=modern
UninstallDisplayName={#AppDisplayName}
UninstallDisplayIcon={app}\{#AppExeName}
SetupIconFile={#AppIcon}
ChangesAssociations=yes

[Files]
; 单产品根部署（Pack-Release.ps1:127 起 payloadRoot = stage/payload，程序文件直接在根）：
; 主程序（含双进程服务端 SunEyeVision.Server.exe）装在 {app}；
; 日志服务是主程序根下的 LogService\ 子目录（宿主 Program.cs:89 按 BaseDirectory\LogService 定位），
; 故从 payload\LogService 装到 {app}\LogService。旧的 SunEyeVision\* / 同级 LogService 是
; 12-08 单产品根改造前的结构，ISCC 曾报 "No files found matching ReleaseDir\SunEyeVision\*"。
Source: "{#ReleaseDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "{#ReleaseDir}\LogService\*"; DestDir: "{app}\LogService"; Flags: ignoreversion recursesubdirs createallsubdirs
; 【net10】运行时离线包：不随安装复制，仅在检测到系统缺 .NET 10 Desktop Runtime 时按需解压到 {tmp} 静默安装
Source: "{#NetRuntimeInstaller}"; DestDir: "{tmp}"; Flags: dontcopy

[Registry]
; 文件关联（仅当前用户 HKCU，无需管理员）：使 .Sev 在资源管理器中显示应用图标，且双击可打开。
; 与程序内 FileAssociationService 写入同一 ProgID（SunEyeVision.SolutionFile）；安装后即刻生效，
; 不再依赖"程序首次运行"（旧行为导致注册表指向失效路径后永不更新）。
#if Channel != "local"
Root: HKCU; Subkey: "Software\Classes\.Sev"; ValueType: string; ValueName: ""; ValueData: "{#AssociationId}"; Check: ShouldRegisterDefaultAssociation
Root: HKLM; Subkey: "Software\SunEyeVision"; ValueType: string; ValueName: "InstallLocation"; ValueData: "{app}"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Classes\Applications\SunEyeVision.exe\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: """{app}\{#AppExeName}"",0"; Flags: uninsdeletekey
Root: HKCU; Subkey: "Software\Classes\Applications\SunEyeVision.exe\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#AppExeName}"" ""%1"""; Flags: uninsdeletekey
#else
Root: HKLM; Subkey: "Software\SunEyeVision\Local"; ValueType: string; ValueName: "InstallLocation"; ValueData: "{app}"; Flags: uninsdeletevalue
#endif
Root: HKCU; Subkey: "Software\Classes\.Sev\OpenWithProgids"; ValueType: string; ValueName: "{#AssociationId}"; ValueData: ""; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Classes\{#AssociationId}"; ValueType: string; ValueName: ""; ValueData: "{#AppDisplayName} 解决方案文件"; Flags: uninsdeletekey
Root: HKCU; Subkey: "Software\Classes\{#AssociationId}\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: """{app}\{#AppExeName}"",0"
Root: HKCU; Subkey: "Software\Classes\{#AssociationId}\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#AppExeName}"" ""%1"""
Root: HKCU; Subkey: "Software\Classes\{#AssociationId}\shell\edit\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#AppExeName}"" ""%1"""

[InstallDelete]
Type: files; Name: "{autoprograms}\{code:GetPreviousShortcutName}.lnk"
Type: files; Name: "{autodesktop}\{code:GetPreviousShortcutName}.lnk"
#if Channel != "local"
Type: files; Name: "{autoprograms}\SunEyeVision Preview.lnk"
Type: files; Name: "{autodesktop}\SunEyeVision Preview.lnk"
#endif

; 【覆盖安装兼容】清除老版本(net10 自包含)独有的运行时宿主文件。
; 新包是 net10 框架依赖，运行时由系统提供，不需要随程序携带这些宿主文件。
; 逐个精确删除，不误删框架依赖仍需要的第三方 DLL（如 Newtonsoft/CodeAnalysis）。
; runtimeconfig.json 不删——框架依赖需要它，由新包直接覆盖写入。
Type: files; Name: "{app}\coreclr.dll"
Type: files; Name: "{app}\clrjit.dll"
Type: files; Name: "{app}\hostfxr.dll"
Type: files; Name: "{app}\hostpolicy.dll"
Type: files; Name: "{app}\System.Private.CoreLib.dll"

[Icons]
Name: "{autoprograms}\{#AppDisplayName}"; Filename: "{app}\{#AppExeName}"; IconFilename: "{app}\{#AppExeName}"; IconIndex: 0
Name: "{autodesktop}\{#AppDisplayName}"; Filename: "{app}\{#AppExeName}"; IconFilename: "{app}\{#AppExeName}"; IconIndex: 0; Tasks: desktopicon

[Tasks]
; 内测版默认创建桌面快捷方式（用户仍可在安装向导里取消）
Name: "desktopicon"; Description: "创建桌面快捷方式"; GroupDescription: "附加图标："

[Run]
Filename: "{app}\{#AppExeName}"; Description: "启动 {#AppDisplayName}"; Flags: nowait postinstall skipifsilent

[Code]
var
  MaintenanceHandle: LongWord;
  MaintenanceOwned: Boolean;
  NeedNetRuntime: Boolean;
  NetAlreadyInstalled: Boolean;
  NetChecked: Boolean;
  lblNetChecking: TLabel;
  NetRuntimePage: TWizardPage;
  rbNetAuto: TRadioButton;
  rbNetManual: TRadioButton;
  rbNetCancel: TRadioButton;

{ 【net10 运行时检测 + 内置离线包静默安装】
  程序目标 .NET 10（框架依赖），需系统安装 Microsoft.WindowsDesktop.App 10.x。
  检测：注册 HKLM\SOFTWARE\dotnet\Setup\InstalledVersions\x64\SharedFX\Microsoft.WindowsDesktop.App 的 10.x 版本值。
  检测到缺失时，把随包内置的 Desktop Runtime 10.0.16 离线包（dontcopy）解压到临时目录
  静默安装 /quiet /norestart，无需联网。安装失败则阻断。 }

function Net10DesktopInstalled(): Boolean;
var
  FindRec: TFindRec;
  V: String;
begin
  Result := False;
  { 安装器是 32 位进程，默认会被系统重定向：
      HKLM\SOFTWARE        -> HKLM\SOFTWARE\WOW6432Node
      pf 常量              -> Program Files (x86)
    必须用 HKLM64 和 pf64 常量显式访问 64 位真实位置，否则已装 .NET10 的机器会被误判缺失。 }
  { ① 目录检测最可靠：Microsoft.WindowsDesktop.App 下任意 10.* 版本目录 }
  if FindFirst(ExpandConstant('{pf64}\dotnet\shared\Microsoft.WindowsDesktop.App\10.*'), FindRec) then
  begin
    try
      Result := (FindRec.Attributes and $10) <> 0;  { FILE_ATTRIBUTE_DIRECTORY }
    finally
      FindClose(FindRec);
    end;
  end;
  { ② 注册表 64 位视图兜底（自定义安装路径的场景） }
  if not Result then
  begin
    if RegQueryStringValue(HKLM64, 'SOFTWARE\dotnet\Setup\InstalledVersions\x64\sharedfx\Microsoft.WindowsDesktop.App', '10.0.16', V) then
      Result := True
    else if RegQueryStringValue(HKLM64, 'SOFTWARE\dotnet\Setup\InstalledVersions\x64\sharedfx\Microsoft.WindowsDesktop.App', '10.0.15', V) then
      Result := True;
  end;
end;

function InitializeSetup(): Boolean;
begin
  // 检测与选择移到 InitializeWizard 的自定义页，给用户三种选择，不再用 Yes/No 二选一。
  Result := True;
  NeedNetRuntime := False;
end;

{ 填充 .NET 页内容：检测在此执行（此时向导界面已显示），不在 InitializeWizard 里卡界面。
  - 已安装：显示"已检测到"状态文本，下一步直接继续安装；
  - 未安装：三选一（自动安装内置离线包 / 打开官网自己装 / 取消安装）。 }
procedure RenderNetPage();
var
  S: String;
  L: TLabel;
begin
  if NetChecked then
    Exit;
  NetChecked := True;

  NetAlreadyInstalled := Net10DesktopInstalled();

  // 移除"正在检测"占位标签
  if lblNetChecking <> nil then
  begin
    lblNetChecking.Free;
    lblNetChecking := nil;
  end;

  if NetAlreadyInstalled then
  begin
    L := TLabel.Create(NetRuntimePage);
    L.Parent := NetRuntimePage.Surface;
    L.Left := 10;
    L.Top := 16;
    L.Width := WizardForm.InnerPage.Width - 40;
    L.Height := 64;
    L.WordWrap := True;
    L.Caption := '✓ 已检测到 Microsoft .NET 10 Desktop Runtime。' + #13#10 +
      '运行时已就绪，无需额外安装。点击"下一步"继续安装本程序。';
    Exit;
  end;

  S := '① 自动安装内置运行时（推荐）—— 安装包已内置离线包，无需联网，安装完成后继续本程序安装。';
  rbNetAuto := TRadioButton.Create(NetRuntimePage);
  rbNetAuto.Parent := NetRuntimePage.Surface;
  rbNetAuto.Caption := S;
  rbNetAuto.Left := 10;
  rbNetAuto.Top := 10;
  rbNetAuto.Width := WizardForm.InnerPage.Width - 40;
  rbNetAuto.Height := 34;
  rbNetAuto.Checked := True;

  S := '② 我自己手动安装 —— 打开微软官方下载页，安装后请重新运行本安装程序。';
  rbNetManual := TRadioButton.Create(NetRuntimePage);
  rbNetManual.Parent := NetRuntimePage.Surface;
  rbNetManual.Caption := S;
  rbNetManual.Left := 10;
  rbNetManual.Top := 56;
  rbNetManual.Width := WizardForm.InnerPage.Width - 40;
  rbNetManual.Height := 34;

  S := '③ 取消安装 —— 不安装运行时，也不安装本程序。';
  rbNetCancel := TRadioButton.Create(NetRuntimePage);
  rbNetCancel.Parent := NetRuntimePage.Surface;
  rbNetCancel.Caption := S;
  rbNetCancel.Left := 10;
  rbNetCancel.Top := 102;
  rbNetCancel.Width := WizardForm.InnerPage.Width - 40;
  rbNetCancel.Height := 34;
end;

{ 【.NET 运行时页】仅建空页 + "正在检测"占位；实际检测延迟到该页显示时(CurPageChanged)，
  让向导界面先出现，不在建窗口阶段卡住。 }
procedure InitializeWizard();
begin
  NetChecked := False;
  NetRuntimePage := CreateCustomPage(wpWelcome,
    'Microsoft .NET 10 Desktop Runtime',
    '本程序基于 .NET 10 桌面运行时，安装程序会先检查系统是否已安装。');

  lblNetChecking := TLabel.Create(NetRuntimePage);
  lblNetChecking.Parent := NetRuntimePage.Surface;
  lblNetChecking.Left := 10;
  lblNetChecking.Top := 16;
  lblNetChecking.Width := WizardForm.InnerPage.Width - 40;
  lblNetChecking.Height := 40;
  lblNetChecking.WordWrap := True;
  lblNetChecking.Caption := '正在检测系统是否已安装 .NET 10 桌面运行时，请稍候…';
end;

{ 进入 .NET 页时才做检测与填充，界面已经显示出来。 }
procedure CurPageChanged(CurPageID: Integer);
begin
  if (NetRuntimePage <> nil) and (CurPageID = NetRuntimePage.ID) then
    RenderNetPage();
end;

function NextButtonClick(CurPageID: Integer): Boolean;
var
  ResultCode: Integer;
begin
  Result := True;
  if (NetRuntimePage = nil) or (CurPageID <> NetRuntimePage.ID) then
    Exit;

  RenderNetPage();  // 兜底：保证检测完成、控件已创建（幂等，重复调用安全）
  NeedNetRuntime := False;
  // 已安装：状态页只作展示，直接放行（radio 控件此时未创建，绝不访问）。
  if NetAlreadyInstalled then
    Exit;

  // 手动安装分支：重新点 Next 时重新检测，用户装好后即可继续，避免反复打开下载页的死循环。
  if (rbNetManual <> nil) and rbNetManual.Checked then
  begin
    if Net10DesktopInstalled() then
    begin
      NetAlreadyInstalled := True;
      Exit;  // 已装好，继续安装
    end;
    ShellExec('open', 'https://dotnet.microsoft.com/download/dotnet/10.0/runtime',
      '', '', SW_SHOWNORMAL, ewNoWait, ResultCode);
    Result := False;
    MsgBox('已打开 .NET 10 下载页。安装好后，请回到本安装程序再次点击"下一步"。', mbInformation, MB_OK);
  end
  else if (rbNetCancel <> nil) and rbNetCancel.Checked then
  begin
    Result := False;
    MsgBox('已取消安装。请先安装 .NET 10 Desktop Runtime 后再运行本安装程序。', mbInformation, MB_OK);
  end
  else
  begin
    // 自动安装：CurStepChanged(ssInstall) 里解压内置离线包并静默安装。
    NeedNetRuntime := True;
  end;
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  ResultCode: Integer;
  InstallExe: String;
begin
  if (CurStep = ssInstall) and NeedNetRuntime then
  begin
    if not Net10DesktopInstalled() then
    begin
      InstallExe := ExpandConstant('{tmp}\windowsdesktop-runtime-10.0.16-win-x64.exe');
      try
        ExtractTemporaryFile('windowsdesktop-runtime-10.0.16-win-x64.exe');
      except
        MsgBox('无法解压内置 .NET 10 运行时安装包，安装中止。', mbError, MB_OK);
        Abort();
      end;
      if not Exec(InstallExe, '/quiet /norestart', '', SW_SHOWNORMAL, ewWaitUntilTerminated, ResultCode) then
      begin
        MsgBox('启动 .NET 10 运行时安装失败，请手动安装后重试。', mbError, MB_OK);
        Abort();
      end;
      // 3010 表示需要重启，视为成功
      if (ResultCode <> 0) and (ResultCode <> 3010) then
      begin
        MsgBox('.NET 10 运行时安装未成功（代码 ' + IntToStr(ResultCode) + '），请手动安装后重试。', mbError, MB_OK);
        Abort();
      end;
      if not Net10DesktopInstalled() then
      begin
        MsgBox('.NET 10 运行时安装后仍未检测到，请重启电脑后重试安装本程序。', mbError, MB_OK);
        Abort();
      end;
    end;
  end;
end;

function CreateMaintenanceMutex(Attributes: LongWord; InitialOwner: Boolean; Name: String): LongWord;
  external 'CreateMutexW@kernel32.dll stdcall';
function WaitForMaintenanceMutex(Handle, Milliseconds: LongWord): LongWord;
  external 'WaitForSingleObject@kernel32.dll stdcall';
function ReleaseMaintenanceMutex(Handle: LongWord): Boolean;
  external 'ReleaseMutex@kernel32.dll stdcall';
function CloseMaintenanceHandle(Handle: LongWord): Boolean;
  external 'CloseHandle@kernel32.dll stdcall';

procedure ReleaseMaintenanceGate;
begin
  if MaintenanceHandle <> 0 then
  begin
    if MaintenanceOwned then ReleaseMaintenanceMutex(MaintenanceHandle);
    CloseMaintenanceHandle(MaintenanceHandle);
    MaintenanceHandle := 0;
    MaintenanceOwned := False;
  end;
end;

{ 0 = stopped, 1 = running, 2 = cannot verify. Covers legacy versions without AppMutex. }
function ApplicationRunningState: Integer;
var
  Locator, Services, Processes: Variant;
  Index, Total: Integer;
  ExePath, TargetPath: String;
begin
  { 主判据：运行中的实例会持有该全局互斥量（[Setup] AppMutex 同源）。 }
  if CheckForMutexes('Global\SunEyeVision.Running') then
  begin
    Result := 1;
    Exit;
  end;
  Result := 0;
  { 兼容不持有互斥量的旧版本：按可执行文件路径比对，只拦本次安装目录里的实例。
    已退出但句柄未释放的僵尸进程在 WMI 里仍可见且取属性会抛异常，
    因此逐项容错；WMI 整体失败时以互斥量结论为准，不阻断卸载。 }
  try
    Locator := CreateOleObject('WbemScripting.SWbemLocator');
    Services := Locator.ConnectServer('', 'root\CIMV2');
    Processes := Services.ExecQuery('SELECT ProcessId, ExecutablePath FROM Win32_Process WHERE Name = ''SunEyeVision.exe''');
  except
    Log('Cannot query SunEyeVision processes: ' + GetExceptionMessage);
    Exit;
  end;
  try
    Total := Processes.Count;
  except
    Log('Cannot count SunEyeVision processes: ' + GetExceptionMessage);
    Exit;
  end;
  TargetPath := ExpandConstant('{app}\SunEyeVision.exe');
  for Index := 0 to Total - 1 do
  begin
    ExePath := '';
    try
      ExePath := Processes.Item(Index).ExecutablePath;
    except
      ExePath := '';
    end;
    if (ExePath <> '') and (CompareText(ExePath, TargetPath) = 0) then
    begin
      Result := 1;
      Exit;
    end;
  end;
end;

{ 【覆盖安装保护】安装/覆盖前检测程序是否仍在运行。运行中直接阻止，
  避免覆盖正在占用的 EXE/DLL 导致安装失败或新旧文件混杂。与卸载保护同一判据。
  放在 ApplicationRunningState 之后：Inno Pascal 不支持前向调用。 }
function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  State: Integer;
begin
  Result := '';
  State := ApplicationRunningState();
  if State = 1 then
  begin
    Result := '检测到 SunEyeVision 正在运行。请先退出程序（包括托盘进程）后重新运行本安装程序。';
  end
  else if State = 2 then
  begin
    // 无法确认时给出警告，但不阻断覆盖（与卸载端"无法验证"策略一致）。
    SuppressibleMsgBox('无法确认 SunEyeVision 是否已退出。若仍在运行，覆盖安装可能失败。' + #13#10 +
      '建议先手动退出程序再继续。', mbInformation, MB_OK, MB_OK);
  end;
end;

function RequireApplicationStopped: Boolean;
var
  State, Answer: Integer;
begin
  Result := False;
  State := ApplicationRunningState;
  while State <> 0 do
  begin
    if UninstallSilent then
    begin
      Log('Uninstall blocked: SunEyeVision is running or process state cannot be verified.');
      Exit;
    end;
    if State = 1 then
      Answer := SuppressibleMsgBox(
        'SunEyeVision 仍在运行。请先保存工作并退出所有 SunEyeVision 窗口，再点击“重试”。' + #13#10 +
        '如果取消软件的退出提示，程序仍在运行，不能卸载。点击“取消”退出卸载，不会删除程序文件。',
        mbInformation, MB_RETRYCANCEL, IDCANCEL)
    else
      Answer := SuppressibleMsgBox(
        '无法确认 SunEyeVision 是否已退出，已阻止卸载。请检查系统进程查询服务后重试，或取消卸载。',
        mbError, MB_RETRYCANCEL, IDCANCEL);
    if Answer <> IDRETRY then Exit;
    State := ApplicationRunningState;
  end;
  Result := True;
end;

function InitializeUninstall: Boolean;
var
  WaitResult: LongWord;
begin
  Result := False;
  MaintenanceHandle := CreateMaintenanceMutex(0, False, 'Global\SunEyeVision.Maintenance');
  if MaintenanceHandle <> 0 then
  begin
    WaitResult := WaitForMaintenanceMutex(MaintenanceHandle, 0);
    MaintenanceOwned := (WaitResult = 0) or (WaitResult = $80);
  end;
  if not MaintenanceOwned then
  begin
    SuppressibleMsgBox('无法取得卸载保护锁。请等待其他维护操作或程序启动完成后重试。',
      mbError, MB_OK, IDOK);
    ReleaseMaintenanceGate;
    Exit;
  end;
  Result := RequireApplicationStopped;
  if not Result then ReleaseMaintenanceGate;
end;

procedure DeinitializeUninstall;
begin
  ReleaseMaintenanceGate;
end;

function ShouldRegisterDefaultAssociation: Boolean;
var
  Existing: String;
begin
  if not RegQueryStringValue(HKCU, 'Software\Classes\.Sev', '', Existing) then
    RegQueryStringValue(HKCR, '.Sev', '', Existing);
  Result := (Existing = '') or (Pos('SunEyeVision.', Existing) = 1) or
    (Existing = 'Applications\SunEyeVision.exe');
end;

function GetPreviousShortcutName(Param: String): String;
begin
#if Channel == "local"
  Result := GetPreviousData('ShortcutName', 'SunEyeVision Local');
#else
  Result := GetPreviousData('ShortcutName', 'SunEyeVision');
#endif
  { Only allow a single SunEyeVision shortcut filename, never a directory/path. }
  if (Pos('SunEyeVision', Result) <> 1) or (Pos('\', Result) > 0) or
     (Pos('/', Result) > 0) or (Pos(':', Result) > 0) or
     (Pos('*', Result) > 0) or (Pos('?', Result) > 0) then
    Result := '{#AppDisplayName}';
end;

procedure RegisterPreviousData(PreviousDataKey: Integer);
begin
  SetPreviousData(PreviousDataKey, 'ShortcutName', '{#AppDisplayName}');
end;

{ 删除指定目录下 GlobalUserScript_*.dll 运行时脚本缓存 }
procedure FindAndDeleteScriptCache(AppDir: String);
var
  FindRec: TFindRec;
  Pattern: String;
begin
  Pattern := AddBackslash(AppDir) + 'GlobalUserScript_*.dll';
  if FindFirst(Pattern, FindRec) then
  begin
    try
      repeat
        DeleteFile(AddBackslash(AppDir) + FindRec.Name);
      until not FindNext(FindRec);
    finally
      FindClose(FindRec);
    end;
  end;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  CurrentProgId: String;
begin
  if CurUninstallStep = usAppMutexCheck then
    if not RequireApplicationStopped then
      RaiseException('SunEyeVision 未退出，卸载已取消。');
  if CurUninstallStep = usUninstall then
  begin
    if RegQueryStringValue(HKCU, 'Software\Classes\.Sev', '', CurrentProgId) then
      if CurrentProgId = '{#AssociationId}' then
        RegDeleteValue(HKCU, 'Software\Classes\.Sev', '');

    { 【卸载清理】删除程序运行时生成、安装清单不覆盖的数据，避免卸载残留。
      均为可再生的日志/临时文件/脚本缓存/本地配置，不含用户方案(.sev 用户方案存于别处)。 }
    DelTree(ExpandConstant('{app}\log'), True, True, True);
    DelTree(ExpandConstant('{app}\TempFiles'), True, True, True);
    DelTree(ExpandConstant('{app}\Temporary'), True, True, True);
    DelTree(ExpandConstant('{app}\GlobalUserScript'), True, True, True);
    DeleteFile(ExpandConstant('{app}\App.ini'));
    DeleteFile(ExpandConstant('{app}\AppData.dat'));
    DeleteFile(ExpandConstant('{app}\GlobalScript.temp'));
    DeleteFile(ExpandConstant('{app}\SunEyeVision_temp.cfg'));
    { 删除运行时在程序根生成的 GlobalUserScript_*.dll 脚本缓存（FindFirst 循环） }
    FindAndDeleteScriptCache(ExpandConstant('{app}'));
  end;
end;
