
longlong FUN_180039290(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  FUN_180039640();
  FUN_1800396c0(param_1 + 0x18,param_2 + 0x18,param_3,param_4,uVar1);
  FUN_180039320((undefined8 *)(param_1 + 0x30),param_2 + 0x30);
  *(undefined8 *)(param_1 + 0x30) = YExcel::Worksheet::CellTable::RowBlock::DBCell::vftable;
  *(undefined4 *)(param_1 + 0x80) = *(undefined4 *)(param_2 + 0x80);
  FUN_180032590(param_1 + 0x88,param_2 + 0x88);
  return param_1;
}

