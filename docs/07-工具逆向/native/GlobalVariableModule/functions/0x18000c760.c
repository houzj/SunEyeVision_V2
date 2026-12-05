// rea decompile_all
// name: FUN_18000c760
// address: 0x18000c760
// body: available
// range: 0x18000c760-0x18000c89d inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18000c760(longlong *param_1,longlong param_2)

{
  longlong lVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  char *pcVar5;
  
  plVar2 = (longlong *)FUN_1800081b0(param_2);
  lVar1 = *plVar2;
  puVar3 = (undefined8 *)FUN_180002550(lVar1);
  puVar4 = (undefined8 *)FUN_1800081b0(param_2);
  *puVar4 = *puVar3;
  plVar2 = (longlong *)FUN_180002550(lVar1);
  pcVar5 = (char *)FUN_1800081a0(*plVar2);
  if (*pcVar5 == '\0') {
    plVar2 = (longlong *)FUN_180002550(lVar1);
    plVar2 = (longlong *)FUN_1800082d0(*plVar2);
    *plVar2 = param_2;
  }
  puVar3 = (undefined8 *)FUN_1800082d0(param_2);
  puVar4 = (undefined8 *)FUN_1800082d0(lVar1);
  *puVar4 = *puVar3;
  plVar2 = (longlong *)FUN_180008180(param_1);
  if (param_2 == *plVar2) {
    plVar2 = (longlong *)FUN_180008180(param_1);
    *plVar2 = lVar1;
  }
  else {
    puVar3 = (undefined8 *)FUN_1800082d0(param_2);
    plVar2 = (longlong *)FUN_180002550(*puVar3);
    if (param_2 == *plVar2) {
      puVar3 = (undefined8 *)FUN_1800082d0(param_2);
      plVar2 = (longlong *)FUN_180002550(*puVar3);
      *plVar2 = lVar1;
    }
    else {
      plVar2 = (longlong *)FUN_1800082d0(param_2);
      plVar2 = (longlong *)FUN_1800081b0(*plVar2);
      *plVar2 = lVar1;
    }
  }
  plVar2 = (longlong *)FUN_180002550(lVar1);
  *plVar2 = param_2;
  plVar2 = (longlong *)FUN_1800082d0(param_2);
  *plVar2 = lVar1;
  return;
}

