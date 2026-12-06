
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1800daa40(undefined8 param_1)

{
  int iVar1;
  wchar_t *_Filename;
  undefined1 auStack_58 [32];
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  _Filename = (wchar_t *)FUN_1800daac0(local_38,param_1,DAT_1802a66c4 == 1);
  if (7 < *(ulonglong *)(_Filename + 0xc)) {
    _Filename = *(wchar_t **)_Filename;
  }
  iVar1 = _wremove(_Filename);
  if (7 < local_20) {
    operator_delete(local_38[0]);
  }
  return iVar1;
}

