
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801a7140(longlong param_1,undefined8 param_2)

{
  undefined8 *puVar1;
  bool bVar2;
  undefined1 auStack_38 [32];
  undefined8 local_18;
  ulonglong local_10;
  
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_38;
  bVar2 = *(uint *)(param_1 + 0x10) < 8;
  if (bVar2) {
    puVar1 = &local_18;
  }
  else {
    puVar1 = *(undefined8 **)(param_1 + 8);
  }
  *puVar1 = param_2;
  if (!bVar2) {
    *(longlong *)(param_1 + 8) = *(longlong *)(param_1 + 8) + 8;
    *(int *)(param_1 + 0x10) = *(int *)(param_1 + 0x10) + -8;
    return;
  }
  FUN_1801a71c0(param_1,&local_18,8);
  return;
}

