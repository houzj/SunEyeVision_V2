// rea decompile_all
// name: FUN_180002730
// address: 0x180002730
// body: available
// range: 0x180002730-0x1800029f8 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 FUN_180002730(char *param_1,char *param_2,longlong param_3,_Container_base0 *param_4)

{
  longlong lVar1;
  undefined1 auStack_118 [32];
  __uint64 local_f8;
  longlong local_f0;
  undefined4 local_e8;
  longlong local_e0;
  undefined4 local_d8;
  __uint64 local_d0;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_c8;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_c0;
  undefined8 local_b8;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_b0 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_90 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_70 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_50 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_30 [32];
  ulonglong local_10;
  
  local_b8 = 0xfffffffffffffffe;
  local_10 = DAT_180067000 ^ (ulonglong)auStack_118;
  if (param_1 == (char *)0x0) {
    local_d8 = 0xe0000018;
  }
  else if (param_2 == (char *)0x0) {
    local_d8 = 0xe0000018;
  }
  else {
    basic_string<>(local_b0,param_1);
    basic_string<>(local_70,param_2);
    basic_string<>(local_90,"");
    FUN_1800047c0(param_4);
    local_f8 = 0;
    local_f0 = FUN_180003f20((_String_val<std::_Simple_types<char>_> *)local_b0,
                             (_String_val<std::_Simple_types<char>_> *)local_70,0);
    local_e0 = 0;
    while (local_f0 != -1) {
      local_c8 = FUN_180003ff0((basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                                *)local_b0,local_50,local_f8,local_f0 - local_f8);
      FUN_180003b30((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_90,
                    (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_c8);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_50);
      FUN_180008490(param_4,local_90);
      lVar1 = FUN_180003ee0((longlong)local_70);
      local_f8 = local_f0 + lVar1;
      local_e0 = local_e0 + 1;
      if (local_e0 == param_3 + -1) break;
      local_f0 = FUN_180003f20((_String_val<std::_Simple_types<char>_> *)local_b0,
                               (_String_val<std::_Simple_types<char>_> *)local_70,local_f8);
    }
    local_d0 = FUN_180003ee0((longlong)local_b0);
    if (local_d0 != local_f8) {
      local_c0 = FUN_180003ff0((basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                                *)local_b0,local_30,local_f8,local_d0 - local_f8);
      FUN_180003b30((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_90,
                    (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_c0);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_30);
      FUN_180008490(param_4,local_90);
    }
    lVar1 = FUN_1800047a0((longlong *)param_4);
    if (lVar1 == param_3) {
      local_e8 = 0;
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_90);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_70);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_b0);
      local_d8 = local_e8;
    }
    else {
      local_d8 = 0xe0000018;
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_90);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_70);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_b0);
    }
  }
  return local_d8;
}

