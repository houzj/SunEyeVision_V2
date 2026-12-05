
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180018e70(undefined4 *param_1,longlong *param_2)

{
  void *_Dst;
  longlong lVar1;
  undefined1 auStack_68 [32];
  undefined4 *local_48;
  undefined8 uStack_40;
  longlong local_38;
  undefined4 *local_28;
  undefined8 uStack_20;
  undefined4 local_18;
  uint uStack_14;
  ulonglong local_10;
  
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  _Dst = (void *)*param_2;
  local_48 = param_1 + 2;
  uStack_20 = 1;
  local_18 = 0;
  uStack_40 = 1;
  local_38 = (ulonglong)uStack_14 << 0x20;
  local_28 = local_48;
  lVar1 = FUN_18001aef0(&local_28,*param_1,param_1[1],&local_48);
  memmove(_Dst,&local_28,lVar1 - (longlong)&local_28);
  *param_2 = (lVar1 - (longlong)&local_28) + (longlong)_Dst;
  return;
}

