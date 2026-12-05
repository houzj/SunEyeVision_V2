// rea decompile_all
// name: FUN_18002ed30
// address: 0x18002ed30
// body: available
// range: 0x18002ed30-0x18002f12f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18002ed30(longlong param_1,longlong param_2,_Container_base0 *param_3)

{
  char cVar1;
  _String_val<std::_Simple_types<char>_> *p_Var2;
  undefined8 uVar3;
  longlong lVar4;
  undefined1 *puVar5;
  undefined1 auStack_b8 [32];
  char *local_98;
  int *local_90;
  int *local_88;
  int local_78;
  int local_74;
  int local_70;
  int local_6c;
  longlong local_68;
  undefined8 local_60;
  longlong local_58;
  void *local_50;
  undefined8 local_48;
  undefined8 local_40;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_38 [32];
  ulonglong local_18;
  
  local_40 = 0xfffffffffffffffe;
  local_18 = DAT_180067000 ^ (ulonglong)auStack_b8;
  local_78 = 0;
  if (param_2 == 0) {
    local_78 = -0x1fffffff;
  }
  else {
    local_6c = 0;
    local_74 = 0;
    do {
      local_70 = 0;
      if (*(longlong *)(param_1 + 0x548) == 0) {
        local_48 = thunk_FUN_1800502e4(0x1000);
        *(undefined8 *)(param_1 + 0x548) = local_48;
        if (*(longlong *)(param_1 + 0x548) == 0) {
          cVar1 = HSlog_ShouldLog(2);
          if (cVar1 != '\0') {
            p_Var2 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
            uVar3 = FUN_180003ec0(p_Var2);
            local_90 = (int *)CONCAT44(local_90._4_4_,0xb12);
            local_98 = "CVariableModuBase::GetVarStringValue";
            HSlog_LogPrint(2,"[%s] [ModuId:%d] [%s@%d] m_pchGetString = NULL.",uVar3,
                           *(undefined4 *)(param_1 + 0x48));
          }
          return -0x1fffffe8;
        }
        *(undefined4 *)(param_1 + 0x550) = 0x1000;
      }
      local_68 = (longlong)*(int *)(param_1 + 0x550);
      puVar5 = *(undefined1 **)(param_1 + 0x548);
      for (lVar4 = local_68; lVar4 != 0; lVar4 = lVar4 + -1) {
        *puVar5 = 0;
        puVar5 = puVar5 + 1;
      }
      local_88 = &local_6c;
      local_90 = &local_70;
      local_98 = (char *)CONCAT44(local_98._4_4_,*(undefined4 *)(param_1 + 0x550));
      local_78 = VM_M_GetGlobalVarString
                           (*(undefined8 *)(param_1 + 8),param_2,local_74,
                            *(undefined8 *)(param_1 + 0x548));
      if ((local_78 == -0x1fffffee) && (*(longlong *)(param_1 + 0x548) != 0)) {
        local_50 = *(void **)(param_1 + 0x548);
        operator_delete__(local_50);
        *(undefined8 *)(param_1 + 0x548) = 0;
        local_60 = thunk_FUN_1800502e4((longlong)local_70);
        *(undefined8 *)(param_1 + 0x548) = local_60;
        if (*(longlong *)(param_1 + 0x548) == 0) {
          cVar1 = HSlog_ShouldLog(2);
          if (cVar1 != '\0') {
            p_Var2 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
            uVar3 = FUN_180003ec0(p_Var2);
            local_90 = (int *)CONCAT44(local_90._4_4_,0xb24);
            local_98 = "CVariableModuBase::GetVarStringValue";
            HSlog_LogPrint(2,"[%s] [ModuId:%d] [%s@%d] m_pchGetString = NULL.",uVar3,
                           *(undefined4 *)(param_1 + 0x48));
          }
          return -0x1fffffe8;
        }
        *(int *)(param_1 + 0x550) = local_70;
        local_58 = (longlong)*(int *)(param_1 + 0x550);
        puVar5 = *(undefined1 **)(param_1 + 0x548);
        for (lVar4 = local_58; lVar4 != 0; lVar4 = lVar4 + -1) {
          *puVar5 = 0;
          puVar5 = puVar5 + 1;
        }
        local_88 = &local_6c;
        local_90 = &local_70;
        local_98 = (char *)CONCAT44(local_98._4_4_,*(undefined4 *)(param_1 + 0x550));
        local_78 = VM_M_GetGlobalVarString
                             (*(undefined8 *)(param_1 + 8),param_2,local_74,
                              *(undefined8 *)(param_1 + 0x548));
      }
      if (local_78 != 0) {
        return local_78;
      }
      if (local_74 == 0) {
        FUN_1800356b0(param_3,(longlong)local_6c);
      }
      basic_string<>(local_38,"");
      std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::assign
                ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_38,
                 *(char **)(param_1 + 0x548),(longlong)local_70);
      uVar3 = FUN_180002550(local_38);
      FUN_180004600(param_3,uVar3);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_38);
      local_74 = local_74 + 1;
    } while (local_74 < local_6c);
  }
  return local_78;
}

