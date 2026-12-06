
void FUN_180152a64(void)

{
  undefined4 uVar1;
  longlong lVar2;
  
  lVar2 = GetModuleHandleA(&UNK_180778420);
  if (lVar2 == 0) {
    uVar1 = GetLastError();
    FUN_180149034(uVar1,&UNK_1807c4e48);
  }
  lRam000000018085de68 = GetProcAddress(lVar2,&UNK_1807c4e30);
  if (lRam000000018085de68 == 0) {
    uVar1 = GetLastError();
    FUN_180149034(uVar1,&UNK_1807c4e20);
  }
  lRam000000018085de78 = GetProcAddress(lVar2,&UNK_1807c4e08);
  if (lRam000000018085de78 == 0) {
    uVar1 = GetLastError();
    FUN_180149034(uVar1,&UNK_1807c4e20);
  }
  lRam000000018085de70 = GetProcAddress(lVar2,&UNK_1807c4df0);
  if (lRam000000018085de70 == 0) {
    uVar1 = GetLastError();
    FUN_180149034(uVar1,&UNK_1807c4e20);
  }
  lRam000000018085de80 = GetProcAddress(lVar2,&UNK_1807c4dd8);
  if (lRam000000018085de80 == 0) {
    uVar1 = GetLastError();
    FUN_180149034(uVar1,&UNK_1807c4e20);
  }
  lRam000000018085de88 = GetProcAddress(lVar2,&UNK_1807c4db8);
  if (lRam000000018085de88 == 0) {
    uVar1 = GetLastError();
    FUN_180149034(uVar1,&UNK_1807c4e20);
  }
  lVar2 = GetModuleHandleA(&UNK_1807c4720);
  if (lVar2 == 0) {
    uVar1 = GetLastError();
    FUN_180149034(uVar1,&UNK_1807c4e48);
  }
  uRam000000018085de90 = GetProcAddress(lVar2,&UNK_1807c4868);
  uRam000000018085de98 = GetProcAddress(lVar2,&UNK_1807c4d90);
  uRam000000018085dea0 = GetProcAddress(lVar2,&UNK_1807c4d78);
  uRam000000018085dea8 = GetProcAddress(lVar2,&UNK_1807c4d68);
  uRam000000018085deb0 = GetProcAddress(lVar2,&UNK_1807c4d50);
  uRam000000018085deb8 = GetProcAddress(lVar2,&UNK_1807c4d38);
  uRam000000018085dec0 = GetProcAddress(lVar2,&UNK_1807c4d20);
  uRam000000018085dec8 = GetProcAddress(lVar2,&UNK_1807c4d08);
  uRam000000018085ded0 = GetProcAddress(lVar2,&UNK_1807c4ce8);
  uRam000000018085ded8 = GetProcAddress(lVar2,&UNK_1807c4cd0);
  uRam000000018085dee0 = GetProcAddress(lVar2,&UNK_1807c4cb8);
  uRam000000018085dee8 = GetProcAddress(lVar2,&UNK_1807c4c98);
  uRam000000018085def0 = GetProcAddress(lVar2,&UNK_1807c4c78);
  uRam000000018085def8 = GetProcAddress(lVar2,&UNK_1807c4c58);
  uRam000000018085df00 = GetProcAddress(lVar2,&UNK_1807c4c38);
  uRam000000018085df08 = GetProcAddress(lVar2,&UNK_1807c4c20);
  return;
}

