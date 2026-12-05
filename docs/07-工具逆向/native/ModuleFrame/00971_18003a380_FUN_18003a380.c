
undefined8 *
FUN_18003a380(undefined8 *param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  FUN_180039320();
  *param_1 = YExcel::Workbook::Style::vftable;
  *(undefined2 *)(param_1 + 10) = *(undefined2 *)(param_2 + 0x50);
  *(undefined1 *)((longlong)param_1 + 0x52) = *(undefined1 *)(param_2 + 0x52);
  *(undefined1 *)((longlong)param_1 + 0x53) = *(undefined1 *)(param_2 + 0x53);
  FUN_180032590(param_1 + 0xb,param_2 + 0x58,param_3,param_4,uVar1);
  FUN_180030e60(param_1 + 0xe,param_2 + 0x70);
  *(undefined1 *)(param_1 + 0x11) = *(undefined1 *)(param_2 + 0x88);
  *(undefined2 *)((longlong)param_1 + 0x8a) = *(undefined2 *)(param_2 + 0x8a);
  *(undefined4 *)((longlong)param_1 + 0x8c) = *(undefined4 *)(param_2 + 0x8c);
  return param_1;
}

