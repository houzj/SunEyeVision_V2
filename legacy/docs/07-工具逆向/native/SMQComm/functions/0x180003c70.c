// rea decompile_all
// name: FUN_180003c70
// address: 0x180003c70
// body: available
// range: 0x180003c70-0x180003ecd inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180003c70(longlong param_1)

{
  int *piVar1;
  LPCRITICAL_SECTION lpCriticalSection;
  int iVar2;
  HANDLE hHandle;
  char cVar3;
  DWORD DVar4;
  undefined8 uVar5;
  char *pcVar6;
  undefined1 auStack_68 [32];
  undefined4 local_48;
  longlong local_40;
  undefined8 local_38;
  undefined8 local_28;
  LPCRITICAL_SECTION local_20;
  ulonglong local_18;
  
  local_28 = 0xfffffffffffffffe;
  local_18 = DAT_18005c000 ^ (ulonglong)auStack_68;
  if (*(char *)(param_1 + 0x108) == '\0') {
    return 0;
  }
  cVar3 = FUN_180002bf0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_180002910();
    local_38 = *(undefined8 *)(param_1 + 0x10);
    local_48 = 0x147;
    local_40 = param_1;
    FUN_180002af0(uVar5,2,"[%s@%d] inter BaseClient Disconnect ,this[%p], socket[%d]",
                  "CMQCommBaseClient::Disconnect");
  }
  *(undefined1 *)(param_1 + 0x108) = 0;
  FUN_1800047c0(param_1);
  FUN_180004940(param_1);
  LOCK();
  piVar1 = (int *)(param_1 + 0x1b0);
  iVar2 = *piVar1;
  *piVar1 = *piVar1;
  UNLOCK();
  if (iVar2 == 0) {
    cVar3 = FUN_180002bf0(2);
    if (cVar3 == '\0') goto LAB_180003db8;
    uVar5 = FUN_180002910();
    local_48 = 0x158;
    pcVar6 = "[%s@%d] inter Disconnect HPR_AtomicAdd is 0,this[%p]";
  }
  else {
    cVar3 = FUN_180002bf0(2);
    if (cVar3 != '\0') {
      uVar5 = FUN_180002910();
      local_48 = 0x151;
      local_40 = param_1;
      FUN_180002af0(uVar5,2,"[%s@%d] inter Disconnect HPR_WaitForSingleObject ----before this[%p]",
                    "CMQCommBaseClient::Disconnect");
    }
    WaitForSingleObject(*(HANDLE *)(param_1 + 0x1c0),0x5dc);
    cVar3 = FUN_180002bf0(2);
    if (cVar3 == '\0') goto LAB_180003db8;
    uVar5 = FUN_180002910();
    local_48 = 0x154;
    pcVar6 = "[%s@%d] inter Disconnect HPR_WaitForSingleObject ----end this[%p]";
  }
  local_40 = param_1;
  FUN_180002af0(uVar5,2,pcVar6,"CMQCommBaseClient::Disconnect");
LAB_180003db8:
  if (*(longlong *)(param_1 + 0x180) != 0) {
    cVar3 = FUN_180002bf0(2);
    if (cVar3 != '\0') {
      uVar5 = FUN_180002910();
      local_48 = 0x15d;
      FUN_180002af0(uVar5,2,"[%s@%d] -----HPR_Thread_Wait before----",
                    "CMQCommBaseClient::Disconnect");
    }
    hHandle = *(HANDLE *)(param_1 + 0x180);
    if ((hHandle != (HANDLE)0x0) && (DVar4 = WaitForSingleObject(hHandle,0xffffffff), DVar4 == 0)) {
      CloseHandle(hHandle);
    }
    cVar3 = FUN_180002bf0(2);
    if (cVar3 != '\0') {
      uVar5 = FUN_180002910();
      local_48 = 0x15f;
      FUN_180002af0(uVar5,2,"[%s@%d] -----HPR_Thread_Wait after----","CMQCommBaseClient::Disconnect"
                   );
    }
    *(undefined8 *)(param_1 + 0x180) = 0;
  }
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x188);
  local_20 = lpCriticalSection;
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  if (*(longlong *)(param_1 + 0xe0) != 0) {
    FUN_18002ba70();
  }
  if (*(SOCKET *)(param_1 + 0x10) != 0xffffffffffffffff) {
    closesocket(*(SOCKET *)(param_1 + 0x10));
    *(undefined8 *)(param_1 + 0x10) = 0xffffffffffffffff;
  }
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  return 0;
}

