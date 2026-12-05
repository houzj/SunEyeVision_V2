// rea decompile_all
// name: FUN_18002a170
// address: 0x18002a170
// body: available
// range: 0x18002a170-0x18002a357 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18002a170(longlong param_1)

{
  LPCRITICAL_SECTION lpCriticalSection;
  char cVar1;
  int iVar2;
  HANDLE pvVar3;
  void *_Dst;
  uintptr_t uVar4;
  undefined8 uVar5;
  
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x40);
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  if (*(char *)(param_1 + 0x68) == '\0') {
    pvVar3 = CreateSemaphoreA((LPSECURITY_ATTRIBUTES)0x0,0,0xffff,(LPCSTR)0x0);
    if (pvVar3 != (HANDLE)0x0) {
      *(HANDLE *)(param_1 + 0x80) = pvVar3;
    }
    pvVar3 = CreateSemaphoreA((LPSECURITY_ATTRIBUTES)0x0,0,0xffff,(LPCSTR)0x0);
    if (pvVar3 != (HANDLE)0x0) {
      *(HANDLE *)(param_1 + 0x88) = pvVar3;
    }
    LOCK();
    *(undefined4 *)(param_1 + 0x78) = 0;
    UNLOCK();
  }
  *(undefined1 *)(param_1 + 0x68) = 1;
  if (*(longlong *)(param_1 + 0x70) == 0) {
    _Dst = operator_new(0xe0);
    if (_Dst == (void *)0x0) {
      _Dst = (void *)0x0;
    }
    else {
      memset(_Dst,0,0xe0);
    }
    *(code **)((longlong)_Dst + 200) = FUN_180029c00;
    *(longlong *)((longlong)_Dst + 0xd0) = param_1;
    *(undefined1 *)((longlong)_Dst + 0xd8) = 0;
    if (DAT_18005f490 != 0) {
      iVar2 = FUN_18003dfb0();
      if (iVar2 == 0) {
        *(undefined1 *)((longlong)_Dst + 0xd8) = 1;
      }
    }
    uVar4 = _beginthreadex((void *)0x0,0x40000,FUN_180039170,_Dst,0x10000,(uint *)0x0);
    *(uintptr_t *)(param_1 + 0x70) = uVar4;
    if (uVar4 == 0) {
      cVar1 = FUN_180002bf0(4);
      if (cVar1 != '\0') {
        GetLastError();
        uVar5 = FUN_180002910();
        FUN_180002af0(uVar5,4,"[%s@%d] create thread for heart beat failed,error[%d]",
                      "CTimerProxy::StartRun");
      }
    }
  }
  if ((undefined8 *)(param_1 + 0x88) != (undefined8 *)0x0) {
    WaitForSingleObject(*(HANDLE *)(param_1 + 0x88),30000);
  }
  cVar1 = FUN_180002bf0(2);
  if (cVar1 != '\0') {
    uVar5 = FUN_180002910();
    FUN_180002af0(uVar5,2,"[%s@%d] create timer worker thread finish","CTimerProxy::StartRun");
  }
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  return;
}

