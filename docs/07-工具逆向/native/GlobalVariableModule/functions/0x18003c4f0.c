// rea decompile_all
// name: FUN_18003c4f0
// address: 0x18003c4f0
// body: available
// range: 0x18003c4f0-0x18003cd23 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 * FUN_18003c4f0(longlong *param_1,undefined8 *param_2,longlong param_3)

{
  void *pvVar1;
  longlong *plVar2;
  char *pcVar3;
  undefined8 *puVar4;
  undefined1 *puVar5;
  longlong lVar6;
  undefined8 uVar7;
  longlong local_res18 [2];
  void *local_78;
  void *local_70;
  void *local_68;
  undefined1 local_58;
  undefined1 local_57 [7];
  void *local_50;
  void *local_48;
  undefined8 *local_40;
  char *local_38;
  undefined1 *local_30;
  undefined8 *local_28;
  undefined1 *local_20;
  undefined8 *local_18;
  basic_string<char,std::char_traits<char>,std::allocator<char>_> *local_10;
  
  local_res18[0] = param_3;
  pvVar1 = (void *)FUN_180007090(local_res18);
  FUN_18000b860(local_res18);
  plVar2 = (longlong *)FUN_180002550(pvVar1);
  pcVar3 = (char *)FUN_1800081a0(*plVar2);
  local_78 = pvVar1;
  if (*pcVar3 == '\0') {
    plVar2 = (longlong *)FUN_1800081b0((longlong)pvVar1);
    pcVar3 = (char *)FUN_1800081a0(*plVar2);
    if (*pcVar3 == '\0') {
      local_78 = (void *)FUN_180007090(local_res18);
      puVar4 = (undefined8 *)FUN_1800081b0((longlong)local_78);
      local_68 = (void *)*puVar4;
    }
    else {
      puVar4 = (undefined8 *)FUN_180002550(pvVar1);
      local_68 = (void *)*puVar4;
    }
  }
  else {
    puVar4 = (undefined8 *)FUN_1800081b0((longlong)pvVar1);
    local_68 = (void *)*puVar4;
  }
  if (local_78 == pvVar1) {
    plVar2 = (longlong *)FUN_1800082d0((longlong)pvVar1);
    local_70 = (void *)*plVar2;
    pcVar3 = (char *)FUN_1800081a0((longlong)local_68);
    if (*pcVar3 == '\0') {
      plVar2 = (longlong *)FUN_1800082d0((longlong)local_68);
      *plVar2 = (longlong)local_70;
    }
    plVar2 = (longlong *)FUN_180008180(param_1);
    if ((void *)*plVar2 == pvVar1) {
      puVar4 = (undefined8 *)FUN_180008180(param_1);
      *puVar4 = local_68;
    }
    else {
      plVar2 = (longlong *)FUN_180002550(local_70);
      if ((void *)*plVar2 == pvVar1) {
        puVar4 = (undefined8 *)FUN_180002550(local_70);
        *puVar4 = local_68;
      }
      else {
        puVar4 = (undefined8 *)FUN_1800081b0((longlong)local_70);
        *puVar4 = local_68;
      }
    }
    plVar2 = (longlong *)FUN_18000b8a0(param_1);
    if ((void *)*plVar2 == pvVar1) {
      pcVar3 = (char *)FUN_1800081a0((longlong)local_68);
      local_48 = local_70;
      if (*pcVar3 == '\0') {
        local_48 = (void *)FUN_18000bb20(local_68);
      }
      plVar2 = (longlong *)FUN_18000b8a0(param_1);
      *plVar2 = (longlong)local_48;
    }
    plVar2 = (longlong *)FUN_18000b610(param_1);
    if ((void *)*plVar2 == pvVar1) {
      pcVar3 = (char *)FUN_1800081a0((longlong)local_68);
      local_50 = local_70;
      if (*pcVar3 == '\0') {
        local_50 = (void *)FUN_18000bae0((longlong)local_68);
      }
      plVar2 = (longlong *)FUN_18000b610(param_1);
      *plVar2 = (longlong)local_50;
    }
  }
  else {
    plVar2 = (longlong *)FUN_180002550(pvVar1);
    puVar4 = (undefined8 *)FUN_1800082d0(*plVar2);
    *puVar4 = local_78;
    local_28 = (undefined8 *)FUN_180002550(pvVar1);
    puVar4 = (undefined8 *)FUN_180002550(local_78);
    *puVar4 = *local_28;
    plVar2 = (longlong *)FUN_1800081b0((longlong)pvVar1);
    if (local_78 == (void *)*plVar2) {
      local_70 = local_78;
    }
    else {
      plVar2 = (longlong *)FUN_1800082d0((longlong)local_78);
      local_70 = (void *)*plVar2;
      pcVar3 = (char *)FUN_1800081a0((longlong)local_68);
      if (*pcVar3 == '\0') {
        plVar2 = (longlong *)FUN_1800082d0((longlong)local_68);
        *plVar2 = (longlong)local_70;
      }
      puVar4 = (undefined8 *)FUN_180002550(local_70);
      *puVar4 = local_68;
      local_18 = (undefined8 *)FUN_1800081b0((longlong)pvVar1);
      puVar4 = (undefined8 *)FUN_1800081b0((longlong)local_78);
      *puVar4 = *local_18;
      plVar2 = (longlong *)FUN_1800081b0((longlong)pvVar1);
      puVar4 = (undefined8 *)FUN_1800082d0(*plVar2);
      *puVar4 = local_78;
    }
    plVar2 = (longlong *)FUN_180008180(param_1);
    if ((void *)*plVar2 == pvVar1) {
      puVar4 = (undefined8 *)FUN_180008180(param_1);
      *puVar4 = local_78;
    }
    else {
      puVar4 = (undefined8 *)FUN_1800082d0((longlong)pvVar1);
      plVar2 = (longlong *)FUN_180002550(*puVar4);
      if ((void *)*plVar2 == pvVar1) {
        puVar4 = (undefined8 *)FUN_1800082d0((longlong)pvVar1);
        puVar4 = (undefined8 *)FUN_180002550(*puVar4);
        *puVar4 = local_78;
      }
      else {
        plVar2 = (longlong *)FUN_1800082d0((longlong)pvVar1);
        puVar4 = (undefined8 *)FUN_1800081b0(*plVar2);
        *puVar4 = local_78;
      }
    }
    local_40 = (undefined8 *)FUN_1800082d0((longlong)pvVar1);
    puVar4 = (undefined8 *)FUN_1800082d0((longlong)local_78);
    *puVar4 = *local_40;
    local_38 = (char *)FUN_18000b830((longlong)pvVar1);
    pcVar3 = (char *)FUN_18000b830((longlong)local_78);
    std::swap<char,void>(pcVar3,local_38);
  }
  pcVar3 = (char *)FUN_18000b830((longlong)pvVar1);
  if (*pcVar3 != '\x01') {
LAB_18003cc69:
    lVar6 = FUN_180016de0((longlong)pvVar1);
    local_10 = (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
               FUN_180002550(lVar6);
    uVar7 = Getal(param_1,local_57);
    FUN_180040830(uVar7,local_10);
    uVar7 = Getal(param_1,&local_58);
    deallocate(uVar7,pvVar1);
    if (param_1[1] != 0) {
      param_1[1] = param_1[1] + -1;
    }
    FUN_180007c10(param_2,local_res18[0]);
    return param_2;
  }
LAB_18003c8f2:
  plVar2 = (longlong *)FUN_180008180(param_1);
  if ((local_68 == (void *)*plVar2) ||
     (pcVar3 = (char *)FUN_18000b830((longlong)local_68), *pcVar3 != '\x01')) goto LAB_18003cc5c;
  plVar2 = (longlong *)FUN_180002550(local_70);
  if (local_68 == (void *)*plVar2) {
    plVar2 = (longlong *)FUN_1800081b0((longlong)local_70);
    local_78 = (void *)*plVar2;
    pcVar3 = (char *)FUN_18000b830((longlong)local_78);
    if (*pcVar3 == '\0') {
      puVar5 = (undefined1 *)FUN_18000b830((longlong)local_78);
      *puVar5 = 1;
      puVar5 = (undefined1 *)FUN_18000b830((longlong)local_70);
      *puVar5 = 0;
      FUN_18000c760(param_1,(longlong)local_70);
      plVar2 = (longlong *)FUN_1800081b0((longlong)local_70);
      local_78 = (void *)*plVar2;
    }
    pcVar3 = (char *)FUN_1800081a0((longlong)local_78);
    if (*pcVar3 == '\0') {
      plVar2 = (longlong *)FUN_180002550(local_78);
      pcVar3 = (char *)FUN_18000b830(*plVar2);
      if (*pcVar3 == '\x01') {
        plVar2 = (longlong *)FUN_1800081b0((longlong)local_78);
        pcVar3 = (char *)FUN_18000b830(*plVar2);
        if (*pcVar3 == '\x01') {
          puVar5 = (undefined1 *)FUN_18000b830((longlong)local_78);
          *puVar5 = 0;
          goto LAB_18003c8e0;
        }
      }
      plVar2 = (longlong *)FUN_1800081b0((longlong)local_78);
      pcVar3 = (char *)FUN_18000b830(*plVar2);
      if (*pcVar3 == '\x01') {
        plVar2 = (longlong *)FUN_180002550(local_78);
        puVar5 = (undefined1 *)FUN_18000b830(*plVar2);
        *puVar5 = 1;
        puVar5 = (undefined1 *)FUN_18000b830((longlong)local_78);
        *puVar5 = 0;
        FUN_18000c8a0(param_1,(longlong)local_78);
        plVar2 = (longlong *)FUN_1800081b0((longlong)local_70);
        local_78 = (void *)*plVar2;
      }
      local_30 = (undefined1 *)FUN_18000b830((longlong)local_70);
      puVar5 = (undefined1 *)FUN_18000b830((longlong)local_78);
      *puVar5 = *local_30;
      puVar5 = (undefined1 *)FUN_18000b830((longlong)local_70);
      *puVar5 = 1;
      plVar2 = (longlong *)FUN_1800081b0((longlong)local_78);
      puVar5 = (undefined1 *)FUN_18000b830(*plVar2);
      *puVar5 = 1;
      FUN_18000c760(param_1,(longlong)local_70);
LAB_18003cc5c:
      puVar5 = (undefined1 *)FUN_18000b830((longlong)local_68);
      *puVar5 = 1;
      goto LAB_18003cc69;
    }
  }
  else {
    plVar2 = (longlong *)FUN_180002550(local_70);
    local_78 = (void *)*plVar2;
    pcVar3 = (char *)FUN_18000b830((longlong)local_78);
    if (*pcVar3 == '\0') {
      puVar5 = (undefined1 *)FUN_18000b830((longlong)local_78);
      *puVar5 = 1;
      puVar5 = (undefined1 *)FUN_18000b830((longlong)local_70);
      *puVar5 = 0;
      FUN_18000c8a0(param_1,(longlong)local_70);
      plVar2 = (longlong *)FUN_180002550(local_70);
      local_78 = (void *)*plVar2;
    }
    pcVar3 = (char *)FUN_1800081a0((longlong)local_78);
    if (*pcVar3 == '\0') {
      plVar2 = (longlong *)FUN_1800081b0((longlong)local_78);
      pcVar3 = (char *)FUN_18000b830(*plVar2);
      if (*pcVar3 == '\x01') {
        plVar2 = (longlong *)FUN_180002550(local_78);
        pcVar3 = (char *)FUN_18000b830(*plVar2);
        if (*pcVar3 == '\x01') {
          puVar5 = (undefined1 *)FUN_18000b830((longlong)local_78);
          *puVar5 = 0;
          goto LAB_18003c8e0;
        }
      }
      plVar2 = (longlong *)FUN_180002550(local_78);
      pcVar3 = (char *)FUN_18000b830(*plVar2);
      if (*pcVar3 == '\x01') {
        plVar2 = (longlong *)FUN_1800081b0((longlong)local_78);
        puVar5 = (undefined1 *)FUN_18000b830(*plVar2);
        *puVar5 = 1;
        puVar5 = (undefined1 *)FUN_18000b830((longlong)local_78);
        *puVar5 = 0;
        FUN_18000c760(param_1,(longlong)local_78);
        plVar2 = (longlong *)FUN_180002550(local_70);
        local_78 = (void *)*plVar2;
      }
      local_20 = (undefined1 *)FUN_18000b830((longlong)local_70);
      puVar5 = (undefined1 *)FUN_18000b830((longlong)local_78);
      *puVar5 = *local_20;
      puVar5 = (undefined1 *)FUN_18000b830((longlong)local_70);
      *puVar5 = 1;
      plVar2 = (longlong *)FUN_180002550(local_78);
      puVar5 = (undefined1 *)FUN_18000b830(*plVar2);
      *puVar5 = 1;
      FUN_18000c8a0(param_1,(longlong)local_70);
      goto LAB_18003cc5c;
    }
  }
LAB_18003c8e0:
  local_68 = local_70;
  puVar4 = (undefined8 *)FUN_1800082d0((longlong)local_70);
  local_70 = (void *)*puVar4;
  goto LAB_18003c8f2;
}

