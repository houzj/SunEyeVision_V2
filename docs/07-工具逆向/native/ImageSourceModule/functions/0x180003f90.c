// rea decompile_all
// name: FUN_180003f90
// address: 0x180003f90
// body: available
// range: 0x180003f90-0x180004059 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180003f90(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  longlong *plVar2;
  int iVar3;
  longlong lVar4;
  
  lVar1 = *(longlong *)(param_2 + 0x10);
  if (lVar1 != 0) {
    if (param_2 == *(longlong *)(lVar1 + 0x38)) {
      *(undefined8 *)(lVar1 + 0x38) = *(undefined8 *)(*(longlong *)(lVar1 + 0x38) + 0x50);
    }
    if (param_2 == *(longlong *)(lVar1 + 0x40)) {
      *(undefined8 *)(lVar1 + 0x40) = *(undefined8 *)(*(longlong *)(lVar1 + 0x40) + 0x48);
    }
    if (*(longlong *)(param_2 + 0x48) != 0) {
      *(undefined8 *)(*(longlong *)(param_2 + 0x48) + 0x50) = *(undefined8 *)(param_2 + 0x50);
    }
    if (*(longlong *)(param_2 + 0x50) != 0) {
      *(undefined8 *)(*(longlong *)(param_2 + 0x50) + 0x48) = *(undefined8 *)(param_2 + 0x48);
    }
    *(undefined8 *)(param_2 + 0x50) = 0;
    *(undefined8 *)(param_2 + 0x48) = 0;
    *(undefined8 *)(param_2 + 0x10) = 0;
    return;
  }
  lVar1 = *(longlong *)(param_2 + 8);
  iVar3 = 0;
  if (0 < *(int *)(lVar1 + 0x104)) {
    plVar2 = *(longlong **)(lVar1 + 0xa8);
    lVar4 = 0;
    while (param_2 != *plVar2) {
      lVar4 = lVar4 + 1;
      iVar3 = iVar3 + 1;
      plVar2 = plVar2 + 1;
      if (*(int *)(lVar1 + 0x104) <= lVar4) {
                    /* WARNING: Could not recover jumptable at 0x00018000402a. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        (**(code **)(**(longlong **)(param_2 + 0x60) + 0x20))();
        return;
      }
    }
    *(undefined8 *)(*(longlong *)(lVar1 + 0xa8) + (longlong)iVar3 * 8) =
         *(undefined8 *)(*(longlong *)(lVar1 + 0xa8) + -8 + (longlong)*(int *)(lVar1 + 0x104) * 8);
    *(int *)(lVar1 + 0x104) = *(int *)(lVar1 + 0x104) + -1;
  }
                    /* WARNING: Could not recover jumptable at 0x000180004056. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(**(longlong **)(param_2 + 0x60) + 0x20))();
  return;
}

