
undefined8 * FUN_180029680(undefined8 *param_1)

{
  param_1[2] = 0;
  param_1[3] = 0;
  param_1[4] = 0;
  param_1[7] = 0;
  param_1[8] = 0;
  param_1[9] = 0;
  *param_1 = YExcel::BOF::vftable;
  *(undefined2 *)(param_1 + 1) = 0x809;
  param_1[5] = 0x10;
  param_1[6] = 0x14;
  FUN_180029a00(param_1 + 0xc);
  param_1[0x1f] = 0;
  param_1[0x20] = 0;
  param_1[0x21] = 0;
  param_1[0x24] = 0;
  param_1[0x25] = 0;
  param_1[0x26] = 0;
  param_1[0x1d] = YExcel::Worksheet::Dimensions::vftable;
  param_1[0x27] = 0;
  param_1[0x28] = 0;
  *(undefined4 *)(param_1 + 0x29) = 0;
  *(undefined2 *)((longlong)param_1 + 0x14c) = 0;
  *(undefined2 *)(param_1 + 0x1e) = 0x200;
  param_1[0x22] = 0xe;
  param_1[0x23] = 0x12;
  param_1[0x2a] = 0;
  param_1[0x2b] = 0;
  param_1[0x2c] = 0;
  param_1[0x2f] = 0;
  param_1[0x30] = 0;
  param_1[0x31] = 0;
  param_1[0x34] = 0;
  param_1[0x35] = 0;
  param_1[0x36] = 0;
  param_1[0x2d] = YExcel::Worksheet::Window2::vftable;
  *(undefined4 *)(param_1 + 0x37) = 0x6b6;
  *(undefined8 *)((longlong)param_1 + 0x1bc) = 0x400000;
  *(undefined2 *)((longlong)param_1 + 0x1c4) = 0;
  *(undefined4 *)(param_1 + 0x39) = 0;
  *(undefined2 *)(param_1 + 0x2e) = 0x23e;
  param_1[0x32] = 0x12;
  param_1[0x33] = 0x16;
  param_1[0x3c] = 0;
  param_1[0x3d] = 0;
  param_1[0x3e] = 0;
  param_1[0x41] = 0;
  param_1[0x42] = 0;
  param_1[0x43] = 0;
  param_1[0x3a] = YExcel::YEOF::vftable;
  *(undefined2 *)(param_1 + 0x3b) = 10;
  param_1[0x3f] = 0;
  param_1[0x40] = 4;
  *(undefined4 *)(param_1 + 10) = 0x100600;
  *(undefined4 *)((longlong)param_1 + 0x54) = 0x7cd19a0;
  *(undefined4 *)(param_1 + 0xb) = 0xc0c9;
  *(undefined4 *)((longlong)param_1 + 0x5c) = 0x306;
  return param_1;
}

