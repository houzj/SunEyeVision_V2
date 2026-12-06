// rea decompile_all
// name: FUN_18002a2a0
// address: 0x18002a2a0
// body: available
// range: 0x18002a2a0-0x18002a7a7 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18002a2a0(longlong param_1,char *param_2,longlong *param_3,undefined1 param_4,char param_5)

{
  undefined1 auVar1 [16];
  char cVar2;
  longlong lVar3;
  __uint64 _Var4;
  ulonglong uVar5;
  undefined4 *puVar6;
  shared_ptr<class___ExceptionPtr> *psVar7;
  _String_val<std::_Simple_types<char>_> *p_Var8;
  undefined8 uVar9;
  float *pfVar10;
  undefined1 auStack_148 [32];
  char *local_128;
  undefined4 local_120;
  char *local_118;
  undefined4 local_110;
  longlong local_108;
  int local_f8;
  ulonglong local_f0;
  int local_e8;
  void *local_e0;
  ulonglong local_d8;
  longlong local_d0;
  shared_ptr<__ExceptionPtr> local_c8 [16];
  int local_b8;
  int local_b4;
  void *local_b0;
  longlong local_a8;
  longlong local_a0;
  longlong local_98;
  longlong local_90;
  undefined8 local_88;
  ulonglong local_80;
  longlong local_78;
  void *local_70;
  ulonglong local_68;
  undefined8 local_60;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_58 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_38 [32];
  ulonglong local_18;
  
  local_60 = 0xfffffffffffffffe;
  local_18 = DAT_180067000 ^ (ulonglong)auStack_148;
  lVar3 = FUN_180035220(param_3);
  if ((lVar3 == 0) || (param_2 == (char *)0x0)) {
    local_f8 = -0x1fffffff;
  }
  else {
    local_f8 = 0;
    lVar3 = FUN_180035220(param_3);
    local_e8 = (int)lVar3;
    local_68 = (ulonglong)local_e8;
    auVar1._8_8_ = 0;
    auVar1._0_8_ = local_68;
    _Var4 = SUB168(ZEXT816(4) * auVar1,0);
    if (SUB168(ZEXT816(4) * auVar1,8) != 0) {
      _Var4 = 0xffffffffffffffff;
    }
    local_e0 = (void *)thunk_FUN_1800502e4(_Var4);
    if (local_e0 == (void *)0x0) {
      local_f8 = -0x1ffffffe;
    }
    else {
      local_d8 = 0;
      local_70 = local_e0;
      while (uVar5 = FUN_180035220(param_3), local_d8 < uVar5) {
        puVar6 = (undefined4 *)FUN_180035240(param_3,local_d8);
        *(undefined4 *)((longlong)local_e0 + local_d8 * 4) = *puVar6;
        local_d8 = local_d8 + 1;
      }
      local_128 = (char *)CONCAT71(local_128._1_7_,param_4);
      local_f8 = VM_M_BatchSetGlobalVarFloat(*(undefined8 *)(param_1 + 8),param_2,local_e0,local_e8)
      ;
      if (local_e0 != (void *)0x0) {
        local_b0 = local_e0;
        operator_delete__(local_e0);
        local_e0 = (void *)0x0;
        local_e8 = 0;
      }
      if (((local_f8 == 0) && (lVar3 = FUN_180035220(param_3), lVar3 != 0)) && (param_5 == '\0')) {
        basic_string<>(local_38,param_2);
        psVar7 = (shared_ptr<class___ExceptionPtr> *)
                 FUN_180035970((longlong *)(param_1 + 0xf8),
                               (_String_val<std::_Simple_types<char>_> *)local_38);
        std::shared_ptr<__ExceptionPtr>::shared_ptr<__ExceptionPtr>(local_c8,psVar7);
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_38)
        ;
        local_f0 = 0;
        while (lVar3 = FUN_180009510((undefined8 *)local_c8),
              local_f0 < (ulonglong)(longlong)*(int *)(lVar3 + 0x43c)) {
          lVar3 = FUN_180009510((undefined8 *)local_c8);
          local_98 = *(longlong *)(lVar3 + 0x440) + 0x14 + local_f0 * 0x94;
          local_d0 = -1;
          do {
            local_d0 = local_d0 + 1;
          } while (*(char *)(local_98 + local_d0) != '\0');
          if (local_d0 == 0) {
            cVar2 = HSlog_ShouldLog(4);
            if (cVar2 != '\0') {
              p_Var8 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
              uVar9 = FUN_180003ec0(p_Var8);
              local_120 = 0x811;
              local_128 = "CVariableModuBase::SetVarFloatValue";
              HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] link module Run ParamName is null",uVar9,
                             *(undefined4 *)(param_1 + 0x48));
            }
            local_b8 = local_f8;
            FUN_180016480((longlong)local_c8);
            return local_b8;
          }
          pfVar10 = (float *)FUN_180035240(param_3,0);
          FUN_18001b650(local_58,*pfVar10);
          local_80 = FUN_180003ee0((longlong)local_58);
          local_88 = FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_58);
          lVar3 = FUN_180009510((undefined8 *)local_c8);
          local_78 = *(longlong *)(lVar3 + 0x440) + 0x14 + local_f0 * 0x94;
          lVar3 = FUN_180009510((undefined8 *)local_c8);
          local_b4 = VM_M_SetBinayData(*(undefined4 *)
                                        (*(longlong *)(lVar3 + 0x440) + local_f0 * 0x94),local_78,
                                       local_88,local_80 & 0xffffffff);
          if ((local_b4 != 0) && (cVar2 = HSlog_ShouldLog(4), cVar2 != '\0')) {
            lVar3 = FUN_180009510((undefined8 *)local_c8);
            local_a8 = *(longlong *)(lVar3 + 0x440) + 0x14 + local_f0 * 0x94;
            lVar3 = FUN_180009510((undefined8 *)local_c8);
            local_90 = local_f0 * 0x94;
            local_a0 = *(longlong *)(lVar3 + 0x440);
            p_Var8 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
            uVar9 = FUN_180003ec0(p_Var8);
            local_108 = local_a8;
            local_110 = *(undefined4 *)(local_a0 + local_90);
            local_120 = 0x818;
            local_128 = "CVariableModuBase::SetVarFloatValue";
            local_118 = param_2;
            HSlog_LogPrint(4,
                           "[%s] [ModuId:%d] [%s@%d] SetVarFloatValue is error,varName:[%s],id:[%d],paramName:[%s]"
                           ,uVar9,*(undefined4 *)(param_1 + 0x48));
          }
          ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          local_58);
          local_f0 = local_f0 + 1;
        }
        FUN_180016480((longlong)local_c8);
      }
    }
  }
  return local_f8;
}

