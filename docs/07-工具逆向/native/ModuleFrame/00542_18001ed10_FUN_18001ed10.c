
undefined1 * FUN_18001ed10(longlong param_1,undefined1 *param_2)

{
  *(undefined8 *)(param_2 + 0x18) = 0xf;
  *(undefined8 *)(param_2 + 0x10) = 0;
  *param_2 = 0;
  FUN_180006470(param_2,param_1 + 0x100,0,0xffffffffffffffff,0);
  return param_2;
}

