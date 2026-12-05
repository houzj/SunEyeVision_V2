
undefined8 *
FUN_180071910(undefined8 *param_1,undefined8 param_2,undefined8 *param_3,undefined8 param_4,
             undefined8 param_5)

{
  *param_1 = param_2;
  param_1[4] = 7;
  param_1[3] = 0;
  *(undefined2 *)(param_1 + 1) = 0;
  FUN_18003ee10(param_1 + 1,param_5,param_3,param_4,0,0xfffffffffffffffe);
  FUN_180076c10(param_1 + 5,param_4);
  param_1[7] = *param_3;
  return param_1;
}

