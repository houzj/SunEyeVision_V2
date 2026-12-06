
undefined8 * FUN_18003ab90(longlong param_1,longlong param_2,undefined8 *param_3)

{
  for (; param_1 != param_2; param_1 = param_1 + 0x68) {
    if (param_3 != (undefined8 *)0x0) {
      *param_3 = YExcel::Record::vftable;
      *(undefined2 *)(param_3 + 1) = *(undefined2 *)(param_1 + 8);
      FUN_180030e60(param_3 + 2,param_1 + 0x10);
      param_3[5] = *(undefined8 *)(param_1 + 0x28);
      param_3[6] = *(undefined8 *)(param_1 + 0x30);
      FUN_1800321e0(param_3 + 7,param_1 + 0x38);
      *param_3 = YExcel::Workbook::XF::vftable;
      *(undefined2 *)(param_3 + 10) = *(undefined2 *)(param_1 + 0x50);
      *(undefined2 *)((longlong)param_3 + 0x52) = *(undefined2 *)(param_1 + 0x52);
      *(undefined2 *)((longlong)param_3 + 0x54) = *(undefined2 *)(param_1 + 0x54);
      *(undefined1 *)((longlong)param_3 + 0x56) = *(undefined1 *)(param_1 + 0x56);
      *(undefined1 *)((longlong)param_3 + 0x57) = *(undefined1 *)(param_1 + 0x57);
      *(undefined1 *)(param_3 + 0xb) = *(undefined1 *)(param_1 + 0x58);
      *(undefined1 *)((longlong)param_3 + 0x59) = *(undefined1 *)(param_1 + 0x59);
      *(undefined4 *)((longlong)param_3 + 0x5c) = *(undefined4 *)(param_1 + 0x5c);
      *(undefined4 *)(param_3 + 0xc) = *(undefined4 *)(param_1 + 0x60);
      *(undefined2 *)((longlong)param_3 + 100) = *(undefined2 *)(param_1 + 100);
    }
    param_3 = param_3 + 0xd;
  }
  return param_3;
}

