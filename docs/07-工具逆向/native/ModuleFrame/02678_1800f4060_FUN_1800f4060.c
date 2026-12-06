
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

HMODULE FUN_1800f4060(undefined8 param_1)

{
  LPCWSTR lpLibFileName;
  HMODULE pHVar1;
  undefined1 auStack_58 [32];
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  lpLibFileName = (LPCWSTR)FUN_1800daac0(local_38,param_1,DAT_1802a66c4 == 1);
  if (7 < *(ulonglong *)(lpLibFileName + 0xc)) {
    lpLibFileName = *(LPCWSTR *)lpLibFileName;
  }
  pHVar1 = LoadLibraryW(lpLibFileName);
  if (7 < local_20) {
    operator_delete(local_38[0]);
  }
  return pHVar1;
}

