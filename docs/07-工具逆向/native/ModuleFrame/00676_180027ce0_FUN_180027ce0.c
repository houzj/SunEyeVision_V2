
undefined8 * FUN_180027ce0(undefined8 *param_1)

{
  param_1[2] = 0;
  param_1[3] = 0;
  param_1[4] = 0;
  param_1[7] = 0;
  param_1[8] = 0;
  param_1[9] = 0;
  *param_1 = YExcel::Workbook::Font::vftable;
  *(undefined4 *)(param_1 + 10) = 200;
  *(undefined8 *)((longlong)param_1 + 0x54) = 0x1907fff;
  *(undefined2 *)((longlong)param_1 + 0x5c) = 0;
  param_1[0xc] = 0;
  param_1[0xd] = 0;
  *(undefined2 *)(param_1 + 1) = 0x31;
  param_1[5] = 0xe;
  param_1[6] = 0x12;
  FUN_180026930();
  *(undefined1 *)(param_1 + 0xe) = 1;
  return param_1;
}

