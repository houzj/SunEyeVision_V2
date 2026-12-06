
undefined1 * FUN_18011d4a0(undefined1 *param_1,longlong param_2)

{
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  FUN_180006470(param_1,param_2,0,0xffffffffffffffff,0xfffffffffffffffe);
  *(undefined8 *)(param_1 + 0x38) = 0xf;
  *(undefined8 *)(param_1 + 0x30) = 0;
  param_1[0x20] = 0;
  FUN_180006470(param_1 + 0x20,param_2 + 0x20,0,0xffffffffffffffff);
  *(undefined8 *)(param_1 + 0x58) = 0xf;
  *(undefined8 *)(param_1 + 0x50) = 0;
  param_1[0x40] = 0;
  FUN_180006470(param_1 + 0x40,param_2 + 0x40,0,0xffffffffffffffff);
  return param_1;
}

