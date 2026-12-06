// rea decompile_all
// name: FUN_180028870
// address: 0x180028870
// body: available
// range: 0x180028870-0x18002897d inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x1800288ec with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180028870(longlong param_1,undefined4 param_2)

{
  LPCRITICAL_SECTION lpCriticalSection;
  longlong lVar1;
  code *pcVar2;
  char cVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  undefined4 local_18;
  ulonglong local_10;
  
  local_10 = DAT_18005c000 ^ (ulonglong)auStack_48;
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x88);
  local_18 = param_2;
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  lVar1 = *(longlong *)(param_1 + 0xb0);
  lVar4 = FUN_1800298d0();
  if (*(longlong *)(param_1 + 0xb8) == 0xaaaaaaaaaaaaaa9) {
    std::_Xlength_error("list<T> too long");
    pcVar2 = (code *)swi(3);
    uVar5 = (*pcVar2)();
    return uVar5;
  }
  *(longlong *)(param_1 + 0xb8) = *(longlong *)(param_1 + 0xb8) + 1;
  *(longlong *)(lVar1 + 8) = lVar4;
  **(longlong **)(lVar4 + 8) = lVar4;
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  cVar3 = FUN_180002bf0(1);
  if (cVar3 != '\0') {
    uVar5 = FUN_180002910();
    local_28 = 0x3d;
    FUN_180002af0(uVar5,1,"[%s@%d] post one event signal","CEventProxy::PostEvent");
  }
  if ((undefined8 *)(param_1 + 8) != (undefined8 *)0x0) {
    ReleaseSemaphore(*(HANDLE *)(param_1 + 8),1,(LPLONG)0x0);
  }
  return 0;
}

