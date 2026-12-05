
undefined2 *
FUN_18003ee80(undefined8 param_1,undefined2 *param_2,undefined8 param_3,undefined8 param_4)

{
  *(undefined8 *)(param_2 + 0xc) = 7;
  *(undefined8 *)(param_2 + 8) = 0;
  *param_2 = 0;
  FUN_18003efa0(param_2,param_1,param_3,param_4,0);
  return param_2;
}

