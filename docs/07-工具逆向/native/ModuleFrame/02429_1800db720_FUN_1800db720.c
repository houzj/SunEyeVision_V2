
void FUN_1800db720(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  undefined8 *local_48 [2];
  void *local_38;
  undefined8 uStack_30;
  undefined8 local_28;
  
  uVar3 = 0xfffffffffffffffe;
  if (*(char *)(param_1 + 0x68) != '\0') {
    if ((DAT_1802b3fd8 & 1) == 0) {
      DAT_1802b3fd8 = DAT_1802b3fd8 | 1;
      FUN_1800c2e00();
      atexit((_func_5014 *)&LAB_180203390);
    }
    FUN_1800c4e60(&DAT_1802b3fe0,local_48);
    puVar2 = local_48[0];
    for (puVar1 = (undefined8 *)*local_48[0]; puVar1 != puVar2; puVar1 = (undefined8 *)*puVar1) {
      FUN_1800db800(param_1,puVar1 + 2,puVar1 + 6,param_4,uVar3);
    }
    if (local_38 != (void *)0x0) {
      operator_delete(local_38);
      local_38 = (void *)0x0;
      uStack_30 = 0;
      local_28 = 0;
    }
    FUN_1800c5e00(local_48);
    operator_delete(local_48[0]);
  }
  return;
}

