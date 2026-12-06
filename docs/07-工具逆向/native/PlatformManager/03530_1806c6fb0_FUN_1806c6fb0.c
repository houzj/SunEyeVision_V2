
undefined8 * FUN_1806c6fb0(undefined8 *param_1,undefined8 param_2,undefined8 param_3)

{
  longlong lVar1;
  undefined8 uVar2;
  
  lVar1 = func_0x000180745d1e(8);
  uVar2 = 0;
  if (lVar1 != 0) {
    uVar2 = FUN_1806e5540(lVar1);
  }
  *param_1 = uVar2;
  param_1[1] = param_2;
  param_1[2] = param_3;
  param_1[3] = 0;
  lVar1 = func_0x000180745d1e(0x228);
  uVar2 = 0;
  if (lVar1 != 0) {
    uVar2 = FUN_1806c7550(lVar1);
  }
  param_1[4] = uVar2;
  *(undefined2 *)(param_1 + 5) = 1;
  *(undefined1 *)((longlong)param_1 + 0x2a) = 0;
  param_1[6] = 0;
  param_1[7] = 0;
  uVar2 = FUN_1806de8e0(param_1 + 6);
  param_1[6] = uVar2;
  return param_1;
}

