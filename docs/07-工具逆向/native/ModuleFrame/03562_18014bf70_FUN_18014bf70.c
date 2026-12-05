
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18014bf70(undefined4 *param_1,longlong *param_2)

{
  void *_Dst;
  size_t _Size;
  longlong lVar1;
  undefined1 auStack_78 [32];
  undefined4 *local_58;
  undefined8 uStack_50;
  longlong local_48;
  undefined1 local_38 [16];
  undefined4 local_28;
  uint uStack_24;
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  _Dst = (void *)*param_2;
  local_58 = param_1 + 2;
  local_28 = 0;
  uStack_50 = 1;
  local_48 = (ulonglong)uStack_24 << 0x20;
  lVar1 = FUN_18014e110(local_38,*param_1,param_1[1],&local_58);
  _Size = (lVar1 - (longlong)local_38 >> 1) * 2;
  memmove(_Dst,local_38,_Size);
  *param_2 = (longlong)(_Size + (longlong)_Dst);
  return;
}

