
undefined8 *
FUN_180039320(undefined8 *param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  *param_1 = YExcel::Record::vftable;
  *(undefined2 *)(param_1 + 1) = *(undefined2 *)(param_2 + 8);
  FUN_180030e60(param_1 + 2,param_2 + 0x10,param_3,param_4,0xfffffffffffffffe);
  param_1[5] = *(undefined8 *)(param_2 + 0x28);
  param_1[6] = *(undefined8 *)(param_2 + 0x30);
  FUN_1800321e0(param_1 + 7,param_2 + 0x38);
  return param_1;
}

