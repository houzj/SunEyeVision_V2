
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801d1c40(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  char cVar1;
  undefined8 uVar2;
  undefined1 auStack_88 [32];
  undefined8 local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  undefined8 local_50;
  ulonglong local_48;
  void *local_40 [3];
  ulonglong local_28;
  ulonglong local_20;
  
  local_68 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  if (*(int *)(param_1 + 0x28) == 3) {
    cVar1 = FUN_1801d8790(param_1 + 0x30,param_3,param_2);
    if (cVar1 != '\0') {
      FUN_1801d8080(param_1 + 0x28);
      return 1;
    }
    uVar2 = FUN_18016e4c0(local_40,"Integer out of range (",param_1 + 0x30);
    uVar2 = FUN_18001f730(&local_60,uVar2,&DAT_18020ca90);
    FUN_1801d4640(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar2);
    if (0xf < local_48) {
      operator_delete((void *)CONCAT71(uStack_5f,local_60));
    }
    local_48 = 0xf;
    local_50 = 0;
    local_60 = 0;
    if (0xf < local_28) {
      operator_delete(local_40[0]);
      return 0;
    }
  }
  else {
    uVar2 = FUN_18016e4c0(&local_60,"Expected integer, got: ",param_1 + 0x30);
    FUN_1801d4640(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar2);
    if (0xf < local_48) {
      operator_delete((void *)CONCAT71(uStack_5f,local_60));
    }
  }
  return 0;
}

