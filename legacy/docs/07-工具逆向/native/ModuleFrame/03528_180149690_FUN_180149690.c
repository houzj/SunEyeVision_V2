
undefined2 * FUN_180149690(undefined2 *param_1,undefined8 param_2,undefined8 param_3)

{
  *(undefined8 *)(param_1 + 0xc) = 7;
  *(undefined8 *)(param_1 + 8) = 0;
  *param_1 = 0;
  FUN_18003ee10(param_1,param_3);
  *(undefined8 *)(param_1 + 0x1c) = 7;
  *(undefined8 *)(param_1 + 0x18) = 0;
  param_1[0x10] = 0;
  FUN_18003ee10(param_1 + 0x10,param_2);
  return param_1;
}

