// rea decompile_all
// name: FUN_180028a50
// address: 0x180028a50
// body: available
// range: 0x180028a50-0x180028b34 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180028a50(undefined8 *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  undefined1 uVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined8 *puVar5;
  
  if (0xf < (ulonglong)param_1[3]) {
    if (0xf < (ulonglong)param_2[3]) {
      uVar3 = *param_1;
      *param_1 = *param_2;
      *param_2 = uVar3;
      return;
    }
    uVar3 = *param_1;
    if (param_2[2] + 1 != 0) {
      memcpy(param_1,param_2,param_2[2] + 1);
    }
    *param_2 = uVar3;
    return;
  }
  if ((ulonglong)param_2[3] < 0x10) {
    if (param_1 != param_2) {
      lVar4 = (longlong)(param_1 + 2) - (longlong)param_1;
      if (param_1 + 2 < param_1) {
        lVar4 = 0;
      }
      if (lVar4 != 0) {
        puVar5 = param_1;
        do {
          uVar2 = *(undefined1 *)puVar5;
          puVar1 = (undefined8 *)((longlong)puVar5 + 1);
          *(undefined1 *)puVar5 =
               *(undefined1 *)(((longlong)param_2 - (longlong)param_1) + (longlong)puVar5);
          *(undefined1 *)(((longlong)param_2 - (longlong)param_1) + -1 + (longlong)puVar1) = uVar2;
          puVar5 = puVar1;
        } while ((longlong)puVar1 - (longlong)param_1 != lVar4);
        return;
      }
    }
  }
  else {
    uVar3 = *param_2;
    if (param_1[2] + 1 != 0) {
      memcpy(param_2,param_1,param_1[2] + 1);
    }
    *param_1 = uVar3;
  }
  return;
}

