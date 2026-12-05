
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18001a330(undefined8 *param_1,longlong *param_2)

{
  void *_Dst;
  longlong lVar1;
  undefined1 auStack_78 [32];
  longlong local_58 [4];
  undefined1 local_38 [16];
  undefined4 local_28;
  uint uStack_24;
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  _Dst = (void *)*param_2;
  local_58[0] = (longlong)param_1 + 0xc;
  local_28 = 0;
  local_58[1] = 1;
  local_58[2] = (ulonglong)uStack_24 << 0x20;
  lVar1 = FUN_18001cad0(local_38,*param_1,*(undefined4 *)(param_1 + 1),local_58);
  memmove(_Dst,local_38,lVar1 - (longlong)local_38);
  *param_2 = (lVar1 - (longlong)local_38) + (longlong)_Dst;
  return;
}

