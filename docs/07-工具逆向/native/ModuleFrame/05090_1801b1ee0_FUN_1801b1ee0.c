
undefined1 * FUN_1801b1ee0(undefined1 *param_1,undefined8 param_2,undefined4 *param_3)

{
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  FUN_180006470(param_1,param_2,0,0xffffffffffffffff,0);
  *(undefined4 *)(param_1 + 0x20) = *param_3;
  return param_1;
}

