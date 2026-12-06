
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801038f0(longlong param_1,undefined4 param_2)

{
  longlong lVar1;
  void *_Dst;
  longlong lVar2;
  undefined1 auStack_108 [32];
  char local_e8 [208];
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  FUN_180101f50(local_e8,200,&DAT_18021dae4,param_2);
  if ((*(uint *)(param_1 + 0x20) & 0x200) != 0) {
    operator_delete__(*(void **)(param_1 + 0x28));
  }
  *(undefined4 *)(param_1 + 0x20) = 0;
  *(undefined8 *)(param_1 + 0x28) = 0;
  *(undefined8 *)(param_1 + 0x30) = 0;
  lVar1 = -1;
  do {
    lVar2 = lVar1;
    lVar1 = lVar2 + 1;
  } while (local_e8[lVar2 + 1] != '\0');
  _Dst = operator_new(lVar2 + 2);
  *(void **)(param_1 + 0x28) = _Dst;
  memcpy(_Dst,local_e8,lVar2 + 2);
  *(undefined4 *)(param_1 + 0x20) = 0x200;
  *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x28) + lVar2 + 1;
  return;
}

