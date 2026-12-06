
undefined8 * FUN_18071a930(undefined8 *param_1)

{
  longlong lVar1;
  undefined8 uVar2;
  
  *param_1 = &UNK_18076f968;
  uVar2 = 0;
  param_1[1] = 0;
  *(undefined1 *)(param_1 + 2) = 0;
  lVar1 = func_0x000180745d1e(0x40);
  if (lVar1 != 0) {
    uVar2 = FUN_18071a9a0(lVar1);
  }
  param_1[3] = uVar2;
  FUN_1806e5540(param_1 + 4);
  return param_1;
}

