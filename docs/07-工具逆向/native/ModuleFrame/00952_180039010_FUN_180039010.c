
undefined2 *
FUN_180039010(undefined2 *param_1,undefined2 *param_2,undefined8 param_3,undefined8 param_4)

{
  *param_1 = *param_2;
  *(undefined1 *)(param_1 + 1) = *(undefined1 *)(param_2 + 1);
  FUN_180039320(param_1 + 4,param_2 + 4,param_3,param_4,0xfffffffffffffffe);
  *(undefined ***)(param_1 + 4) = YExcel::Worksheet::CellTable::RowBlock::CellBlock::Blank::vftable;
  param_1[0x2c] = param_2[0x2c];
  param_1[0x2d] = param_2[0x2d];
  param_1[0x2e] = param_2[0x2e];
  FUN_180039320(param_1 + 0x30,param_2 + 0x30);
  *(undefined ***)(param_1 + 0x30) =
       YExcel::Worksheet::CellTable::RowBlock::CellBlock::BoolErr::vftable;
  param_1[0x58] = param_2[0x58];
  param_1[0x59] = param_2[0x59];
  param_1[0x5a] = param_2[0x5a];
  *(undefined1 *)(param_1 + 0x5b) = *(undefined1 *)(param_2 + 0x5b);
  *(undefined1 *)((longlong)param_1 + 0xb7) = *(undefined1 *)((longlong)param_2 + 0xb7);
  FUN_180039320(param_1 + 0x5c,param_2 + 0x5c);
  *(undefined ***)(param_1 + 0x5c) =
       YExcel::Worksheet::CellTable::RowBlock::CellBlock::LabelSST::vftable;
  param_1[0x84] = param_2[0x84];
  param_1[0x85] = param_2[0x85];
  param_1[0x86] = param_2[0x86];
  *(undefined8 *)(param_1 + 0x88) = *(undefined8 *)(param_2 + 0x88);
  FUN_180039320(param_1 + 0x8c,param_2 + 0x8c);
  *(undefined ***)(param_1 + 0x8c) =
       YExcel::Worksheet::CellTable::RowBlock::CellBlock::MulBlank::vftable;
  param_1[0xb4] = param_2[0xb4];
  param_1[0xb5] = param_2[0xb5];
  FUN_180032590(param_1 + 0xb8,param_2 + 0xb8);
  param_1[0xc4] = param_2[0xc4];
  FUN_180039320(param_1 + 200,param_2 + 200);
  *(undefined ***)(param_1 + 200) =
       YExcel::Worksheet::CellTable::RowBlock::CellBlock::MulRK::vftable;
  param_1[0xf0] = param_2[0xf0];
  param_1[0xf1] = param_2[0xf1];
  FUN_1800395e0(param_1 + 0xf4,param_2 + 0xf4);
  param_1[0x100] = param_2[0x100];
  FUN_180039320(param_1 + 0x104,param_2 + 0x104);
  *(undefined ***)(param_1 + 0x104) =
       YExcel::Worksheet::CellTable::RowBlock::CellBlock::Number::vftable;
  param_1[300] = param_2[300];
  param_1[0x12d] = param_2[0x12d];
  param_1[0x12e] = param_2[0x12e];
  *(undefined8 *)(param_1 + 0x130) = *(undefined8 *)(param_2 + 0x130);
  *(undefined8 *)(param_1 + 0x134) = *(undefined8 *)(param_2 + 0x134);
  FUN_180039320(param_1 + 0x138,param_2 + 0x138);
  *(undefined ***)(param_1 + 0x138) = YExcel::Worksheet::CellTable::RowBlock::CellBlock::RK::vftable
  ;
  param_1[0x160] = param_2[0x160];
  param_1[0x161] = param_2[0x161];
  param_1[0x162] = param_2[0x162];
  *(undefined4 *)(param_1 + 0x164) = *(undefined4 *)(param_2 + 0x164);
  FUN_180039390(param_1 + 0x168,param_2 + 0x168);
  return param_1;
}

