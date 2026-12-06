
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18014d300(undefined8 *param_1,longlong *param_2)

{
  void *_Dst;
  size_t _Size;
  longlong lVar1;
  undefined1 auStack_a8 [32];
  longlong local_88 [6];
  undefined4 local_58;
  uint uStack_54;
  undefined1 local_50 [56];
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  _Dst = (void *)*param_2;
  local_88[0] = (longlong)param_1 + 0xc;
  local_58 = 0;
  local_88[1] = 1;
  local_88[2] = (ulonglong)uStack_54 << 0x20;
  lVar1 = FUN_18014f8a0(local_50,*param_1,*(undefined4 *)(param_1 + 1),local_88);
  _Size = (lVar1 - (longlong)local_50 >> 1) * 2;
  memmove(_Dst,local_50,_Size);
  *param_2 = (longlong)(_Size + (longlong)_Dst);
  return;
}

