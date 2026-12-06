// rea decompile_all
// name: FUN_1800033f0
// address: 0x1800033f0
// body: available
// range: 0x1800033f0-0x1800037af inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *
FUN_1800033f0(_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *param_1,
             basic_string<char,std::char_traits<char>,std::allocator<char>_> *param_2)

{
  int iVar1;
  char cVar2;
  undefined8 uVar3;
  char *pcVar4;
  byte *pbVar5;
  undefined1 auStack_88 [32];
  int local_68;
  char acStack_64 [4];
  int local_60;
  char acStack_5c [4];
  int local_58;
  int local_54;
  uint local_50;
  int local_4c;
  ulonglong local_48;
  undefined8 local_40;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_38 [32];
  ulonglong local_18;
  
  local_40 = 0xfffffffffffffffe;
  local_18 = DAT_180067000 ^ (ulonglong)auStack_88;
  local_50 = 0;
  uVar3 = FUN_180003ee0((longlong)param_2);
  local_54 = (int)uVar3;
  local_68 = 0;
  local_60 = 0;
  local_58 = 0;
  basic_string<>(local_38);
  while( true ) {
    iVar1 = local_54;
    local_4c = local_54;
    local_54 = local_54 + -1;
    if ((iVar1 == 0) ||
       (pcVar4 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                           (param_2,(longlong)local_58), *pcVar4 == '=')) break;
    pbVar5 = (byte *)std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::
                     operator[](param_2,(longlong)local_58);
    cVar2 = FUN_180003030(*pbVar5);
    if (cVar2 == '\0') break;
    pcVar4 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                       (param_2,(longlong)local_58);
    acStack_64[local_68] = *pcVar4;
    local_68 = local_68 + 1;
    local_58 = local_58 + 1;
    if (local_68 == 4) {
      for (local_68 = 0; local_68 < 4; local_68 = local_68 + 1) {
        cVar2 = FUN_180003f70((_String_val<std::_Simple_types<char>_> *)&DAT_180068178,
                              acStack_64[local_68],0);
        acStack_64[local_68] = cVar2;
      }
      acStack_5c[0] = (char)((int)((byte)acStack_64[1] & 0x30) >> 4) + acStack_64[0] * '\x04';
      acStack_5c[1] = acStack_64[1] * '\x10' + (char)((int)((byte)acStack_64[2] & 0x3c) >> 2);
      acStack_5c[2] = acStack_64[2] * '@' + acStack_64[3];
      for (local_68 = 0; local_68 < 3; local_68 = local_68 + 1) {
        std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator+=
                  ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_38,
                   acStack_5c[local_68]);
      }
      local_68 = 0;
    }
  }
  if (local_68 != 0) {
    for (local_60 = local_68; local_60 < 4; local_60 = local_60 + 1) {
      local_48 = (longlong)local_60;
      if (3 < (ulonglong)(longlong)local_60) {
        __report_rangecheckfailure();
      }
      acStack_64[local_48] = '\0';
    }
    for (local_60 = 0; local_60 < 4; local_60 = local_60 + 1) {
      cVar2 = FUN_180003f70((_String_val<std::_Simple_types<char>_> *)&DAT_180068178,
                            acStack_64[local_60],0);
      acStack_64[local_60] = cVar2;
    }
    acStack_5c[0] = (char)((int)((byte)acStack_64[1] & 0x30) >> 4) + acStack_64[0] * '\x04';
    acStack_5c[1] = acStack_64[1] * '\x10' + (char)((int)((byte)acStack_64[2] & 0x3c) >> 2);
    acStack_5c[2] = acStack_64[2] * '@' + acStack_64[3];
    for (local_60 = 0; local_60 < local_68 + -1; local_60 = local_60 + 1) {
      std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator+=
                ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_38,
                 acStack_5c[local_60]);
    }
  }
  basic_string<>(param_1,local_38);
  local_50 = local_50 | 1;
  ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_38);
  return param_1;
}

