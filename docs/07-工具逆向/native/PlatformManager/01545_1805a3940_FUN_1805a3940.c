
longlong FUN_1805a3940(void)

{
  longlong lVar1;
  undefined8 in_R9;
  
  lVar1 = FUN_1805a1c40();
  if (lVar1 + 0x10 != 0) {
    *(undefined8 *)(lVar1 + 0x38) = 0xf;
    *(undefined8 *)(lVar1 + 0x30) = 0;
    *(undefined1 *)(lVar1 + 0x20) = 0;
    *(undefined8 *)(lVar1 + 0x58) = 0xf;
    *(undefined8 *)(lVar1 + 0x50) = 0;
    *(undefined1 *)(lVar1 + 0x40) = 0;
    *(undefined8 *)(lVar1 + 0x78) = 0xf;
    *(undefined8 *)(lVar1 + 0x70) = 0;
    *(undefined1 *)(lVar1 + 0x60) = 0;
    FUN_180597450(lVar1 + 0x10,in_R9);
  }
  return lVar1;
}

