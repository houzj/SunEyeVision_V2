
undefined8 *
FUN_180070bd0(undefined8 *param_1,undefined8 param_2,undefined8 *param_3,undefined4 *param_4,
             undefined8 param_5)

{
  *param_1 = param_2;
  param_1[3] = 0;
  param_1[4] = 7;
  *(undefined2 *)(param_1 + 1) = 0;
  FUN_18003ee10(param_1 + 1,param_5);
  *(undefined4 *)(param_1 + 5) = *param_4;
  param_1[6] = *param_3;
  return param_1;
}

