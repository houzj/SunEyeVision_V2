
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

HMODULE FUN_1800da620(undefined8 param_1)

{
  LPCWSTR lpModuleName;
  HMODULE pHVar1;
  undefined1 auStack_58 [32];
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  lpModuleName = (LPCWSTR)FUN_1800daac0(local_38,param_1,DAT_1802a66c4 == 1);
  if (7 < *(ulonglong *)(lpModuleName + 0xc)) {
    lpModuleName = *(LPCWSTR *)lpModuleName;
  }
  pHVar1 = GetModuleHandleW(lpModuleName);
  if (7 < local_20) {
    operator_delete(local_38[0]);
  }
  return pHVar1;
}

