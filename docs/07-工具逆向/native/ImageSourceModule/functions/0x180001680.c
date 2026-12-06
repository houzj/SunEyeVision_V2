// rea decompile_all
// name: FUN_180001680
// address: 0x180001680
// body: available
// range: 0x180001680-0x1800017f7 inclusive
// range: 0x180001800-0x18000181c inclusive
// range: 0x18000182f-0x18000191c inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 * FUN_180001680(undefined8 param_1,undefined8 *param_2)

{
  char cVar1;
  bool bVar2;
  LPSTR pCVar3;
  int iVar4;
  LPCWSTR pWVar5;
  CHAR *lpMultiByteStr;
  ulonglong uVar6;
  LPSTR pCVar7;
  undefined1 auStackY_1b8 [32];
  ulonglong local_150 [2];
  longlong local_140;
  ulonglong local_138;
  CHAR local_128;
  undefined1 local_127 [255];
  ulonglong local_28;
  
  local_28 = DAT_18003c000 ^ (ulonglong)auStackY_1b8;
  if (param_2[2] == 0) {
    DAT_18003cef8 = 0xf;
    _DAT_18003cef0 = 0;
    DAT_18003cee0 = DAT_18003cee0 & 0xffffffffffffff00;
    FUN_180001aa0(&DAT_18003cee0,&DAT_18002d7f2,0);
  }
  else {
    local_138 = 0xf;
    local_140 = 0;
    local_150[0] = local_150[0] & 0xffffffffffffff00;
    FUN_180001aa0(local_150,&DAT_18002d7f2,0);
    local_128 = '\0';
    memset(local_127,0,0xff);
    bVar2 = false;
    pWVar5 = (LPCWSTR)FUN_180001c10(param_2);
    pCVar7 = (LPSTR)0xffffffffffffffff;
    iVar4 = WideCharToMultiByte(0xfde9,0,pWVar5,-1,(LPSTR)0x0,0,(LPCSTR)0x0,(LPBOOL)0x0);
    lpMultiByteStr = (LPSTR)0x0;
    if (0 < iVar4) {
      bVar2 = 0x100 < iVar4;
      if (bVar2) {
        lpMultiByteStr = operator_new__((longlong)iVar4);
      }
      else {
        lpMultiByteStr = &local_128;
      }
      pWVar5 = (LPCWSTR)FUN_180001c10(param_2);
      iVar4 = WideCharToMultiByte(0xfde9,0,pWVar5,-1,lpMultiByteStr,iVar4,(LPCSTR)0x0,(LPBOOL)0x0);
      if (0 < iVar4) {
        cVar1 = *lpMultiByteStr;
        pCVar3 = (LPSTR)0x0;
        while (cVar1 != '\0') {
          pCVar7 = pCVar7 + 1;
          pCVar3 = pCVar7;
          cVar1 = lpMultiByteStr[(longlong)pCVar7];
        }
        FUN_180001aa0(local_150,lpMultiByteStr,(ulonglong)pCVar3);
      }
    }
    if ((bVar2) && (lpMultiByteStr != (LPSTR)0x0)) {
      operator_delete__(lpMultiByteStr);
    }
    DAT_18003cef8 = 0xf;
    _DAT_18003cef0 = 0;
    DAT_18003cee0 = DAT_18003cee0 & 0xffffffffffffff00;
    uVar6 = local_138;
    if (local_138 < 0x10) {
      if (local_140 + 1U != 0) {
        memmove(&DAT_18003cee0,local_150,local_140 + 1U);
        uVar6 = local_138;
      }
    }
    else {
      DAT_18003cee0 = local_150[0];
      local_150[0] = 0;
    }
    _DAT_18003cef0 = local_140;
    local_138 = 0xf;
    local_140 = 0;
    local_150[0] = local_150[0] & 0xffffffffffffff00;
    DAT_18003cef8 = uVar6;
  }
  if (7 < (ulonglong)param_2[3]) {
    operator_delete((void *)*param_2);
  }
  param_2[3] = 7;
  param_2[2] = 0;
  *(undefined2 *)param_2 = 0;
  return &DAT_18003cee0;
}

