
undefined8 * FUN_18011d7c0(undefined8 *param_1)

{
  undefined8 uVar1;
  
  param_1[2] = 0;
  param_1[3] = 0;
  uVar1 = FUN_180079120(param_1 + 2);
  param_1[2] = uVar1;
  param_1[4] = 0;
  param_1[5] = 0;
  uVar1 = FUN_180079120(param_1 + 4);
  param_1[4] = uVar1;
  param_1[6] = 0;
  param_1[7] = 0;
  uVar1 = FUN_180079120(param_1 + 6);
  param_1[6] = uVar1;
  param_1[8] = 0;
  param_1[9] = 0;
  uVar1 = FUN_180079120(param_1 + 8);
  param_1[8] = uVar1;
  *param_1 = 0;
  param_1[1] = 0;
  return param_1;
}

