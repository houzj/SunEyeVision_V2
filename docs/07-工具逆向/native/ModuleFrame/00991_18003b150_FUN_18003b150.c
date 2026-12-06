
undefined4 * FUN_18003b150(undefined4 *param_1,undefined4 *param_2,undefined4 *param_3)

{
  for (; param_1 != param_2; param_1 = param_1 + 0x10) {
    if (param_3 != (undefined4 *)0x0) {
      *param_3 = *param_1;
      param_3[1] = param_1[1];
      *(undefined8 *)(param_3 + 2) = *(undefined8 *)(param_1 + 2);
      FUN_180030e60(param_3 + 4,param_1 + 4);
      FUN_180032590(param_3 + 10,param_1 + 10);
    }
    param_3 = param_3 + 0x10;
  }
  return param_3;
}

