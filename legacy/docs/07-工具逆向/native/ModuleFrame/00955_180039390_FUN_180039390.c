
undefined8 *
FUN_180039390(undefined8 *param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  FUN_180039320();
  *param_1 = YExcel::Worksheet::CellTable::RowBlock::CellBlock::Formula::vftable;
  *(undefined2 *)(param_1 + 10) = *(undefined2 *)(param_2 + 0x50);
  *(undefined2 *)((longlong)param_1 + 0x52) = *(undefined2 *)(param_2 + 0x52);
  *(undefined2 *)((longlong)param_1 + 0x54) = *(undefined2 *)(param_2 + 0x54);
  *(undefined8 *)((longlong)param_1 + 0x56) = *(undefined8 *)(param_2 + 0x56);
  *(undefined2 *)((longlong)param_1 + 0x5e) = *(undefined2 *)(param_2 + 0x5e);
  *(undefined4 *)(param_1 + 0xc) = *(undefined4 *)(param_2 + 0x60);
  FUN_180030e60(param_1 + 0xd,param_2 + 0x68,param_3,param_4,uVar1);
  *(undefined2 *)(param_1 + 0x10) = *(undefined2 *)(param_2 + 0x80);
  FUN_180039320(param_1 + 0x11,param_2 + 0x88);
  param_1[0x11] = YExcel::Worksheet::CellTable::RowBlock::CellBlock::Formula::Array::vftable;
  *(undefined2 *)(param_1 + 0x1b) = *(undefined2 *)(param_2 + 0xd8);
  *(undefined2 *)((longlong)param_1 + 0xda) = *(undefined2 *)(param_2 + 0xda);
  *(undefined1 *)((longlong)param_1 + 0xdc) = *(undefined1 *)(param_2 + 0xdc);
  *(undefined1 *)((longlong)param_1 + 0xdd) = *(undefined1 *)(param_2 + 0xdd);
  *(undefined2 *)((longlong)param_1 + 0xde) = *(undefined2 *)(param_2 + 0xde);
  *(undefined4 *)(param_1 + 0x1c) = *(undefined4 *)(param_2 + 0xe0);
  FUN_180030e60(param_1 + 0x1d,param_2 + 0xe8);
  FUN_180039320(param_1 + 0x20,param_2 + 0x100);
  param_1[0x20] = YExcel::Worksheet::CellTable::RowBlock::CellBlock::Formula::ShrFmla::vftable;
  *(undefined2 *)(param_1 + 0x2a) = *(undefined2 *)(param_2 + 0x150);
  *(undefined2 *)((longlong)param_1 + 0x152) = *(undefined2 *)(param_2 + 0x152);
  *(undefined1 *)((longlong)param_1 + 0x154) = *(undefined1 *)(param_2 + 0x154);
  *(undefined1 *)((longlong)param_1 + 0x155) = *(undefined1 *)(param_2 + 0x155);
  *(undefined2 *)((longlong)param_1 + 0x156) = *(undefined2 *)(param_2 + 0x156);
  FUN_180030e60(param_1 + 0x2b,param_2 + 0x158);
  FUN_180039320(param_1 + 0x2e,param_2 + 0x170);
  param_1[0x2e] = YExcel::Worksheet::CellTable::RowBlock::CellBlock::Formula::ShrFmla1::vftable;
  *(undefined2 *)(param_1 + 0x38) = *(undefined2 *)(param_2 + 0x1c0);
  *(undefined2 *)((longlong)param_1 + 0x1c2) = *(undefined2 *)(param_2 + 0x1c2);
  *(undefined1 *)((longlong)param_1 + 0x1c4) = *(undefined1 *)(param_2 + 0x1c4);
  *(undefined1 *)((longlong)param_1 + 0x1c5) = *(undefined1 *)(param_2 + 0x1c5);
  *(undefined2 *)((longlong)param_1 + 0x1c6) = *(undefined2 *)(param_2 + 0x1c6);
  FUN_180030e60(param_1 + 0x39,param_2 + 0x1c8);
  FUN_180039320(param_1 + 0x3c,param_2 + 0x1e0);
  param_1[0x3c] = YExcel::Worksheet::CellTable::RowBlock::CellBlock::Formula::Table::vftable;
  *(undefined2 *)(param_1 + 0x46) = *(undefined2 *)(param_2 + 0x230);
  *(undefined2 *)((longlong)param_1 + 0x232) = *(undefined2 *)(param_2 + 0x232);
  *(undefined1 *)((longlong)param_1 + 0x234) = *(undefined1 *)(param_2 + 0x234);
  *(undefined1 *)((longlong)param_1 + 0x235) = *(undefined1 *)(param_2 + 0x235);
  *(undefined2 *)((longlong)param_1 + 0x236) = *(undefined2 *)(param_2 + 0x236);
  *(undefined2 *)(param_1 + 0x47) = *(undefined2 *)(param_2 + 0x238);
  *(undefined2 *)((longlong)param_1 + 0x23a) = *(undefined2 *)(param_2 + 0x23a);
  *(undefined2 *)((longlong)param_1 + 0x23c) = *(undefined2 *)(param_2 + 0x23c);
  *(undefined2 *)((longlong)param_1 + 0x23e) = *(undefined2 *)(param_2 + 0x23e);
  FUN_180039320(param_1 + 0x48,param_2 + 0x240);
  param_1[0x48] = YExcel::Worksheet::CellTable::RowBlock::CellBlock::Formula::String::vftable;
  FUN_180032590(param_1 + 0x52,param_2 + 0x290);
  return param_1;
}

