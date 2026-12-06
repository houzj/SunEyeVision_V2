
undefined2 * FUN_1800c9220(undefined2 *param_1,longlong param_2)

{
  *(undefined8 *)(param_1 + 0xc) = 7;
  *(undefined8 *)(param_1 + 8) = 0;
  *param_1 = 0;
  FUN_18003efa0(param_1,param_2,0,0xffffffffffffffff,0xfffffffffffffffe);
  *(undefined8 *)(param_1 + 0x1c) = 7;
  *(undefined8 *)(param_1 + 0x18) = 0;
  param_1[0x10] = 0;
  FUN_18003efa0(param_1 + 0x10,param_2 + 0x20,0,0xffffffffffffffff);
  return param_1;
}

