// rea decompile_all
// name: FUN_180002c00
// address: 0x180002c00
// body: available
// range: 0x180002c00-0x180002cfb inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *
FUN_180002c00(_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *param_1)

{
  longlong lVar1;
  undefined1 *puVar2;
  undefined1 auStack_618 [32];
  uint local_5f8;
  HMODULE local_5f0;
  DWORD local_5e8;
  undefined8 local_5e0;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_5d8 [32];
  WCHAR local_5b8;
  undefined1 local_5b6 [1438];
  ulonglong local_18;
  
  local_5e0 = 0xfffffffffffffffe;
  local_18 = DAT_180067000 ^ (ulonglong)auStack_618;
  local_5f8 = 0;
  local_5b8 = L'\0';
  puVar2 = local_5b6;
  for (lVar1 = 0x59e; lVar1 != 0; lVar1 = lVar1 + -1) {
    *puVar2 = 0;
    puVar2 = puVar2 + 1;
  }
  local_5f0 = (HMODULE)0x0;
  GetModuleHandleExW(4,(LPCWSTR)FUN_180002c00,&local_5f0);
  local_5e8 = GetModuleFileNameW(local_5f0,&local_5b8,0x2d0);
  basic_string<>(local_5d8,&local_5b8);
  lVar1 = FUN_1800044b0((undefined8 *)local_5d8,L'\\',0xffffffffffffffff);
  FUN_1800044f0((undefined8 *)local_5d8,param_1,lVar1 + 1,0xffffffffffffffff);
  local_5f8 = local_5f8 | 1;
  ~basic_string<>((undefined8 *)local_5d8);
  return param_1;
}

