// rea decompile_all
// name: FUN_1800022f0
// address: 0x1800022f0
// body: available
// range: 0x1800022f0-0x18000254d inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *
FUN_1800022f0(_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *param_1,
             undefined8 *param_2)

{
  bool bVar1;
  int iVar2;
  longlong lVar3;
  LPCWSTR pWVar4;
  undefined1 *puVar5;
  undefined1 auStackY_1c8 [32];
  char *local_178;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_140 [40];
  char local_118;
  undefined1 local_117 [255];
  ulonglong local_18;
  
  local_18 = DAT_180067000 ^ (ulonglong)auStackY_1c8;
  lVar3 = FUN_180003ee0((longlong)param_2);
  if (lVar3 == 0) {
    basic_string<>(param_1,"");
    ~basic_string<>(param_2);
  }
  else {
    local_178 = (char *)0x0;
    basic_string<>(local_140,"");
    local_118 = '\0';
    puVar5 = local_117;
    for (lVar3 = 0xff; lVar3 != 0; lVar3 = lVar3 + -1) {
      *puVar5 = 0;
      puVar5 = puVar5 + 1;
    }
    bVar1 = false;
    pWVar4 = (LPCWSTR)FUN_180004450(param_2);
    iVar2 = WideCharToMultiByte(0xfde9,0,pWVar4,-1,(LPSTR)0x0,0,(LPCSTR)0x0,(LPBOOL)0x0);
    if (0 < iVar2) {
      bVar1 = 0x100 < iVar2;
      if (bVar1) {
        local_178 = operator_new((longlong)iVar2);
      }
      else {
        local_178 = &local_118;
      }
      pWVar4 = (LPCWSTR)FUN_180004450(param_2);
      iVar2 = WideCharToMultiByte(0xfde9,0,pWVar4,-1,local_178,iVar2,(LPCSTR)0x0,(LPBOOL)0x0);
      if (0 < iVar2) {
        FUN_180003c40((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_140,
                      local_178);
      }
    }
    if ((bVar1) && (local_178 != (char *)0x0)) {
      operator_delete__(local_178);
    }
    basic_string<>(param_1,local_140);
    ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_140);
    ~basic_string<>(param_2);
  }
  return (_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *)
         (local_18 ^ (ulonglong)auStackY_1c8);
}

