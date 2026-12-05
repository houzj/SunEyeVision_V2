
void FUN_1800381b0(longlong param_1,longlong param_2)

{
  undefined8 *puVar1;
  
  if (param_2 != 0) {
    puVar1 = (undefined8 *)(param_1 + 0x80);
    do {
      if (puVar1 + -0x10 != (undefined8 *)0x0) {
        puVar1[-0xe] = 0;
        puVar1[-0xd] = 0;
        puVar1[-0xc] = 0;
        puVar1[-9] = 0;
        puVar1[-8] = 0;
        puVar1[-7] = 0;
        puVar1[-0x10] = YExcel::Workbook::Style::vftable;
        *(undefined4 *)(puVar1 + -6) = 0xff008000;
        puVar1[-5] = 0;
        puVar1[-4] = 0;
        puVar1[-3] = 0;
        puVar1[-2] = 0;
        puVar1[-1] = 0;
        *puVar1 = 0;
        *(undefined1 *)(puVar1 + 1) = 0xff;
        *(undefined2 *)((longlong)puVar1 + 10) = 0;
        *(undefined4 *)((longlong)puVar1 + 0xc) = 0;
        *(undefined2 *)(puVar1 + -0xf) = 0x293;
        puVar1[-0xb] = 2;
        puVar1[-10] = 6;
      }
      puVar1 = puVar1 + 0x12;
      param_2 = param_2 + -1;
    } while (param_2 != 0);
  }
  return;
}

