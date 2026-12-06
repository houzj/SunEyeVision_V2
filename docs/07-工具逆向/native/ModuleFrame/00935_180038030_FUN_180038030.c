
void FUN_180038030(longlong param_1,longlong param_2)

{
  undefined8 *puVar1;
  
  if (param_2 != 0) {
    puVar1 = (undefined8 *)(param_1 + 0x20);
    do {
      if (puVar1 + -4 != (undefined8 *)0x0) {
        puVar1[-2] = 0;
        puVar1[-1] = 0;
        *puVar1 = 0;
        puVar1[3] = 0;
        puVar1[4] = 0;
        puVar1[5] = 0;
        puVar1[-4] = YExcel::Workbook::XF::vftable;
        *(undefined4 *)(puVar1 + 6) = 0;
        *(undefined4 *)((longlong)puVar1 + 0x34) = 0x20fff5;
        *(undefined2 *)(puVar1 + 7) = 0;
        *(undefined8 *)((longlong)puVar1 + 0x3c) = 0;
        *(undefined2 *)((longlong)puVar1 + 0x44) = 0x20c0;
        *(undefined2 *)(puVar1 + -3) = 0xe0;
        puVar1[1] = 0x14;
        puVar1[2] = 0x18;
      }
      puVar1 = puVar1 + 0xd;
      param_2 = param_2 + -1;
    } while (param_2 != 0);
  }
  return;
}

