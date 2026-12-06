
void FUN_180038370(longlong param_1,longlong param_2)

{
  undefined8 *puVar1;
  
  if (param_2 != 0) {
    puVar1 = (undefined8 *)(param_1 + 0x50);
    do {
      if (puVar1 + -10 != (undefined8 *)0x0) {
        puVar1[-10] = 0;
        puVar1[-9] = 0;
        puVar1[-8] = 0;
        puVar1[-7] = 0;
        puVar1[-6] = 0;
        puVar1[-5] = 0;
        puVar1[-2] = 0;
        puVar1[-1] = 0;
        *puVar1 = 0;
        puVar1[3] = 0;
        puVar1[4] = 0;
        puVar1[5] = 0;
        puVar1[-4] = YExcel::Worksheet::CellTable::RowBlock::DBCell::vftable;
        *(undefined4 *)(puVar1 + 6) = 0;
        puVar1[7] = 0;
        puVar1[8] = 0;
        puVar1[9] = 0;
        *(undefined2 *)(puVar1 + -3) = 0xd7;
        puVar1[1] = 4;
        puVar1[2] = 8;
      }
      puVar1 = puVar1 + 0x14;
      param_2 = param_2 + -1;
    } while (param_2 != 0);
  }
  return;
}

