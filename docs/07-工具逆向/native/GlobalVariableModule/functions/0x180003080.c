// rea decompile_all
// name: FUN_180003080
// address: 0x180003080
// body: available
// range: 0x180003080-0x1800033e4 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *
FUN_180003080(_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *param_1,
             byte *param_2,int param_3)

{
  bool bVar1;
  int iVar2;
  char *pcVar3;
  byte *local_res10;
  int local_res18;
  undefined1 auStack_88 [32];
  byte abStack_68 [4];
  int local_64;
  int local_60;
  byte abStack_5c [4];
  uint local_58;
  int local_54;
  int local_50;
  ulonglong local_48;
  undefined8 local_40;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_38 [32];
  ulonglong local_18;
  
  local_40 = 0xfffffffffffffffe;
  local_18 = DAT_180067000 ^ (ulonglong)auStack_88;
  local_58 = 0;
  basic_string<>(local_38);
  local_64 = 0;
  local_60 = 0;
  local_res10 = param_2;
  local_res18 = param_3;
  while( true ) {
    local_54 = local_res18;
    iVar2 = local_res18 + -1;
    if (local_res18 == 0) break;
    abStack_68[local_64] = *local_res10;
    local_64 = local_64 + 1;
    local_res10 = local_res10 + 1;
    local_res18 = iVar2;
    if (local_64 == 3) {
      abStack_5c[0] = (byte)((int)(abStack_68[0] & 0xfc) >> 2);
      abStack_5c[1] = (abStack_68[0] & 3) * '\x10' + (char)((int)(abStack_68[1] & 0xf0) >> 4);
      abStack_5c[2] = (char)((int)(abStack_68[2] & 0xc0) >> 6) + (abStack_68[1] & 0xf) * '\x04';
      abStack_5c[3] = abStack_68[2] & 0x3f;
      for (local_64 = 0; local_64 < 4; local_64 = local_64 + 1) {
        pcVar3 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                           ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                            &DAT_180068178,(ulonglong)abStack_5c[local_64]);
        std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator+=
                  ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_38,
                   *pcVar3);
      }
      local_64 = 0;
    }
  }
  if (local_64 != 0) {
    for (local_60 = local_64; local_60 < 3; local_60 = local_60 + 1) {
      local_48 = (longlong)local_60;
      if (2 < (ulonglong)(longlong)local_60) {
        __report_rangecheckfailure();
      }
      abStack_68[local_48] = 0;
    }
    abStack_5c[0] = (byte)((int)(abStack_68[0] & 0xfc) >> 2);
    abStack_5c[1] = (abStack_68[0] & 3) * '\x10' + (char)((int)(abStack_68[1] & 0xf0) >> 4);
    abStack_5c[2] = (char)((int)(abStack_68[2] & 0xc0) >> 6) + (abStack_68[1] & 0xf) * '\x04';
    abStack_5c[3] = abStack_68[2] & 0x3f;
    for (local_60 = 0; local_60 < local_64 + 1; local_60 = local_60 + 1) {
      pcVar3 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                         ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          &DAT_180068178,(ulonglong)abStack_5c[local_60]);
      std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator+=
                ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_38,*pcVar3
                );
    }
    while( true ) {
      local_50 = local_64;
      iVar2 = local_64 + 1;
      bVar1 = 2 < local_64;
      local_64 = iVar2;
      if (bVar1) break;
      std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator+=
                ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_38,'=');
    }
  }
  basic_string<>(param_1,local_38);
  local_58 = local_58 | 1;
  ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_38);
  return param_1;
}

