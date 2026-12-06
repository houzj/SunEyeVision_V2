// rea decompile_all
// name: FUN_180002140
// address: 0x180002140
// body: available
// range: 0x180002140-0x1800022ee inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180002140(undefined8 *param_1)

{
  longlong lVar1;
  undefined1 *puVar2;
  undefined1 auStack_2b8 [32];
  ulonglong local_298;
  HMODULE local_290;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_288;
  DWORD local_280;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_278;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_270 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_250 [40];
  WCHAR local_228;
  undefined1 local_226 [526];
  ulonglong local_18;
  
  local_18 = DAT_180067000 ^ (ulonglong)auStack_2b8;
  FUN_180004430(param_1);
  local_228 = L'\0';
  puVar2 = local_226;
  for (lVar1 = 0x206; lVar1 != 0; lVar1 = lVar1 + -1) {
    *puVar2 = 0;
    puVar2 = puVar2 + 1;
  }
  local_290 = (HMODULE)0x0;
  GetModuleHandleExW(6,(LPCWSTR)FUN_180002140,&local_290);
  local_280 = GetModuleFileNameW(local_290,&local_228,0x104);
  FUN_1800042d0(param_1,&local_228);
  local_298 = FUN_180004470(param_1,L"\\",0xffffffffffffffff);
  if (local_298 == -1) {
    local_298 = 0xffffffffffffffff;
  }
  else {
    local_288 = FUN_1800044f0(param_1,local_270,local_298 + 1,0xffffffffffffffff);
    FUN_1800041c0(param_1,(undefined8 *)local_288);
    ~basic_string<>((undefined8 *)local_270);
    local_298 = FUN_180004470(param_1,L".",0xffffffffffffffff);
    if (local_298 != 0xffffffffffffffff) {
      local_278 = FUN_1800044f0(param_1,local_250,0,local_298);
      FUN_1800041c0(param_1,(undefined8 *)local_278);
      ~basic_string<>((undefined8 *)local_250);
    }
  }
  FUN_180004450(param_1);
  return;
}

