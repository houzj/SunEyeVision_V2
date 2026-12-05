// rea decompile_all
// name: FUN_18002a360
// address: 0x18002a360
// body: available
// range: 0x18002a360-0x18002a468 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18002a360(longlong param_1)

{
  LPCRITICAL_SECTION lpCriticalSection;
  HANDLE hHandle;
  undefined8 uVar1;
  char cVar2;
  DWORD DVar3;
  longlong *plVar4;
  
  cVar2 = FUN_180002bf0(2);
  if (cVar2 != '\0') {
    uVar1 = FUN_180002910();
    FUN_180002af0(uVar1,2,"[%s@%d] call  timerproxy  StopRun","CTimerProxy::StopRun",0x6a);
  }
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x40);
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  plVar4 = (longlong *)(param_1 + 0x80);
  *(undefined1 *)(param_1 + 0x68) = 0;
  if (plVar4 != (longlong *)0x0) {
    ReleaseSemaphore((HANDLE)*plVar4,1,(LPLONG)0x0);
  }
  hHandle = *(HANDLE *)(param_1 + 0x70);
  if (hHandle != (HANDLE)0x0) {
    DVar3 = WaitForSingleObject(hHandle,0xffffffff);
    if (DVar3 == 0) {
      CloseHandle(hHandle);
    }
    *(undefined8 *)(param_1 + 0x70) = 0;
  }
  if (*plVar4 != 0) {
    if (plVar4 != (longlong *)0x0) {
      CloseHandle((HANDLE)*plVar4);
    }
    *plVar4 = 0;
  }
  plVar4 = (longlong *)(param_1 + 0x88);
  if (*plVar4 != 0) {
    if (plVar4 != (longlong *)0x0) {
      CloseHandle((HANDLE)*plVar4);
    }
    *plVar4 = 0;
  }
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  return;
}

