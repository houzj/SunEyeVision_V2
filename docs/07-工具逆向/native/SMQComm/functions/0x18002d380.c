// rea decompile_all
// name: FUN_18002d380
// address: 0x18002d380
// body: available
// range: 0x18002d380-0x18002d452 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


longlong FUN_18002d380(longlong param_1,int param_2,undefined4 *param_3)

{
  LPCRITICAL_SECTION lpCriticalSection;
  longlong *plVar1;
  undefined8 uVar2;
  char cVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  longlong lVar6;
  
  lVar6 = 0;
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x10);
  *param_3 = 0;
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  puVar5 = (undefined8 *)((longlong)param_2 * 0x10 + *(longlong *)(param_1 + 0x38));
  if (puVar5[1] != 0) {
    plVar1 = *(longlong **)*puVar5;
    lVar6 = plVar1[2];
    *(longlong *)plVar1[1] = *plVar1;
    *(longlong *)(*plVar1 + 8) = plVar1[1];
    puVar5[1] = puVar5[1] + -1;
    operator_delete(plVar1);
    *param_3 = *(undefined4 *)(*(longlong *)(param_1 + 0x50) + (longlong)param_2 * 4);
  }
  cVar3 = FUN_180002bf0(0);
  if (cVar3 != '\0') {
    uVar2 = puVar5[1];
    uVar4 = FUN_180002910();
    FUN_180002af0(uVar4,0,"[%s@%d] pop from mem index[%d],left mem num[%d]",
                  "CMemPool::GetCanUsedBufByIndex",0x109,param_2,uVar2);
  }
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  return lVar6;
}

