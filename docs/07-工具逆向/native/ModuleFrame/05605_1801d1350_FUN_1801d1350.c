
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801d1350(longlong param_1,longlong param_2)

{
  undefined8 uVar1;
  undefined1 auStack_58 [32];
  undefined8 local_38;
  void *local_30 [3];
  ulonglong local_18;
  ulonglong local_10;
  
  local_38 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  if ((*(int *)(param_1 + 0x28) == 2) ||
     (((*(char *)(param_1 + 0xf7) != '\0' || (*(char *)(param_1 + 0xf5) != '\0')) &&
      (*(int *)(param_1 + 0x28) == 3)))) {
    if (param_2 != param_1 + 0x30) {
      FUN_180006470(param_2,param_1 + 0x30,0,0xffffffffffffffff);
    }
    FUN_1801d8080(param_1 + 0x28);
    uVar1 = 1;
  }
  else {
    uVar1 = FUN_18016e4c0(local_30,"Expected identifier, got: ",param_1 + 0x30);
    FUN_1801d4640(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar1);
    if (0xf < local_18) {
      operator_delete(local_30[0]);
    }
    uVar1 = 0;
  }
  return uVar1;
}

