// rea decompile_all
// name: FUN_180030fd0
// address: 0x180030fd0
// body: available
// range: 0x180030fd0-0x1800311b0 inclusive
// range: 0x1800311c4-0x180031258 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_180030fd0(undefined8 *param_1,LPCSTR param_2)

{
  WCHAR WVar1;
  undefined1 auVar2 [16];
  bool bVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  __uint64 _Var7;
  WCHAR *lpWideCharStr;
  LPWSTR pWVar8;
  LPWSTR pWVar9;
  undefined1 auStackY_2b8 [32];
  undefined2 local_260;
  undefined6 uStack_25e;
  longlong local_250;
  ulonglong local_248;
  WCHAR local_238;
  undefined1 local_236 [510];
  ulonglong local_38;
  
  local_38 = DAT_18005c000 ^ (ulonglong)auStackY_2b8;
  pWVar9 = (LPWSTR)0x0;
  if (param_2 == (LPCSTR)0x0) {
    param_1[3] = 7;
    param_1[2] = 0;
    *(undefined2 *)param_1 = 0;
    FUN_18001c550(param_1,&DAT_18004a2b0,0);
    return param_1;
  }
  local_248 = 7;
  local_250 = 0;
  local_260 = 0;
  FUN_18001c550(&local_260,&DAT_18004a2b0,0);
  local_238 = L'\0';
  memset(local_236,0,0x1fe);
  bVar3 = false;
  pWVar8 = (LPWSTR)0xffffffffffffffff;
  iVar5 = MultiByteToWideChar(0xfde9,0,param_2,-1,(LPWSTR)0x0,0);
  if (iVar5 < 1) {
    cVar4 = FUN_180002bf0(4);
    lpWideCharStr = pWVar9;
    if (cVar4 == '\0') goto LAB_1800311af;
    GetLastError();
    uVar6 = FUN_180002910();
  }
  else {
    if (iVar5 < 0x101) {
      lpWideCharStr = &local_238;
    }
    else {
      auVar2._8_8_ = 0;
      auVar2._0_8_ = (longlong)iVar5;
      _Var7 = SUB168(ZEXT816(2) * auVar2,0);
      if (SUB168(ZEXT816(2) * auVar2,8) != 0) {
        _Var7 = 0xffffffffffffffff;
      }
      lpWideCharStr = operator_new(_Var7);
      bVar3 = true;
    }
    iVar5 = MultiByteToWideChar(0xfde9,0,param_2,-1,lpWideCharStr,iVar5);
    if (0 < iVar5) {
      WVar1 = *lpWideCharStr;
      while (WVar1 != L'\0') {
        pWVar8 = (LPWSTR)((longlong)pWVar8 + 1);
        pWVar9 = pWVar8;
        WVar1 = lpWideCharStr[(longlong)pWVar8];
      }
      FUN_18001c550(&local_260,lpWideCharStr,pWVar9);
      goto LAB_1800311af;
    }
    cVar4 = FUN_180002bf0(4);
    if (cVar4 == '\0') goto LAB_1800311af;
    GetLastError();
    uVar6 = FUN_180002910();
  }
  FUN_180002af0(uVar6,4,"[%s@%d] MultiByteToWideChar failed, sys error=%d","ToUnicode");
LAB_1800311af:
  if ((bVar3) && (lpWideCharStr != (LPWSTR)0x0)) {
    operator_delete__(lpWideCharStr);
  }
  param_1[3] = 7;
  param_1[2] = 0;
  *(undefined2 *)param_1 = 0;
  if (local_248 < 8) {
    if (local_250 + 1 != 0) {
      memmove(param_1,&local_260,(local_250 + 1) * 2);
    }
  }
  else {
    *param_1 = CONCAT62(uStack_25e,local_260);
  }
  param_1[2] = local_250;
  param_1[3] = local_248;
  return param_1;
}

