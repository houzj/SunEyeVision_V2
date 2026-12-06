// rea decompile_all
// name: FUN_180028080
// address: 0x180028080
// body: available
// range: 0x180028080-0x1800281d5 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 *
FUN_180028080(longlong *param_1,undefined8 *param_2,undefined8 param_3,ushort *param_4,
             undefined8 param_5)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  bool bVar6;
  undefined1 local_28 [8];
  undefined8 local_20;
  undefined8 local_18;
  
  local_18 = 0xfffffffffffffffe;
  local_20 = param_5;
  puVar3 = (undefined8 *)*param_1;
  bVar6 = true;
  plVar4 = param_1;
  puVar5 = puVar3;
  if (*(char *)((longlong)puVar3[1] + 0x19) == '\0') {
    plVar4 = (longlong *)(ulonglong)*param_4;
    puVar2 = (undefined8 *)puVar3[1];
    do {
      puVar5 = puVar2;
      bVar6 = *param_4 < *(ushort *)(puVar5 + 4);
      if (bVar6) {
        puVar2 = (undefined8 *)*puVar5;
      }
      else {
        puVar2 = (undefined8 *)puVar5[2];
      }
    } while (*(char *)((longlong)puVar2 + 0x19) == '\0');
  }
  if (bVar6) {
    if (puVar5 == (undefined8 *)*puVar3) {
      puVar3 = (undefined8 *)FUN_180027da0(param_1,local_28,1);
      *param_2 = *puVar3;
      *(undefined1 *)(param_2 + 1) = 1;
      return param_2;
    }
    if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
      puVar3 = (undefined8 *)*puVar5;
      if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)puVar3[2] + 0x19);
        puVar2 = (undefined8 *)puVar3[2];
        while (puVar5 = puVar3, cVar1 == '\0') {
          cVar1 = *(char *)((longlong)puVar2[2] + 0x19);
          puVar3 = puVar2;
          puVar2 = (undefined8 *)puVar2[2];
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar5[1] + 0x19);
        puVar3 = (undefined8 *)puVar5[1];
        while ((puVar2 = puVar3, cVar1 == '\0' && (puVar5 == (undefined8 *)*puVar2))) {
          cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
          puVar3 = (undefined8 *)puVar2[1];
          puVar5 = puVar2;
        }
        if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
          puVar5 = puVar2;
        }
      }
    }
    else {
      puVar5 = (undefined8 *)puVar5[2];
    }
  }
  if (*(ushort *)(puVar5 + 4) < *param_4) {
    puVar3 = (undefined8 *)FUN_180027da0(param_1,local_28);
    *param_2 = *puVar3;
    *(undefined1 *)(param_2 + 1) = 1;
  }
  else {
    FUN_180027ce0(plVar4,param_5);
    *param_2 = puVar5;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  return param_2;
}

