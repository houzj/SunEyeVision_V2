// rea decompile_all
// name: FUN_180049880
// address: 0x180049880
// body: available
// range: 0x180049880-0x180049cad inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 *
FUN_180049880(longlong *param_1,undefined8 *param_2,char param_3,longlong param_4,undefined8 param_5
             ,void *param_6)

{
  longlong lVar1;
  longlong lVar2;
  longlong *plVar3;
  char *pcVar4;
  longlong *plVar5;
  undefined8 *puVar6;
  undefined1 *puVar7;
  longlong local_28;
  
  lVar2 = FUN_18004baf0(param_1);
  if (lVar2 - 1U <= (ulonglong)param_1[1]) {
    FUN_180047e10(param_1,param_6);
    std::_Xlength_error("map/set<T> too long");
  }
  FUN_180002550(param_5);
  lVar2 = FUN_18000cb30(param_1,param_6);
  param_1[1] = param_1[1] + 1;
  *(longlong *)(lVar2 + 8) = param_4;
  local_28 = lVar2;
  if (param_4 == *param_1) {
    plVar3 = (longlong *)FUN_180008180(param_1);
    *plVar3 = lVar2;
    plVar3 = (longlong *)FUN_18000b8a0(param_1);
    *plVar3 = lVar2;
    plVar3 = (longlong *)FUN_18000b610(param_1);
    *plVar3 = lVar2;
  }
  else if (param_3 == '\0') {
    plVar3 = (longlong *)FUN_1800081b0(param_4);
    *plVar3 = lVar2;
    plVar3 = (longlong *)FUN_18000b610(param_1);
    if (param_4 == *plVar3) {
      plVar3 = (longlong *)FUN_18000b610(param_1);
      *plVar3 = lVar2;
    }
  }
  else {
    plVar3 = (longlong *)FUN_180002550(param_4);
    *plVar3 = lVar2;
    plVar3 = (longlong *)FUN_18000b8a0(param_1);
    if (param_4 == *plVar3) {
      plVar3 = (longlong *)FUN_18000b8a0(param_1);
      *plVar3 = lVar2;
    }
  }
  while( true ) {
    plVar3 = (longlong *)FUN_1800082d0(local_28);
    pcVar4 = (char *)FUN_18000b830(*plVar3);
    if (*pcVar4 != '\0') break;
    plVar3 = (longlong *)FUN_1800082d0(local_28);
    plVar5 = (longlong *)FUN_1800082d0(local_28);
    puVar6 = (undefined8 *)FUN_1800082d0(*plVar5);
    plVar5 = (longlong *)FUN_180002550(*puVar6);
    if (*plVar3 == *plVar5) {
      plVar3 = (longlong *)FUN_1800082d0(local_28);
      plVar3 = (longlong *)FUN_1800082d0(*plVar3);
      plVar3 = (longlong *)FUN_1800081b0(*plVar3);
      lVar1 = *plVar3;
      pcVar4 = (char *)FUN_18000b830(lVar1);
      if (*pcVar4 == '\0') {
        plVar3 = (longlong *)FUN_1800082d0(local_28);
        puVar7 = (undefined1 *)FUN_18000b830(*plVar3);
        *puVar7 = 1;
        puVar7 = (undefined1 *)FUN_18000b830(lVar1);
        *puVar7 = 1;
        plVar3 = (longlong *)FUN_1800082d0(local_28);
        plVar3 = (longlong *)FUN_1800082d0(*plVar3);
        puVar7 = (undefined1 *)FUN_18000b830(*plVar3);
        *puVar7 = 0;
        plVar3 = (longlong *)FUN_1800082d0(local_28);
        plVar3 = (longlong *)FUN_1800082d0(*plVar3);
        local_28 = *plVar3;
      }
      else {
        plVar3 = (longlong *)FUN_1800082d0(local_28);
        plVar3 = (longlong *)FUN_1800081b0(*plVar3);
        if (local_28 == *plVar3) {
          plVar3 = (longlong *)FUN_1800082d0(local_28);
          local_28 = *plVar3;
          FUN_18000c760(param_1,local_28);
        }
        plVar3 = (longlong *)FUN_1800082d0(local_28);
        puVar7 = (undefined1 *)FUN_18000b830(*plVar3);
        *puVar7 = 1;
        plVar3 = (longlong *)FUN_1800082d0(local_28);
        plVar3 = (longlong *)FUN_1800082d0(*plVar3);
        puVar7 = (undefined1 *)FUN_18000b830(*plVar3);
        *puVar7 = 0;
        plVar3 = (longlong *)FUN_1800082d0(local_28);
        plVar3 = (longlong *)FUN_1800082d0(*plVar3);
        FUN_18000c8a0(param_1,*plVar3);
      }
    }
    else {
      plVar3 = (longlong *)FUN_1800082d0(local_28);
      puVar6 = (undefined8 *)FUN_1800082d0(*plVar3);
      plVar3 = (longlong *)FUN_180002550(*puVar6);
      lVar1 = *plVar3;
      pcVar4 = (char *)FUN_18000b830(lVar1);
      if (*pcVar4 == '\0') {
        plVar3 = (longlong *)FUN_1800082d0(local_28);
        puVar7 = (undefined1 *)FUN_18000b830(*plVar3);
        *puVar7 = 1;
        puVar7 = (undefined1 *)FUN_18000b830(lVar1);
        *puVar7 = 1;
        plVar3 = (longlong *)FUN_1800082d0(local_28);
        plVar3 = (longlong *)FUN_1800082d0(*plVar3);
        puVar7 = (undefined1 *)FUN_18000b830(*plVar3);
        *puVar7 = 0;
        plVar3 = (longlong *)FUN_1800082d0(local_28);
        plVar3 = (longlong *)FUN_1800082d0(*plVar3);
        local_28 = *plVar3;
      }
      else {
        puVar6 = (undefined8 *)FUN_1800082d0(local_28);
        plVar3 = (longlong *)FUN_180002550(*puVar6);
        if (local_28 == *plVar3) {
          plVar3 = (longlong *)FUN_1800082d0(local_28);
          local_28 = *plVar3;
          FUN_18000c8a0(param_1,local_28);
        }
        plVar3 = (longlong *)FUN_1800082d0(local_28);
        puVar7 = (undefined1 *)FUN_18000b830(*plVar3);
        *puVar7 = 1;
        plVar3 = (longlong *)FUN_1800082d0(local_28);
        plVar3 = (longlong *)FUN_1800082d0(*plVar3);
        puVar7 = (undefined1 *)FUN_18000b830(*plVar3);
        *puVar7 = 0;
        plVar3 = (longlong *)FUN_1800082d0(local_28);
        plVar3 = (longlong *)FUN_1800082d0(*plVar3);
        FUN_18000c760(param_1,*plVar3);
      }
    }
  }
  plVar3 = (longlong *)FUN_180008180(param_1);
  puVar7 = (undefined1 *)FUN_18000b830(*plVar3);
  *puVar7 = 1;
  FUN_180007c10(param_2,lVar2);
  return param_2;
}

