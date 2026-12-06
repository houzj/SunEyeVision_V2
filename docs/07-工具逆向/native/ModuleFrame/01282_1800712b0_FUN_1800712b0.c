
undefined8 *
FUN_1800712b0(undefined8 *param_1,undefined8 param_2,undefined8 *param_3,undefined8 param_4)

{
  *param_1 = FUN_18004de50;
  param_1[3] = 0;
  param_1[4] = 7;
  *(undefined2 *)(param_1 + 1) = 0;
  FUN_18003efa0(param_1 + 1,param_4,0,0xffffffffffffffff,0);
  param_1[5] = *param_3;
  return param_1;
}

