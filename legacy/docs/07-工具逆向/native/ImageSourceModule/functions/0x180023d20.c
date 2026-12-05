// rea decompile_all
// name: FUN_180023d20
// address: 0x180023d20
// body: available
// range: 0x180023d20-0x180023d5e inclusive
// range: 0x180023d60-0x180023db3 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180023d5a to 0x18000c580 FUN_18000c580 (external=false, thunk=false, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


longlong * FUN_180023d20(longlong *param_1,LPCSTR param_2)

{
  longlong *plVar1;
  longlong lVar2;
  HMODULE pHVar3;
  uint uVar4;
  
  plVar1 = (longlong *)FUN_180002ae0();
  if (plVar1 == (longlong *)0x0) {
                    /* WARNING: Subroutine does not return */
    FUN_18000c580(0x80004005);
  }
  lVar2 = (**(code **)(*plVar1 + 0x18))(plVar1);
  *param_1 = lVar2 + 0x18;
  if ((param_2 == (LPCSTR)0x0) || (((ulonglong)param_2 & 0xffffffffffff0000) != 0)) {
    FUN_1800258a0(param_1,param_2);
  }
  else {
    uVar4 = (uint)param_2 & 0xffff;
    pHVar3 = FUN_18000c640(uVar4);
    if (pHVar3 != (HMODULE)0x0) {
      FUN_180026550(param_1,pHVar3,uVar4);
    }
  }
  return param_1;
}

