// rea decompile_all
// name: FUN_180033b50
// address: 0x180033b50
// body: available
// range: 0x180033b50-0x180033c48 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180033bf7 with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180033b50(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4,
                  undefined8 param_5)

{
  LPCRITICAL_SECTION lpCriticalSection;
  longlong lVar1;
  code *pcVar2;
  longlong lVar3;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar4;
  undefined8 local_48;
  undefined8 uStack_40;
  undefined8 local_38;
  undefined8 local_30;
  undefined4 local_28;
  undefined8 local_20;
  undefined4 local_18;
  
  uVar4 = *(undefined4 *)param_2;
  local_48 = *param_2;
  uStack_40 = param_2[1];
  local_38 = param_2[2];
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x1a8);
  local_30 = 0;
  local_28 = 0;
  local_20 = param_5;
  local_18 = 500;
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
    uVar4 = extraout_XMM0_Da;
  }
  lVar1 = *(longlong *)(param_1 + 0x198);
  lVar3 = FUN_1800343b0(uVar4,lVar1,*(undefined8 *)(lVar1 + 8),&local_48);
  if (*(longlong *)(param_1 + 0x1a0) == 0x38e38e38e38e38d) {
    std::_Xlength_error("list<T> too long");
    pcVar2 = (code *)swi(3);
    (*pcVar2)();
    return;
  }
  *(longlong *)(param_1 + 0x1a0) = *(longlong *)(param_1 + 0x1a0) + 1;
  *(longlong *)(lVar1 + 8) = lVar3;
  **(longlong **)(lVar3 + 8) = lVar3;
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  if ((undefined8 *)(param_1 + 0x1d0) != (undefined8 *)0x0) {
    ReleaseSemaphore(*(HANDLE *)(param_1 + 0x1d0),1,(LPLONG)0x0);
  }
  return;
}

