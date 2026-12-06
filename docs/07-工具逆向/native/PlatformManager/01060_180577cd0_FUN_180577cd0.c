
undefined1 * FUN_180577cd0(undefined1 *param_1,undefined8 param_2)

{
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  FUN_180577f30(param_1,param_2,0,0xffffffffffffffff);
  return param_1;
}

