
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801d9970(undefined8 param_1,char *param_2,undefined8 param_3)

{
  int iVar1;
  int iVar2;
  char *_Dest;
  undefined1 auStack_468 [32];
  va_list local_448 [2];
  char local_438 [1024];
  ulonglong local_38;
  
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_468;
  _vacopy(local_448,param_3);
  iVar1 = _vsnprintf(local_438,0x400,param_2,local_448[0]);
  local_448[0] = (va_list)0x0;
  if (iVar1 < 0x400) {
    if (-1 < iVar1) {
      FUN_18001f5e0(param_1,local_438,(longlong)iVar1);
      return;
    }
    _vacopy(local_448,param_3);
    iVar1 = _vsnprintf((char *)0x0,0,param_2,local_448[0]);
    if (iVar1 < 0) {
      return;
    }
  }
  local_448[0] = (va_list)0x0;
  iVar1 = iVar1 + 1;
  _Dest = operator_new((longlong)iVar1);
  _vacopy(local_448,param_3);
  iVar2 = _vsnprintf(_Dest,(longlong)iVar1,param_2,local_448[0]);
  local_448[0] = (va_list)0x0;
  if ((-1 < iVar2) && (iVar2 < iVar1)) {
    FUN_18001f5e0(param_1,_Dest,(longlong)iVar2);
  }
  operator_delete__(_Dest);
  return;
}

