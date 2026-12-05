
undefined4 * FUN_18011bcd0(undefined4 *param_1,undefined4 *param_2,undefined8 *param_3)

{
  undefined8 uVar1;
  
  *param_1 = *param_2;
  *(undefined8 *)(param_1 + 2) = 0;
  *(undefined8 *)(param_1 + 4) = 0;
  uVar1 = FUN_180079120(param_1 + 2);
  *(undefined8 *)(param_1 + 2) = uVar1;
  *(undefined8 *)(param_1 + 2) = *param_3;
  *param_3 = uVar1;
  uVar1 = *(undefined8 *)(param_1 + 4);
  *(undefined8 *)(param_1 + 4) = param_3[1];
  param_3[1] = uVar1;
  return param_1;
}

