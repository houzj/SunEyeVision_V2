
undefined8 * FUN_180174cd0(undefined8 *param_1,undefined8 param_2,undefined8 param_3)

{
  void *pvVar1;
  undefined8 uVar2;
  
  pvVar1 = operator_new(8);
  uVar2 = 0;
  if (pvVar1 != (void *)0x0) {
    uVar2 = FUN_180193bb0(pvVar1);
  }
  *param_1 = uVar2;
  param_1[1] = param_2;
  param_1[2] = param_3;
  param_1[3] = 0;
  pvVar1 = operator_new(0x228);
  uVar2 = 0;
  if (pvVar1 != (void *)0x0) {
    uVar2 = FUN_180175270(pvVar1);
  }
  param_1[4] = uVar2;
  *(undefined2 *)(param_1 + 5) = 1;
  *(undefined1 *)((longlong)param_1 + 0x2a) = 0;
  param_1[6] = 0;
  param_1[7] = 0;
  uVar2 = FUN_180020380(param_1 + 6);
  param_1[6] = uVar2;
  return param_1;
}

