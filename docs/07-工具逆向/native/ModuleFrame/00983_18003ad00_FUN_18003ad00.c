
undefined8 * FUN_18003ad00(longlong param_1,longlong param_2,undefined8 *param_3)

{
  for (; param_1 != param_2; param_1 = param_1 + 0x70) {
    if (param_3 != (undefined8 *)0x0) {
      *param_3 = YExcel::Record::vftable;
      *(undefined2 *)(param_3 + 1) = *(undefined2 *)(param_1 + 8);
      FUN_180030e60(param_3 + 2,param_1 + 0x10);
      param_3[5] = *(undefined8 *)(param_1 + 0x28);
      param_3[6] = *(undefined8 *)(param_1 + 0x30);
      FUN_1800321e0(param_3 + 7,param_1 + 0x38);
      *param_3 = YExcel::Workbook::BoundSheet::vftable;
      *(undefined4 *)(param_3 + 10) = *(undefined4 *)(param_1 + 0x50);
      *(undefined1 *)((longlong)param_3 + 0x54) = *(undefined1 *)(param_1 + 0x54);
      *(undefined1 *)((longlong)param_3 + 0x55) = *(undefined1 *)(param_1 + 0x55);
      FUN_180026770(param_3 + 0xb,param_1 + 0x58);
    }
    param_3 = param_3 + 0xe;
  }
  return param_3;
}

