// rea decompile_all
// name: FUN_180033020
// address: 0x180033020
// body: available
// range: 0x180033020-0x1800338c6 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180033020(longlong param_1,int param_2)

{
  byte bVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  bool bVar4;
  uint uVar5;
  __uint64 _Var6;
  undefined4 *puVar7;
  longlong *plVar8;
  int *piVar9;
  byte *pbVar10;
  longlong lVar11;
  longlong lVar12;
  undefined1 *puVar13;
  undefined1 auStack_1c8 [32];
  char local_1a8;
  int local_1a4;
  int local_1a0 [2];
  undefined1 *local_198;
  shared_ptr<__ExceptionPtr> local_190 [16];
  ulonglong local_180;
  int local_178;
  int local_174;
  int local_170;
  int local_16c;
  ulonglong local_168;
  ulonglong local_160;
  longlong local_158;
  longlong local_150;
  _Container_base0 local_148 [24];
  basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *local_130;
  undefined8 *local_128;
  longlong local_120 [2];
  longlong local_110;
  longlong local_108;
  ulonglong local_100;
  rsize_t local_f8;
  longlong local_f0;
  void *local_e8;
  longlong local_e0;
  rsize_t local_d8;
  longlong local_d0;
  longlong local_c8;
  longlong local_c0;
  undefined1 *local_b8;
  void *local_b0;
  longlong local_a8;
  undefined4 *local_a0;
  undefined1 *local_98;
  ulonglong local_90;
  longlong local_88;
  undefined8 local_80;
  undefined8 local_78;
  undefined1 *local_70;
  undefined1 *local_68;
  longlong local_60;
  undefined8 local_58;
  undefined8 local_50;
  undefined8 local_48;
  undefined8 local_40;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_38 [32];
  ulonglong local_18;
  
  local_58 = 0xfffffffffffffffe;
  local_18 = DAT_180067000 ^ (ulonglong)auStack_1c8;
  local_1a4 = 0;
  if (param_2 < 1) {
    return 0;
  }
  local_178 = 1;
  local_78 = 1;
  _Var6 = SUB168(ZEXT816(0x88) * ZEXT816(1),0);
  if (SUB168(ZEXT816(0x88) * ZEXT816(1),8) != 0) {
    _Var6 = 0xffffffffffffffff;
  }
  local_198 = (undefined1 *)thunk_FUN_1800502e4(_Var6);
  if (local_198 == (undefined1 *)0x0) {
    return -0x1ffffffe;
  }
  local_60 = (longlong)local_178 * 0x88;
  puVar13 = local_198;
  for (lVar12 = local_60; lVar12 != 0; lVar12 = lVar12 + -1) {
    *puVar13 = 0;
    puVar13 = puVar13 + 1;
  }
  local_170 = local_178;
  local_1a0[0] = -1;
  local_70 = local_198;
  local_1a4 = VM_M_GetModuleMapping(*(undefined8 *)(param_1 + 8),local_198,local_178,local_1a0);
  if (local_1a4 == -0x1fffffee) {
    if (local_198 != (undefined1 *)0x0) {
      local_68 = local_198;
      operator_delete__(local_198);
      local_198 = (undefined1 *)0x0;
    }
    local_170 = local_1a0[0];
    local_100 = (ulonglong)local_1a0[0];
    auVar2._8_8_ = 0;
    auVar2._0_8_ = local_100;
    _Var6 = SUB168(ZEXT816(0x88) * auVar2,0);
    if (SUB168(ZEXT816(0x88) * auVar2,8) != 0) {
      _Var6 = 0xffffffffffffffff;
    }
    local_198 = (undefined1 *)thunk_FUN_1800502e4(_Var6);
    local_98 = local_198;
    if (local_198 == (undefined1 *)0x0) {
      local_1a4 = -0x1ffffffe;
      goto LAB_18003387e;
    }
    local_f0 = (longlong)local_1a0[0] * 0x88;
    puVar13 = local_198;
    for (lVar12 = local_f0; lVar12 != 0; lVar12 = lVar12 + -1) {
      *puVar13 = 0;
      puVar13 = puVar13 + 1;
    }
    local_1a4 = VM_M_GetModuleMapping(*(undefined8 *)(param_1 + 8),local_198,local_170,local_1a0);
    if (local_1a4 != 0) goto LAB_18003387e;
  }
  if ((local_1a4 == 0) && (0 < local_1a0[0])) {
    FUN_180015d60(local_120);
    for (local_160 = 0; local_160 < (ulonglong)(longlong)local_1a0[0]; local_160 = local_160 + 1) {
      local_110 = local_160 * 0x88;
      puVar7 = (undefined4 *)FUN_180004810(local_120,(int *)(local_198 + local_160 * 0x88 + 4));
      *puVar7 = *(undefined4 *)(local_198 + local_110);
    }
    local_128 = (undefined8 *)(param_1 + 0xf8);
    plVar8 = FUN_180006d70(local_128,&local_40);
    local_e0 = *plVar8;
    plVar8 = FUN_18000b560(local_128,&local_50);
    local_158 = *plVar8;
    while (bVar4 = FUN_180016070(&local_158,&local_e0), bVar4) {
      local_130 = (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)
                  FUN_180016710(&local_158);
      std::shared_ptr<__ExceptionPtr>::shared_ptr<__ExceptionPtr>
                (local_190,(shared_ptr<class___ExceptionPtr> *)(local_130 + 0x20));
      lVar12 = FUN_180009510((undefined8 *)local_190);
      if (*(int *)(lVar12 + 0x43c) < 1) {
        FUN_180016480((longlong)local_190);
      }
      else {
        basic_string<>(local_38,local_130);
        local_1a8 = '\0';
        vector<>((undefined8 *)local_148);
        FUN_180035ce0((longlong *)(param_1 + 0x10620),&local_150,
                      (_String_val<std::_Simple_types<char>_> *)local_38);
        plVar8 = FUN_180006d70((undefined8 *)(param_1 + 0x10620),&local_48);
        bVar4 = FUN_180016070(&local_150,plVar8);
        if (bVar4) {
          lVar12 = FUN_1800166f0(&local_150);
          FUN_1800362d0(local_148,(_Container_base0 *)(lVar12 + 0x20));
          lVar12 = FUN_1800166f0(&local_150);
          local_88 = FUN_180036650((longlong *)(lVar12 + 0x20));
          lVar12 = FUN_180009510((undefined8 *)local_190);
          if (local_88 == *(int *)(lVar12 + 0x43c)) {
            local_180 = 0;
            while (lVar12 = FUN_180009510((undefined8 *)local_190),
                  local_180 < (ulonglong)(longlong)*(int *)(lVar12 + 0x43c)) {
              lVar12 = FUN_180009510((undefined8 *)local_190);
              local_a8 = local_180 * 0x94;
              local_d0 = *(longlong *)(lVar12 + 0x440);
              piVar9 = (int *)FUN_180036680((longlong *)local_148,local_180);
              if (*(int *)(local_d0 + local_a8) != *piVar9) break;
              local_c0 = FUN_180036680((longlong *)local_148,local_180);
              local_c0 = local_c0 + 0x14;
              lVar12 = FUN_180009510((undefined8 *)local_190);
              pbVar10 = (byte *)(*(longlong *)(lVar12 + 0x440) + 0x14 + local_180 * 0x94);
              lVar12 = local_c0 - (longlong)pbVar10;
              do {
                bVar1 = *pbVar10;
                if (bVar1 != pbVar10[lVar12]) {
                  uVar5 = -(uint)(bVar1 < pbVar10[lVar12]) | 1;
                  goto LAB_180033540;
                }
                pbVar10 = pbVar10 + 1;
              } while (bVar1 != 0);
              uVar5 = 0;
LAB_180033540:
              if (uVar5 != 0) break;
              local_180 = local_180 + 1;
            }
            local_1a8 = '\x01';
          }
        }
        local_168 = 0;
        while (lVar12 = FUN_180009510((undefined8 *)local_190),
              local_168 < (ulonglong)(longlong)*(int *)(lVar12 + 0x43c)) {
          lVar12 = FUN_180009510((undefined8 *)local_190);
          local_174 = *(int *)(*(longlong *)(lVar12 + 0x440) + local_168 * 0x94);
          if ((-1 < local_174) && (lVar12 = FUN_180035160(local_120,&local_174), lVar12 == 1)) {
            local_a0 = (undefined4 *)FUN_180004810(local_120,&local_174);
            lVar12 = FUN_180009510((undefined8 *)local_190);
            *(undefined4 *)(*(longlong *)(lVar12 + 0x440) + local_168 * 0x94) = *local_a0;
            if (local_1a8 != '\0') {
              lVar12 = FUN_180009510((undefined8 *)local_190);
              FUN_1800366a0(local_148,local_168 * 0x94 + *(longlong *)(lVar12 + 0x440));
            }
          }
          local_168 = local_168 + 1;
        }
        if (local_1a8 != '\0') {
          lVar12 = FUN_180009510((undefined8 *)local_190);
          if (*(longlong *)(lVar12 + 0x440) != 0) {
            lVar12 = FUN_180009510((undefined8 *)local_190);
            local_b0 = *(void **)(lVar12 + 0x440);
            operator_delete__(local_b0);
            lVar12 = FUN_180009510((undefined8 *)local_190);
            *(undefined8 *)(lVar12 + 0x440) = 0;
            lVar12 = FUN_180009510((undefined8 *)local_190);
            *(undefined4 *)(lVar12 + 0x43c) = 0;
          }
          local_90 = FUN_180036650((longlong *)local_148);
          auVar3._8_8_ = 0;
          auVar3._0_8_ = local_90;
          _Var6 = SUB168(ZEXT816(0x94) * auVar3,0);
          if (SUB168(ZEXT816(0x94) * auVar3,8) != 0) {
            _Var6 = 0xffffffffffffffff;
          }
          local_80 = thunk_FUN_1800502e4(_Var6);
          lVar12 = FUN_180009510((undefined8 *)local_190);
          *(undefined8 *)(lVar12 + 0x440) = local_80;
          lVar12 = FUN_180009510((undefined8 *)local_190);
          if (*(longlong *)(lVar12 + 0x440) == 0) {
            local_1a4 = -0x1ffffffe;
            FUN_1800362b0(local_148);
            ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                            local_38);
            FUN_180016480((longlong)local_190);
            break;
          }
          lVar12 = FUN_180036650((longlong *)local_148);
          local_16c = (int)lVar12 * 0x94;
          local_108 = (longlong)local_16c;
          lVar11 = FUN_180009510((undefined8 *)local_190);
          puVar13 = *(undefined1 **)(lVar11 + 0x440);
          for (lVar12 = local_108; lVar12 != 0; lVar12 = lVar12 + -1) {
            *puVar13 = 0;
            puVar13 = puVar13 + 1;
          }
          local_f8 = (rsize_t)local_16c;
          local_e8 = (void *)FUN_180007090((undefined8 *)local_148);
          local_d8 = (rsize_t)local_16c;
          lVar12 = FUN_180009510((undefined8 *)local_190);
          memcpy_s(*(void **)(lVar12 + 0x440),local_d8,local_e8,local_f8);
          local_c8 = FUN_180036650((longlong *)local_148);
          lVar12 = FUN_180009510((undefined8 *)local_190);
          *(int *)(lVar12 + 0x43c) = (int)local_c8;
        }
        FUN_1800362b0(local_148);
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_38)
        ;
        FUN_180016480((longlong)local_190);
      }
      FUN_18000b860(&local_158);
    }
    FUN_180014430(local_120);
  }
LAB_18003387e:
  if (local_198 != (undefined1 *)0x0) {
    local_b8 = local_198;
    operator_delete__(local_198);
  }
  return local_1a4;
}

