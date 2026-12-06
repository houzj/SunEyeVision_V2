// rea decompile_all
// name: FUN_18002c070
// address: 0x18002c070
// body: available
// range: 0x18002c070-0x18002c72c inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18002c070(longlong param_1,undefined8 *param_2,
                 basic_string<char,std::char_traits<char>,std::allocator<char>_> *param_3,
                 undefined4 param_4,char param_5)

{
  byte bVar1;
  uint uVar2;
  longlong lVar3;
  byte *pbVar4;
  float *pfVar5;
  basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *pbVar6;
  undefined1 *puVar7;
  char *pcVar8;
  undefined1 auStackY_628 [32];
  int local_5d8;
  undefined4 local_5d4;
  undefined4 local_5d0;
  undefined4 local_5cc;
  undefined4 local_5c8;
  undefined4 local_5c4;
  __uint64 local_5c0;
  int local_5b8;
  int local_5b4;
  int local_5b0;
  int local_5ac;
  int local_5a8;
  int local_5a4;
  int local_5a0;
  char *local_598;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_590;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_588;
  _Container_base0 local_580 [24];
  _Container_base0 local_568 [24];
  _Container_base0 local_550 [24];
  undefined8 local_538;
  longlong local_528;
  undefined1 local_520 [200];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_458 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_438 [32];
  char local_418 [1024];
  ulonglong local_18;
  
  local_538 = 0xfffffffffffffffe;
  local_18 = DAT_180067000 ^ (ulonglong)auStackY_628;
  local_5d8 = -0x1fffff01;
  lVar3 = FUN_180009510(param_2);
  pbVar4 = (byte *)(lVar3 + 0x129);
  lVar3 = (longlong)&DAT_180057b44 - (longlong)pbVar4;
  do {
    bVar1 = *pbVar4;
    if (bVar1 != pbVar4[lVar3]) {
      uVar2 = -(uint)(bVar1 < pbVar4[lVar3]) | 1;
      goto LAB_18002c0e7;
    }
    pbVar4 = pbVar4 + 1;
  } while (bVar1 != 0);
  uVar2 = 0;
LAB_18002c0e7:
  if (uVar2 == 0) {
    vector<>((undefined8 *)local_568);
    lVar3 = FUN_180009510(param_2);
    local_5d8 = FUN_18002eb10(param_1,lVar3 + 0x29,local_568);
    if ((local_5d8 == 0) && (lVar3 = FUN_180035220((longlong *)local_568), lVar3 != 0)) {
      FUN_180035240((longlong *)local_568,0);
      local_588 = FUN_18001b450(local_458);
      FUN_180003b30(param_3,(basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                            local_588);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_458);
    }
    FUN_1800351b0(local_568);
  }
  else {
    lVar3 = FUN_180009510(param_2);
    pbVar4 = (byte *)(lVar3 + 0x129);
    lVar3 = (longlong)"float" - (longlong)pbVar4;
    do {
      bVar1 = *pbVar4;
      if (bVar1 != pbVar4[lVar3]) {
        uVar2 = -(uint)(bVar1 < pbVar4[lVar3]) | 1;
        goto LAB_18002c1d3;
      }
      pbVar4 = pbVar4 + 1;
    } while (bVar1 != 0);
    uVar2 = 0;
LAB_18002c1d3:
    if (uVar2 == 0) {
      vector<>((undefined8 *)local_580);
      lVar3 = FUN_180009510(param_2);
      local_5d8 = FUN_18002ec20(param_1,lVar3 + 0x29,local_580);
      if ((local_5d8 == 0) && (lVar3 = FUN_180035220((longlong *)local_580), lVar3 != 0)) {
        pfVar5 = (float *)FUN_180035240((longlong *)local_580,0);
        local_590 = FUN_18001b650(local_438,*pfVar5);
        FUN_180003b30(param_3,(basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                              local_590);
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_438
                       );
      }
      FUN_1800351b0(local_580);
    }
    else {
      lVar3 = FUN_180009510(param_2);
      pbVar4 = (byte *)(lVar3 + 0x129);
      lVar3 = (longlong)"string" - (longlong)pbVar4;
      do {
        bVar1 = *pbVar4;
        if (bVar1 != pbVar4[lVar3]) {
          uVar2 = -(uint)(bVar1 < pbVar4[lVar3]) | 1;
          goto LAB_18002c2c1;
        }
        pbVar4 = pbVar4 + 1;
      } while (bVar1 != 0);
      uVar2 = 0;
LAB_18002c2c1:
      if (uVar2 == 0) {
        vector<>((undefined8 *)local_550);
        lVar3 = FUN_180009510(param_2);
        local_5d8 = FUN_18002ed30(param_1,lVar3 + 0x29,local_550);
        if ((local_5d8 == 0) && (lVar3 = FUN_1800047a0((longlong *)local_550), lVar3 != 0)) {
          pbVar6 = (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)
                   FUN_180035730((longlong *)local_550,0);
          FID_conflict_operator_(param_3,pbVar6);
        }
        FUN_180004780(local_550);
      }
    }
  }
  if (param_5 == '\0') {
    local_5a8 = local_5d8;
    FUN_180016480((longlong)param_2);
    return local_5a8;
  }
  lVar3 = FUN_180009510(param_2);
  pbVar4 = (byte *)(lVar3 + 0x129);
  lVar3 = (longlong)"IMAGE" - (longlong)pbVar4;
  do {
    bVar1 = *pbVar4;
    if (bVar1 != pbVar4[lVar3]) {
      uVar2 = -(uint)(bVar1 < pbVar4[lVar3]) | 1;
      goto LAB_18002c3af;
    }
    pbVar4 = pbVar4 + 1;
  } while (bVar1 != 0);
  uVar2 = 0;
LAB_18002c3af:
  if (uVar2 == 0) {
    lVar3 = FUN_180009510(param_2);
    if ((*(longlong *)(lVar3 + 0x470) == 0) ||
       (lVar3 = FUN_180009510(param_2), *(uint *)(lVar3 + 0x450) < 4)) {
      local_5a0 = -0x1fffffff;
      FUN_180016480((longlong)param_2);
      return local_5a0;
    }
    local_5c8 = 0;
    local_5d4 = 0;
    local_5d0 = 0;
    lVar3 = FUN_180009510(param_2);
    local_5a4 = VM_M_GetGlobalVarInt
                          (*(undefined8 *)(param_1 + 8),*(longlong *)(lVar3 + 0x470) + 0x130,
                           local_5d0,&local_5c8);
    if (local_5a4 != 0) {
      FUN_180016480((longlong)param_2);
      return local_5a4;
    }
    local_5c4 = 0;
    lVar3 = FUN_180009510(param_2);
    local_5ac = VM_M_GetGlobalVarInt
                          (*(undefined8 *)(param_1 + 8),*(longlong *)(lVar3 + 0x470) + 0x260,
                           local_5d0,&local_5c4);
    if (local_5ac != 0) {
      FUN_180016480((longlong)param_2);
      return local_5ac;
    }
    local_5cc = 0;
    lVar3 = FUN_180009510(param_2);
    local_5b4 = VM_M_GetGlobalVarInt
                          (*(undefined8 *)(param_1 + 8),*(longlong *)(lVar3 + 0x470) + 0x390,
                           local_5d0,&local_5cc);
    if (local_5b4 != 0) {
      FUN_180016480((longlong)param_2);
      return local_5b4;
    }
    local_528 = 0;
    puVar7 = local_520;
    for (lVar3 = 200; lVar3 != 0; lVar3 = lVar3 + -1) {
      *puVar7 = 0;
      puVar7 = puVar7 + 1;
    }
    lVar3 = FUN_180009510(param_2);
    local_5b0 = FUN_18002f4b0(param_1,*(longlong *)(lVar3 + 0x470),&local_528,&local_5d4,param_4);
    if (local_5b0 != 0) {
      FUN_180016480((longlong)param_2);
      return local_5b0;
    }
    local_5d8 = 0;
    if (local_528 != 0) {
      local_418[0] = '\0';
      pcVar8 = local_418;
      for (lVar3 = 0x3ff; pcVar8 = pcVar8 + 1, lVar3 != 0; lVar3 = lVar3 + -1) {
        *pcVar8 = '\0';
      }
      _snprintf_s(local_418,0x400,0x3ff,
                  "ImageWidth:%d*ImageHeight:%d*ImagePixelformat:%d*ImageData:%p*ShareName:%s*ImageDataLen:%d"
                 );
      local_598 = local_418;
      local_5c0 = 0xffffffffffffffff;
      do {
        local_5c0 = local_5c0 + 1;
      } while (local_598[local_5c0] != '\0');
      std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::assign
                (param_3,local_418,local_5c0);
    }
  }
  local_5b8 = local_5d8;
  FUN_180016480((longlong)param_2);
  return local_5b8;
}

