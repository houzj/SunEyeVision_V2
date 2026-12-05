
undefined8 * FUN_1800e5090(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3)

{
  undefined8 uVar1;
  
  *param_1 = 0;
  param_1[1] = 0;
  uVar1 = FUN_180079120();
  *param_1 = uVar1;
  *param_1 = *param_2;
  *param_2 = uVar1;
  uVar1 = param_1[1];
  param_1[1] = param_2[1];
  param_2[1] = uVar1;
  param_1[2] = 0;
  param_1[3] = 0;
  uVar1 = FUN_180079120(param_1 + 2);
  param_1[2] = uVar1;
  param_1[2] = *param_3;
  *param_3 = uVar1;
  uVar1 = param_1[3];
  param_1[3] = param_3[1];
  param_3[1] = uVar1;
  return param_1;
}

