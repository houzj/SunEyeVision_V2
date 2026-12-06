
undefined4 * FUN_1800e2c90(undefined4 *param_1,undefined4 *param_2,undefined8 param_3)

{
  *param_1 = *param_2;
  *(undefined8 *)(param_1 + 8) = 0xf;
  *(undefined8 *)(param_1 + 6) = 0;
  *(undefined1 *)(param_1 + 2) = 0;
  FUN_180006470(param_1 + 2,param_3,0,0xffffffffffffffff,0);
  return param_1;
}

