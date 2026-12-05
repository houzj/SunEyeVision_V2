// rea decompile_all
// name: FUN_18004d700
// address: 0x18004d700
// body: available
// range: 0x18004d700-0x18004d9ba inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18004d700(longlong *param_1)

{
  char cVar1;
  _String_val<std::_Simple_types<char>_> *p_Var2;
  undefined8 uVar3;
  longlong lVar4;
  int *piVar5;
  undefined1 auStack_c8 [32];
  char *local_a8;
  undefined4 local_a0;
  int local_98;
  int local_88;
  int local_84;
  int *local_80;
  int local_78 [2];
  ulonglong local_70;
  int *local_68;
  longlong local_60;
  int *local_58;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_50;
  int *local_48;
  int *local_40;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_38 [32];
  ulonglong local_18;
  
  local_18 = DAT_180067000 ^ (ulonglong)auStack_c8;
  local_88 = 0xe00000ff;
  local_78[0] = 0;
  local_88 = VM_M_GetCreateModuleCause(param_1[1],local_78);
  if ((local_88 != 0) && (cVar1 = HSlog_ShouldLog(4), cVar1 != '\0')) {
    p_Var2 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
    uVar3 = FUN_180003ec0(p_Var2);
    local_98 = local_88;
    local_a0 = 0x3f;
    local_a8 = "CVmLogicModuleBase::ResetDefaultParam";
    HSlog_LogPrint(4,&DAT_180059a10,uVar3,(int)param_1[9]);
  }
  if (local_78[0] != 2) {
    local_60 = 0x58484;
    local_68 = (int *)FUN_1800502e4(0x58484);
    lVar4 = local_60;
    piVar5 = local_68;
    if (local_68 == (int *)0x0) {
      local_58 = (int *)0x0;
    }
    else {
      for (; local_58 = local_68, lVar4 != 0; lVar4 = lVar4 + -1) {
        *(undefined1 *)piVar5 = 0;
        piVar5 = (int *)((longlong)piVar5 + 1);
      }
    }
    local_80 = local_58;
    if (local_58 == (int *)0x0) {
      cVar1 = HSlog_ShouldLog(4);
      if (cVar1 != '\0') {
        p_Var2 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
        uVar3 = FUN_180003ec0(p_Var2);
        local_a0 = 0x48;
        local_a8 = "CVmLogicModuleBase::ResetDefaultParam";
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] New param value list fail.",uVar3,(int)param_1[9]
                      );
      }
      local_88 = -0x1ffffffd;
    }
    else {
      local_50 = FUN_180002d00(local_38);
      uVar3 = FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_50);
      local_88 = VM_M_GetDefaultConfigByFile(param_1[1],uVar3,local_80,0);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_38);
      if (local_88 == 0) {
        for (local_84 = 0; local_84 < *local_80; local_84 = local_84 + 1) {
          local_40 = local_80 + (longlong)local_84 * 0x161 + 0x42;
          local_70 = 0xffffffffffffffff;
          do {
            local_70 = local_70 + 1;
          } while (*(char *)((longlong)local_40 + local_70) != '\0');
          (**(code **)(*param_1 + 0x18))
                    (param_1,local_80 + (longlong)local_84 * 0x161 + 1,
                     local_80 + (longlong)local_84 * 0x161 + 0x42,local_70 & 0xffffffff);
        }
      }
      local_48 = local_80;
      operator_delete(local_80);
    }
  }
  return local_88;
}

