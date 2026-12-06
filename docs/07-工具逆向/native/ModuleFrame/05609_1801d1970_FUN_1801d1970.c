
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801d1970(longlong param_1,undefined8 *param_2)

{
  int iVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  undefined1 auStack_58 [32];
  undefined8 local_38;
  void *local_30 [3];
  ulonglong local_18;
  ulonglong local_10;
  
  local_38 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  if (*(int *)(param_1 + 0x28) == 5) {
    param_2[2] = 0;
    puVar3 = param_2;
    if (0xf < (ulonglong)param_2[3]) {
      puVar3 = (undefined8 *)*param_2;
    }
    *(undefined1 *)puVar3 = 0;
    iVar1 = *(int *)(param_1 + 0x28);
    while (iVar1 == 5) {
      FUN_1801d8860(param_1 + 0x30,param_2);
      FUN_1801d8080(param_1 + 0x28);
      iVar1 = *(int *)(param_1 + 0x28);
    }
    uVar2 = 1;
  }
  else {
    uVar2 = FUN_18016e4c0(local_30,"Expected string, got: ",param_1 + 0x30);
    FUN_1801d4640(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar2);
    if (0xf < local_18) {
      operator_delete(local_30[0]);
    }
    uVar2 = 0;
  }
  return uVar2;
}

