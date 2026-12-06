// rea decompile_all
// name: FUN_18002acf0
// address: 0x18002acf0
// body: available
// range: 0x18002acf0-0x18002b264 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18002acf0(longlong param_1,char *param_2,longlong *param_3,undefined1 param_4,char param_5)

{
  undefined1 auVar1 [16];
  char cVar2;
  longlong lVar3;
  __uint64 _Var4;
  _String_val<std::_Simple_types<char>_> *p_Var5;
  undefined8 uVar6;
  shared_ptr<class___ExceptionPtr> *psVar7;
  undefined1 auStack_118 [32];
  char *local_f8;
  undefined4 local_f0;
  char *local_e8;
  undefined4 local_e0;
  longlong local_d8;
  int local_c8;
  int local_c4;
  ulonglong local_c0;
  int local_b8;
  void *local_b0;
  longlong local_a8;
  shared_ptr<__ExceptionPtr> local_a0 [16];
  int local_90;
  int local_8c;
  void *local_88;
  longlong local_80;
  ulonglong local_78;
  longlong local_70;
  ulonglong local_68;
  longlong local_60;
  longlong local_58;
  longlong local_50;
  void *local_48;
  undefined8 local_40;
  undefined8 local_38;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_30 [32];
  ulonglong local_10;
  
  local_38 = 0xfffffffffffffffe;
  local_10 = DAT_180067000 ^ (ulonglong)auStack_118;
  lVar3 = FUN_1800047a0(param_3);
  if ((lVar3 == 0) || (param_2 == (char *)0x0)) {
    local_c4 = -0x1fffffff;
  }
  else {
    local_c4 = 0;
    lVar3 = FUN_1800047a0(param_3);
    local_b8 = (int)lVar3;
    local_78 = (ulonglong)local_b8;
    auVar1._8_8_ = 0;
    auVar1._0_8_ = local_78;
    _Var4 = SUB168(ZEXT816(0x10) * auVar1,0);
    if (SUB168(ZEXT816(0x10) * auVar1,8) != 0) {
      _Var4 = 0xffffffffffffffff;
    }
    local_b0 = (void *)thunk_FUN_1800502e4(_Var4);
    local_48 = local_b0;
    if (local_b0 == (void *)0x0) {
      cVar2 = HSlog_ShouldLog(4);
      if (cVar2 != '\0') {
        p_Var5 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
        uVar6 = FUN_180003ec0(p_Var5);
        local_f0 = 0x851;
        local_f8 = "CVariableModuBase::SetVarStringValue";
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] STRING_UNIT new memory is error",uVar6,
                       *(undefined4 *)(param_1 + 0x48));
      }
      local_c4 = -0x1ffffffe;
    }
    else {
      for (local_c8 = 0; local_c8 < local_b8; local_c8 = local_c8 + 1) {
        p_Var5 = (_String_val<std::_Simple_types<char>_> *)FUN_180035730(param_3,(longlong)local_c8)
        ;
        uVar6 = FUN_180003ec0(p_Var5);
        *(undefined8 *)((longlong)local_b0 + (longlong)local_c8 * 0x10) = uVar6;
        lVar3 = FUN_180035730(param_3,(longlong)local_c8);
        uVar6 = FUN_180003ee0(lVar3);
        *(int *)((longlong)local_b0 + (longlong)local_c8 * 0x10 + 8) = (int)uVar6;
        lVar3 = FUN_180035730(param_3,(longlong)local_c8);
        uVar6 = FUN_180003ee0(lVar3);
        *(int *)((longlong)local_b0 + (longlong)local_c8 * 0x10 + 0xc) = (int)uVar6;
      }
      local_f8 = (char *)CONCAT71(local_f8._1_7_,param_4);
      local_c4 = VM_M_BatchSetGlobalVarString
                           (*(undefined8 *)(param_1 + 8),param_2,local_b0,local_b8);
      local_88 = local_b0;
      operator_delete__(local_b0);
      if (((local_c4 == 0) && (lVar3 = FUN_1800047a0(param_3), lVar3 != 0)) && (param_5 == '\0')) {
        basic_string<>(local_30,param_2);
        psVar7 = (shared_ptr<class___ExceptionPtr> *)
                 FUN_180035970((longlong *)(param_1 + 0xf8),
                               (_String_val<std::_Simple_types<char>_> *)local_30);
        std::shared_ptr<__ExceptionPtr>::shared_ptr<__ExceptionPtr>(local_a0,psVar7);
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_30)
        ;
        local_c0 = 0;
        while (lVar3 = FUN_180009510((undefined8 *)local_a0),
              local_c0 < (ulonglong)(longlong)*(int *)(lVar3 + 0x43c)) {
          lVar3 = FUN_180009510((undefined8 *)local_a0);
          local_50 = *(longlong *)(lVar3 + 0x440) + 0x14 + local_c0 * 0x94;
          local_a8 = -1;
          do {
            local_a8 = local_a8 + 1;
          } while (*(char *)(local_50 + local_a8) != '\0');
          if (local_a8 == 0) {
            cVar2 = HSlog_ShouldLog(4);
            if (cVar2 != '\0') {
              p_Var5 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
              uVar6 = FUN_180003ec0(p_Var5);
              local_f0 = 0x866;
              local_f8 = "CVariableModuBase::SetVarStringValue";
              HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] link module Run ParamName is null",uVar6,
                             *(undefined4 *)(param_1 + 0x48));
            }
            local_8c = local_c4;
            FUN_180016480((longlong)local_a0);
            return local_8c;
          }
          lVar3 = FUN_180035730(param_3,0);
          local_68 = FUN_180003ee0(lVar3);
          p_Var5 = (_String_val<std::_Simple_types<char>_> *)FUN_180035730(param_3,0);
          local_40 = FUN_180003ec0(p_Var5);
          lVar3 = FUN_180009510((undefined8 *)local_a0);
          local_58 = *(longlong *)(lVar3 + 0x440) + 0x14 + local_c0 * 0x94;
          lVar3 = FUN_180009510((undefined8 *)local_a0);
          local_90 = VM_M_SetBinayData(*(undefined4 *)
                                        (*(longlong *)(lVar3 + 0x440) + local_c0 * 0x94),local_58,
                                       local_40,local_68 & 0xffffffff);
          if ((local_90 != 0) && (cVar2 = HSlog_ShouldLog(4), cVar2 != '\0')) {
            lVar3 = FUN_180009510((undefined8 *)local_a0);
            local_80 = *(longlong *)(lVar3 + 0x440) + 0x14 + local_c0 * 0x94;
            lVar3 = FUN_180009510((undefined8 *)local_a0);
            local_60 = local_c0 * 0x94;
            local_70 = *(longlong *)(lVar3 + 0x440);
            p_Var5 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
            uVar6 = FUN_180003ec0(p_Var5);
            local_d8 = local_80;
            local_e0 = *(undefined4 *)(local_70 + local_60);
            local_f0 = 0x86c;
            local_f8 = "CVariableModuBase::SetVarStringValue";
            local_e8 = param_2;
            HSlog_LogPrint(4,
                           "[%s] [ModuId:%d] [%s@%d] SetVarStringValue is error,varName:[%s],id:[%d],paramName:[%s]"
                           ,uVar6,*(undefined4 *)(param_1 + 0x48));
          }
          local_c0 = local_c0 + 1;
        }
        FUN_180016480((longlong)local_a0);
      }
    }
  }
  return local_c4;
}

