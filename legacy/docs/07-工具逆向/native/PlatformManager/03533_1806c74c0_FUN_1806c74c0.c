
undefined1 * FUN_1806c74c0(undefined1 *param_1,longlong param_2)

{
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  FUN_180577f30(param_1,param_2,0,0xffffffffffffffff,0xfffffffffffffffe);
  *(undefined8 *)(param_1 + 0x38) = 0xf;
  *(undefined8 *)(param_1 + 0x30) = 0;
  param_1[0x20] = 0;
  FUN_180577f30(param_1 + 0x20,param_2 + 0x20,0,0xffffffffffffffff);
  *(undefined8 *)(param_1 + 0x40) = *(undefined8 *)(param_2 + 0x40);
  *(undefined8 *)(param_1 + 0x48) = *(undefined8 *)(param_2 + 0x48);
  return param_1;
}

