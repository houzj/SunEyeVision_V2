
undefined8 * FUN_180029240(undefined8 *param_1)

{
  param_1[2] = 0;
  param_1[3] = 0;
  param_1[4] = 0;
  param_1[5] = 0;
  param_1[6] = 4;
  param_1[7] = 0;
  param_1[8] = 0;
  param_1[9] = 0;
  *param_1 = YExcel::Workbook::ExtSST::vftable;
  *(undefined2 *)(param_1 + 10) = 0;
  FUN_180031d90(param_1 + 0xb);
  FUN_180032d00(param_1 + 0xe);
  FUN_180032d00(param_1 + 0x11);
  *(undefined2 *)(param_1 + 1) = 0xff;
  param_1[5] = 2;
  param_1[6] = 6;
  return param_1;
}

