// rea decompile_all
// name: FUN_180002b00
// address: 0x180002b00
// body: available
// range: 0x180002b00-0x180002bf7 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *
FUN_180002b00(_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *param_1)

{
  longlong lVar1;
  undefined1 *puVar2;
  undefined1 auStack_188 [32];
  uint local_168;
  HMODULE local_160;
  DWORD local_158;
  undefined8 local_150;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_148 [32];
  CHAR local_128;
  undefined1 local_127 [271];
  ulonglong local_18;
  
  local_150 = 0xfffffffffffffffe;
  local_18 = DAT_180067000 ^ (ulonglong)auStack_188;
  local_168 = 0;
  local_128 = '\0';
  puVar2 = local_127;
  for (lVar1 = 0x103; lVar1 != 0; lVar1 = lVar1 + -1) {
    *puVar2 = 0;
    puVar2 = puVar2 + 1;
  }
  local_160 = (HMODULE)0x0;
  GetModuleHandleExA(4,(LPCSTR)FUN_180002b00,&local_160);
  local_158 = GetModuleFileNameA(local_160,&local_128,0x104);
  basic_string<>(local_148,&local_128);
  lVar1 = FUN_180003fb0((_String_val<std::_Simple_types<char>_> *)local_148,'\\',0xffffffffffffffff)
  ;
  FUN_180003ff0((basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)
                local_148,param_1,lVar1 + 1,0xffffffffffffffff);
  local_168 = local_168 | 1;
  ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_148);
  return param_1;
}

