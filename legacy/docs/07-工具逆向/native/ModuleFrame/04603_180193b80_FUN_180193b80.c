
undefined4 *
FUN_180193b80(undefined4 *param_1,undefined4 param_2,undefined8 param_3,undefined4 param_4)

{
  *param_1 = param_2;
  *(undefined8 *)(param_1 + 2) = param_3;
  param_1[4] = param_4;
  *(undefined8 *)(param_1 + 0xc) = 0xf;
  *(undefined8 *)(param_1 + 10) = 0;
  *(undefined1 *)(param_1 + 6) = 0;
  return param_1;
}

