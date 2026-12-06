// rea decompile_all
// name: FUN_18000aea0
// address: 0x18000aea0
// body: available
// range: 0x18000aea0-0x18000aff9 inclusive
// range: 0x18000b000-0x18000b01c inclusive
// range: 0x18000b030-0x18000b0de inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong * FUN_18000aea0(undefined8 param_1,ulonglong *param_2,LPCSTR param_3,char param_4)

{
  WCHAR WVar1;
  undefined1 auVar2 [16];
  bool bVar3;
  LPWSTR pWVar4;
  int iVar5;
  longlong lVar6;
  __uint64 _Var7;
  WCHAR *lpWideCharStr;
  LPWSTR pWVar8;
  uint CodePage;
  undefined1 auStackY_2c8 [32];
  ulonglong local_268 [2];
  ulonglong local_258;
  ulonglong local_250;
  WCHAR local_248;
  undefined1 local_246 [510];
  ulonglong local_48;
  
  local_48 = DAT_18003c000 ^ (ulonglong)auStackY_2c8;
  if (param_3 != (LPCSTR)0x0) {
    pWVar8 = (LPWSTR)0xffffffffffffffff;
    lVar6 = -1;
    do {
      lVar6 = lVar6 + 1;
    } while (param_3[lVar6] != '\0');
    if (lVar6 != 0) {
      CodePage = -(uint)(param_4 != '\0') & 0xfde9;
      local_250 = 7;
      local_258 = 0;
      local_268[0]._0_2_ = 0;
      FUN_180002350(local_268,&DAT_18002eb1c,0);
      local_248 = L'\0';
      memset(local_246,0,0x1fe);
      bVar3 = false;
      iVar5 = MultiByteToWideChar(CodePage,0,param_3,-1,(LPWSTR)0x0,0);
      lpWideCharStr = (LPWSTR)0x0;
      if (0 < iVar5) {
        if (iVar5 < 0x101) {
          lpWideCharStr = &local_248;
        }
        else {
          auVar2._8_8_ = 0;
          auVar2._0_8_ = (longlong)iVar5;
          _Var7 = SUB168(ZEXT816(2) * auVar2,0);
          if (SUB168(ZEXT816(2) * auVar2,8) != 0) {
            _Var7 = 0xffffffffffffffff;
          }
          lpWideCharStr = operator_new__(_Var7);
          bVar3 = true;
        }
        iVar5 = MultiByteToWideChar(CodePage,0,param_3,-1,lpWideCharStr,iVar5);
        if (0 < iVar5) {
          WVar1 = *lpWideCharStr;
          pWVar4 = (LPWSTR)0x0;
          while (WVar1 != L'\0') {
            pWVar8 = (LPWSTR)((longlong)pWVar8 + 1);
            pWVar4 = pWVar8;
            WVar1 = lpWideCharStr[(longlong)pWVar8];
          }
          FUN_180002350(local_268,lpWideCharStr,(ulonglong)pWVar4);
        }
      }
      if ((bVar3) && (lpWideCharStr != (LPWSTR)0x0)) {
        operator_delete__(lpWideCharStr);
      }
      param_2[3] = 7;
      param_2[2] = 0;
      *(undefined2 *)param_2 = 0;
      if (local_250 < 8) {
        if (local_258 + 1 != 0) {
          memmove(param_2,local_268,(local_258 + 1) * 2);
        }
      }
      else {
        *param_2 = CONCAT62(local_268[0]._2_6_,(undefined2)local_268[0]);
      }
      param_2[2] = local_258;
      param_2[3] = local_250;
      return param_2;
    }
  }
  param_2[3] = 7;
  param_2[2] = 0;
  *(undefined2 *)param_2 = 0;
  FUN_180002350(param_2,&DAT_18002eb1c,0);
  return param_2;
}

