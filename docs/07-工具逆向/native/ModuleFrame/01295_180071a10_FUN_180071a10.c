
undefined8 * FUN_180071a10(undefined8 *param_1,undefined8 *param_2,undefined4 *param_3)

{
  undefined8 uVar1;
  
  *param_1 = 0;
  param_1[1] = 0;
  if (param_1 != param_2) {
    param_1[1] = param_2[1];
    param_2[1] = 0;
    uVar1 = *param_1;
    *param_1 = *param_2;
    *param_2 = uVar1;
  }
  *(undefined4 *)(param_1 + 2) = *param_3;
  return param_1;
}

