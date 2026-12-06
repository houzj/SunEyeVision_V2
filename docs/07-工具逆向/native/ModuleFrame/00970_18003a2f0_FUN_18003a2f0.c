
undefined8 *
FUN_18003a2f0(undefined8 *param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  FUN_180039320();
  *param_1 = YExcel::Workbook::Font::vftable;
  *(undefined2 *)(param_1 + 10) = *(undefined2 *)(param_2 + 0x50);
  *(undefined2 *)((longlong)param_1 + 0x52) = *(undefined2 *)(param_2 + 0x52);
  *(undefined2 *)((longlong)param_1 + 0x54) = *(undefined2 *)(param_2 + 0x54);
  *(undefined2 *)((longlong)param_1 + 0x56) = *(undefined2 *)(param_2 + 0x56);
  *(undefined2 *)(param_1 + 0xb) = *(undefined2 *)(param_2 + 0x58);
  *(undefined1 *)((longlong)param_1 + 0x5a) = *(undefined1 *)(param_2 + 0x5a);
  *(undefined1 *)((longlong)param_1 + 0x5b) = *(undefined1 *)(param_2 + 0x5b);
  *(undefined1 *)((longlong)param_1 + 0x5c) = *(undefined1 *)(param_2 + 0x5c);
  *(undefined1 *)((longlong)param_1 + 0x5d) = *(undefined1 *)(param_2 + 0x5d);
  FUN_180026770(param_1 + 0xc,param_2 + 0x60,param_3,param_4,uVar1);
  return param_1;
}

