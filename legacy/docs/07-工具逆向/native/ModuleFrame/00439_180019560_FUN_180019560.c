
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180019560(undefined8 *param_1,longlong *param_2)

{
  void *_Dst;
  longlong lVar1;
  undefined1 auStack_58 [32];
  undefined1 local_38 [32];
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  _Dst = (void *)*param_2;
  lVar1 = FUN_18001c3b0(local_38,*param_1,*(undefined4 *)(param_1 + 1),0);
  memmove(_Dst,local_38,lVar1 - (longlong)local_38);
  *param_2 = (lVar1 - (longlong)local_38) + (longlong)_Dst;
  return;
}

