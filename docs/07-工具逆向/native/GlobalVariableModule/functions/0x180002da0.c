// rea decompile_all
// name: FUN_180002da0
// address: 0x180002da0
// body: available
// range: 0x180002da0-0x18000302c inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *
FUN_180002da0(_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *param_1,
             LPCSTR param_2)

{
  undefined1 auVar1 [16];
  bool bVar2;
  int iVar3;
  __uint64 _Var4;
  longlong lVar5;
  undefined1 *puVar6;
  undefined1 auStackY_2b8 [32];
  LPWSTR local_278;
  longlong local_268;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_238 [32];
  WCHAR local_218;
  undefined1 local_216 [510];
  ulonglong local_18;
  
  local_18 = DAT_180067000 ^ (ulonglong)auStackY_2b8;
  if (param_2 != (LPCSTR)0x0) {
    local_268 = -1;
    do {
      local_268 = local_268 + 1;
    } while (param_2[local_268] != '\0');
    if (local_268 != 0) {
      local_278 = (LPWSTR)0x0;
      basic_string<>(local_238,(short *)&DAT_180055ab8);
      local_218 = L'\0';
      puVar6 = local_216;
      for (lVar5 = 0x1fe; lVar5 != 0; lVar5 = lVar5 + -1) {
        *puVar6 = 0;
        puVar6 = puVar6 + 1;
      }
      bVar2 = false;
      iVar3 = MultiByteToWideChar(0xfde9,0,param_2,-1,(LPWSTR)0x0,0);
      if (iVar3 < 1) {
        GetLastError();
        printf("MultiByteToWideChar failed, sys error=%lu");
      }
      else {
        if (iVar3 < 0x101) {
          local_278 = &local_218;
        }
        else {
          auVar1._8_8_ = 0;
          auVar1._0_8_ = (longlong)iVar3;
          _Var4 = SUB168(ZEXT816(2) * auVar1,0);
          if (SUB168(ZEXT816(2) * auVar1,8) != 0) {
            _Var4 = 0xffffffffffffffff;
          }
          local_278 = (LPWSTR)thunk_FUN_1800502e4(_Var4);
          if (local_278 == (LPWSTR)0x0) {
            printf("Allocate memory failed");
            goto LAB_180002fb9;
          }
          bVar2 = true;
        }
        iVar3 = MultiByteToWideChar(0xfde9,0,param_2,-1,local_278,iVar3);
        if (iVar3 < 1) {
          GetLastError();
          printf("MultiByteToWideChar failed, sys error=%lu");
        }
        else {
          FUN_1800042d0((undefined8 *)local_238,local_278);
        }
      }
LAB_180002fb9:
      if ((bVar2) && (local_278 != (LPWSTR)0x0)) {
        operator_delete__(local_278);
      }
      basic_string<>(param_1,local_238);
      ~basic_string<>((undefined8 *)local_238);
      goto LAB_180003014;
    }
  }
  basic_string<>(param_1,(short *)&DAT_180055ab4);
LAB_180003014:
  return (_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *)
         (local_18 ^ (ulonglong)auStackY_2b8);
}

