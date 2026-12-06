// rea decompile_all
// name: FUN_1800343e0
// address: 0x1800343e0
// body: available
// range: 0x1800343e0-0x180034492 inclusive
// range: 0x180034498-0x180034700 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 *
FUN_1800343e0(longlong *param_1,undefined8 *param_2,undefined8 param_3,ios_base *param_4,
             char param_5,char param_6)

{
  uint uVar1;
  longlong *plVar2;
  basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *pbVar3;
  __int64 _Var4;
  ulonglong uVar5;
  ulonglong uVar6;
  undefined8 *puVar7;
  longlong lVar8;
  char *pcVar9;
  undefined8 uVar10;
  ios_base *piVar11;
  undefined8 local_res18;
  undefined1 auStackY_118 [32];
  longlong local_e8;
  longlong local_d8;
  longlong local_90 [3];
  undefined8 local_78;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_70 [32];
  basic_string<char,std::char_traits<char>,std::allocator<char>_> local_50 [32];
  basic_string<char,std::char_traits<char>,std::allocator<char>_> local_30 [32];
  ulonglong local_10;
  
  local_90[1] = 0xfffffffffffffffe;
  local_10 = DAT_180067000 ^ (ulonglong)auStackY_118;
  uVar10 = param_3;
  piVar11 = param_4;
  uVar1 = std::ios_base::flags(param_4);
  if ((uVar1 & 0x4000) == 0) {
    (**(code **)(*param_1 + 0x48))(param_1,param_2,param_3,param_4);
    return param_2;
  }
  plVar2 = (longlong *)std::ios_base::getloc(param_4);
  plVar2 = FUN_18003fd20(plVar2);
  FUN_18001b2d0(local_90);
  basic_string<>(local_70);
  if (param_6 == '\0') {
    pbVar3 = (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)
             FUN_180038650(plVar2,local_30,uVar10,piVar11);
    FID_conflict_assign((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_70,
                        pbVar3);
    ~basic_string<>(local_30);
  }
  else {
    pbVar3 = (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)
             FUN_180038690(plVar2,local_50,uVar10,piVar11);
    FID_conflict_assign((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_70,
                        pbVar3);
    ~basic_string<>(local_50);
  }
  _Var4 = std::ios_base::width(param_4);
  if (0 < _Var4) {
    uVar5 = std::ios_base::width(param_4);
    uVar6 = FUN_180003ee0((longlong)local_70);
    if (uVar6 < uVar5) {
      _Var4 = std::ios_base::width(param_4);
      local_d8 = FUN_180003ee0((longlong)local_70);
      local_d8 = _Var4 - local_d8;
      goto LAB_1800345d9;
    }
  }
  local_d8 = 0;
LAB_1800345d9:
  local_e8 = local_d8;
  uVar1 = std::ios_base::flags(param_4);
  local_res18 = param_3;
  if ((uVar1 & 0x1c0) != 0x40) {
    puVar7 = FUN_1800398a0(param_1,local_90 + 2,param_3,param_5,local_d8);
    local_res18 = *puVar7;
    local_e8 = 0;
  }
  lVar8 = FUN_180003ee0((longlong)local_70);
  pcVar9 = (char *)FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_70);
  puVar7 = FUN_180039820(param_1,&local_78,local_res18,pcVar9,lVar8);
  uVar10 = *puVar7;
  std::ios_base::width(param_4,0);
  FUN_1800398a0(param_1,param_2,uVar10,param_5,local_e8);
  ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_70);
  return param_2;
}

