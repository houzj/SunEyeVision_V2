
undefined8 * FUN_1800769c0(undefined8 *param_1,undefined8 *param_2)

{
  *param_1 = *param_2;
  param_1[4] = 7;
  param_1[3] = 0;
  *(undefined2 *)(param_1 + 1) = 0;
  FUN_18003efa0(param_1 + 1,param_2 + 1,0,0xffffffffffffffff,0xfffffffffffffffe);
  FUN_180076c10(param_1 + 5,param_2 + 5);
  param_1[7] = param_2[7];
  return param_1;
}

