// rea decompile_all
// name: FUN_180032170
// address: 0x180032170
// body: available
// range: 0x180032170-0x180032d97 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 FUN_180032170(longlong param_1,int *param_2,longlong *param_3)

{
  byte bVar1;
  undefined1 auVar2 [16];
  bool bVar3;
  uint uVar4;
  longlong lVar5;
  undefined4 *puVar6;
  __uint64 _Var7;
  byte *pbVar8;
  shared_ptr<__ExceptionPtr> *this;
  basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *pbVar9;
  longlong *plVar10;
  undefined8 uVar11;
  longlong lVar12;
  undefined1 *puVar13;
  undefined1 auStack_258 [32];
  longlong local_238;
  shared_ptr<class___ExceptionPtr> local_228 [16];
  int local_218;
  ulonglong local_210;
  int local_208;
  longlong *local_200;
  undefined4 local_1f8;
  longlong *local_1f0;
  ulonglong local_1e8;
  longlong local_1e0;
  longlong local_1d8;
  undefined4 local_1d0;
  undefined4 local_1cc;
  undefined4 local_1c8;
  undefined4 *local_1c0;
  undefined4 local_1b8;
  undefined4 local_1b4;
  undefined4 local_1b0;
  undefined4 local_1ac;
  undefined4 *local_1a8;
  longlong local_1a0;
  undefined4 *local_198;
  shared_ptr<__ExceptionPtr> local_190 [16];
  longlong *local_180;
  __ExceptionPtr *local_178;
  longlong local_170;
  shared_ptr<__ExceptionPtr> *local_168;
  undefined8 *local_160;
  void *local_158;
  longlong local_150;
  longlong local_148;
  void *local_140;
  undefined8 local_138;
  longlong local_130;
  longlong local_128;
  longlong local_120;
  int *local_118;
  shared_ptr<__ExceptionPtr> *local_110;
  longlong local_108;
  undefined8 *local_100;
  longlong local_f8;
  void *local_f0;
  void *local_e8;
  longlong local_e0;
  longlong local_d8;
  void *local_d0;
  ulonglong local_c8;
  __ExceptionPtr *local_c0;
  int *local_b8;
  longlong local_b0;
  undefined8 local_a8;
  undefined8 local_a0;
  shared_ptr<__ExceptionPtr> local_98 [16];
  shared_ptr<__ExceptionPtr> local_88 [16];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_78 [32];
  _String_val<std::_Simple_types<char>_> local_58 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_38 [32];
  ulonglong local_18;
  
  local_a8 = 0xfffffffffffffffe;
  local_18 = DAT_180067000 ^ (ulonglong)auStack_258;
  local_1f8 = 0;
  if (param_2 == (int *)0x0) {
    local_1ac = 0xe0000001;
    FUN_180025c00(param_3);
  }
  else {
    for (local_210 = 0; local_210 < (ulonglong)(longlong)*param_2; local_210 = local_210 + 1) {
      local_1a8 = (undefined4 *)FUN_1800502e4(0x498);
      if (local_1a8 == (undefined4 *)0x0) {
        local_178 = (__ExceptionPtr *)0x0;
      }
      else {
        local_178 = (__ExceptionPtr *)FUN_18001bd00(local_1a8);
      }
      local_c0 = local_178;
      FUN_18003f910((undefined8 *)local_228,local_178);
      bVar3 = FUN_1800186e0((undefined8 *)local_228);
      if (bVar3) {
        local_1c8 = 0xe0000003;
        FUN_180016480((longlong)local_228);
        FUN_180025c00(param_3);
        return local_1c8;
      }
      local_b0 = local_210 * 0x14a0;
      lVar5 = FUN_180009510((undefined8 *)local_228);
      *(undefined1 *)(lVar5 + 0x28) = *(undefined1 *)((longlong)param_2 + local_b0 + 4);
      local_e8 = (void *)((longlong)param_2 + local_210 * 0x14a0 + 0x20d);
      lVar5 = FUN_180009510((undefined8 *)local_228);
      memcpy_s((void *)(lVar5 + 0x29),0x100,local_e8,0x100);
      local_d0 = (void *)((longlong)param_2 + local_210 * 0x14a0 + 0x30d);
      lVar5 = FUN_180009510((undefined8 *)local_228);
      memcpy_s((void *)(lVar5 + 0x239),0x100,local_d0,0x100);
      lVar5 = FUN_180009510((undefined8 *)local_228);
      puVar13 = (undefined1 *)(lVar5 + 0x129);
      for (lVar12 = 0x10; lVar12 != 0; lVar12 = lVar12 + -1) {
        *puVar13 = 0;
        puVar13 = puVar13 + 1;
      }
      local_158 = (void *)((longlong)param_2 + local_210 * 0x14a0 + 0x105);
      lVar5 = FUN_180009510((undefined8 *)local_228);
      memcpy_s((void *)(lVar5 + 0x129),0x10,local_158,8);
      lVar5 = FUN_180009510((undefined8 *)local_228);
      puVar13 = (undefined1 *)(lVar5 + 0x339);
      for (lVar12 = 0x100; lVar12 != 0; lVar12 = lVar12 + -1) {
        *puVar13 = 0;
        puVar13 = puVar13 + 1;
      }
      lVar5 = FUN_180009510((undefined8 *)local_228);
      *(undefined1 *)(lVar5 + 0x448) = 0;
      local_170 = local_210 + 1;
      puVar6 = (undefined4 *)FUN_180009510((undefined8 *)local_228);
      *puVar6 = (int)local_170;
      local_148 = local_210 * 0x14a0;
      lVar5 = FUN_180009510((undefined8 *)local_228);
      *(undefined4 *)(lVar5 + 0x43c) = *(undefined4 *)((longlong)param_2 + local_148 + 0x410);
      lVar5 = FUN_180009510((undefined8 *)local_228);
      if (0 < *(int *)(lVar5 + 0x43c)) {
        lVar5 = FUN_180009510((undefined8 *)local_228);
        local_c8 = (ulonglong)*(int *)(lVar5 + 0x43c);
        auVar2._8_8_ = 0;
        auVar2._0_8_ = local_c8;
        _Var7 = SUB168(ZEXT816(0x94) * auVar2,0);
        if (SUB168(ZEXT816(0x94) * auVar2,8) != 0) {
          _Var7 = 0xffffffffffffffff;
        }
        local_138 = thunk_FUN_1800502e4(_Var7);
        lVar5 = FUN_180009510((undefined8 *)local_228);
        *(undefined8 *)(lVar5 + 0x440) = local_138;
        lVar5 = FUN_180009510((undefined8 *)local_228);
        if (*(longlong *)(lVar5 + 0x440) == 0) {
          local_1f8 = 0xe0000002;
          local_1cc = 0xe0000002;
          FUN_180016480((longlong)local_228);
          FUN_180025c00(param_3);
          return local_1cc;
        }
        lVar5 = FUN_180009510((undefined8 *)local_228);
        local_d8 = (longlong)*(int *)(lVar5 + 0x43c) * 0x94;
        lVar12 = FUN_180009510((undefined8 *)local_228);
        puVar13 = *(undefined1 **)(lVar12 + 0x440);
        for (lVar5 = local_d8; lVar5 != 0; lVar5 = lVar5 + -1) {
          *puVar13 = 0;
          puVar13 = puVar13 + 1;
        }
        local_1e8 = 0;
        while (lVar5 = FUN_180009510((undefined8 *)local_228),
              local_1e8 < (ulonglong)(longlong)*(int *)(lVar5 + 0x43c)) {
          local_b8 = param_2 + local_210 * 0x528 + 1;
          local_128 = local_1e8 * 0x84;
          lVar5 = FUN_180009510((undefined8 *)local_228);
          *(undefined4 *)(*(longlong *)(lVar5 + 0x440) + local_1e8 * 0x94) =
               *(undefined4 *)((longlong)local_b8 + local_128 + 0x410);
          local_118 = param_2 + local_210 * 0x528 + local_1e8 * 0x21 + 0x106;
          lVar5 = FUN_180009510((undefined8 *)local_228);
          memcpy_s((void *)(*(longlong *)(lVar5 + 0x440) + 0x14 + local_1e8 * 0x94),0x80,local_118,
                   0x80);
          local_1e8 = local_1e8 + 1;
        }
      }
      lVar5 = FUN_180009510((undefined8 *)local_228);
      puVar13 = (undefined1 *)(lVar5 + 0x139);
      for (lVar12 = 0x100; lVar12 != 0; lVar12 = lVar12 + -1) {
        *puVar13 = 0;
        puVar13 = puVar13 + 1;
      }
      local_f0 = (void *)((longlong)param_2 + local_210 * 0x14a0 + 0x10d);
      lVar5 = FUN_180009510((undefined8 *)local_228);
      memcpy_s((void *)(lVar5 + 0x139),0x100,local_f0,0x100);
      lVar5 = FUN_180009510((undefined8 *)local_228);
      pbVar8 = (byte *)(lVar5 + 0x129);
      lVar5 = (longlong)"string" - (longlong)pbVar8;
      do {
        bVar1 = *pbVar8;
        if (bVar1 != pbVar8[lVar5]) {
          uVar4 = -(uint)(bVar1 < pbVar8[lVar5]) | 1;
          goto LAB_180032726;
        }
        pbVar8 = pbVar8 + 1;
      } while (bVar1 != 0);
      uVar4 = 0;
LAB_180032726:
      if (uVar4 == 0) {
        lVar5 = FUN_180009510((undefined8 *)local_228);
        *(undefined4 *)(lVar5 + 0x450) = 1;
        local_1c0 = (undefined4 *)thunk_FUN_1800502e4(0x68);
        if (local_1c0 == (undefined4 *)0x0) {
          local_198 = (undefined4 *)0x0;
        }
        else {
          *local_1c0 = 1;
          local_198 = local_1c0 + 2;
        }
        lVar5 = FUN_180009510((undefined8 *)local_228);
        *(undefined4 **)(lVar5 + 0x468) = local_198;
        lVar5 = FUN_180009510((undefined8 *)local_228);
        if (*(longlong *)(lVar5 + 0x468) == 0) {
          local_1b4 = 0xe0000002;
          FUN_180016480((longlong)local_228);
          FUN_180025c00(param_3);
          return local_1b4;
        }
        lVar5 = FUN_180009510((undefined8 *)local_228);
        puVar13 = *(undefined1 **)(lVar5 + 0x468);
        for (lVar12 = 0x60; lVar12 != 0; lVar12 = lVar12 + -1) {
          *puVar13 = 0;
          puVar13 = puVar13 + 1;
        }
        lVar5 = FUN_180009510((undefined8 *)local_228);
        local_1f0 = *(longlong **)(lVar5 + 0x468);
        local_108 = (longlong)param_2 + local_210 * 0x14a0 + 0x10d;
        local_1e0 = -1;
        do {
          local_1e0 = local_1e0 + 1;
        } while (*(char *)(local_108 + local_1e0) != '\0');
        local_218 = (int)local_1e0 + 1;
        if (0 < local_218) {
          local_e0 = thunk_FUN_1800502e4((longlong)local_218);
          *local_1f0 = local_e0;
          if (*local_1f0 == 0) {
            local_1b0 = 0xe0000002;
            FUN_180016480((longlong)local_228);
            FUN_180025c00(param_3);
            return local_1b0;
          }
          local_f8 = (longlong)local_218;
          puVar13 = (undefined1 *)*local_1f0;
          for (lVar5 = local_f8; lVar5 != 0; lVar5 = lVar5 + -1) {
            *puVar13 = 0;
            puVar13 = puVar13 + 1;
          }
          *(int *)((longlong)local_1f0 + 0xc) = local_218;
          *(undefined4 *)(local_1f0 + 10) = 1;
          local_238 = (longlong)param_2 + local_210 * 0x14a0 + 0x10d;
          _snprintf_s((char *)*local_1f0,(longlong)local_218,(longlong)(local_218 + -1),"%s");
          *(int *)(local_1f0 + 1) = local_218;
        }
      }
      local_168 = local_88;
      local_160 = (undefined8 *)
                  std::shared_ptr<__ExceptionPtr>::shared_ptr<__ExceptionPtr>(local_168,local_228);
      FUN_180027080(param_1,local_160);
      lVar5 = FUN_180009510((undefined8 *)local_228);
      basic_string<>(local_38,(char *)(lVar5 + 0x29));
      this = (shared_ptr<__ExceptionPtr> *)
             FUN_180035970((longlong *)(param_1 + 0xf8),
                           (_String_val<std::_Simple_types<char>_> *)local_38);
      std::shared_ptr<__ExceptionPtr>::operator=(this,local_228);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_38);
      FUN_180016480((longlong)local_228);
    }
    local_180 = param_3;
    FUN_180016770(param_3,&local_150);
    FUN_180037ee0(local_180,&local_1d8);
    while (bVar3 = FUN_180016070(&local_1d8,&local_150), bVar3) {
      pbVar9 = (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)
               FUN_180016710(&local_1d8);
      FUN_180032da0(local_78,pbVar9);
      FUN_180035ce0((longlong *)(param_1 + 0xf8),&local_1a0,
                    (_String_val<std::_Simple_types<char>_> *)local_78);
      plVar10 = FUN_180006d70((undefined8 *)(param_1 + 0xf8),&local_a0);
      bVar3 = FUN_180007050(&local_1a0,plVar10);
      if (bVar3) {
        FUN_180032df0((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_78);
      }
      else {
        lVar5 = FUN_1800166f0(&local_1a0);
        std::shared_ptr<__ExceptionPtr>::shared_ptr<__ExceptionPtr>
                  (local_190,(shared_ptr<class___ExceptionPtr> *)(lVar5 + 0x20));
        lVar5 = FUN_180009510((undefined8 *)local_190);
        local_200 = *(longlong **)(lVar5 + 0x468);
        if ((local_200 != (longlong *)0x0) &&
           (lVar5 = FUN_180009510((undefined8 *)local_190), *(int *)(lVar5 + 0x450) != 0)) {
          if (*local_200 != 0) {
            local_140 = (void *)*local_200;
            operator_delete__(local_140);
            *local_200 = 0;
          }
          uVar11 = FUN_180003ee0((longlong)local_58);
          local_208 = (int)uVar11 + 1;
          local_130 = thunk_FUN_1800502e4((longlong)local_208);
          *local_200 = local_130;
          if (*local_200 == 0) {
            local_1b8 = 0xe0000002;
            FUN_180016480((longlong)local_190);
            FUN_180032df0((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_78);
            FUN_180025c00(param_3);
            return local_1b8;
          }
          local_120 = (longlong)local_208;
          puVar13 = (undefined1 *)*local_200;
          for (lVar5 = local_120; lVar5 != 0; lVar5 = lVar5 + -1) {
            *puVar13 = 0;
            puVar13 = puVar13 + 1;
          }
          local_238 = FUN_180003ec0(local_58);
          _snprintf_s((char *)*local_200,(longlong)local_208,(longlong)(local_208 + -1),"%s");
          *(int *)(local_200 + 1) = local_208;
          *(int *)((longlong)local_200 + 0xc) = local_208;
          local_110 = local_98;
          local_100 = (undefined8 *)
                      std::shared_ptr<__ExceptionPtr>::shared_ptr<__ExceptionPtr>
                                (local_110,(shared_ptr<class___ExceptionPtr> *)local_190);
          FUN_180027080(param_1,local_100);
        }
        FUN_180016480((longlong)local_190);
        FUN_180032df0((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_78);
      }
      FUN_18000b860(&local_1d8);
    }
    local_1d0 = local_1f8;
    FUN_180025c00(param_3);
    local_1ac = local_1d0;
  }
  return local_1ac;
}

