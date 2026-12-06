
undefined8 *
FUN_180029a00(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  param_1[2] = 0;
  param_1[3] = 0;
  param_1[4] = 0;
  param_1[7] = 0;
  param_1[8] = 0;
  param_1[9] = 0;
  *param_1 = YExcel::Worksheet::Index::vftable;
  *(undefined4 *)(param_1 + 10) = 0;
  param_1[0xb] = 0;
  param_1[0xc] = 0;
  *(undefined4 *)(param_1 + 0xd) = 0;
  param_1[0xe] = 0;
  param_1[0xf] = 0;
  param_1[0x10] = 0;
  *(undefined2 *)(param_1 + 1) = 0x20b;
  param_1[5] = 0x10;
  param_1[6] = 0x14;
  FUN_1800323a0(param_1 + 0xe,1,param_3,param_4,0xfffffffffffffffe);
  return param_1;
}

