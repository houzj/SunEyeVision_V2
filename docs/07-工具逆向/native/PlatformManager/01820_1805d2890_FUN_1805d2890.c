
longlong FUN_1805d2890(void)

{
  longlong lVar1;
  undefined8 in_R9;
  
  lVar1 = FUN_1805befe0();
  if (lVar1 + 0x10 != 0) {
    *(undefined8 *)(lVar1 + 0x40) = 0xf;
    *(undefined8 *)(lVar1 + 0x38) = 0;
    *(undefined1 *)(lVar1 + 0x28) = 0;
    *(undefined8 *)(lVar1 + 0x60) = 0xf;
    *(undefined8 *)(lVar1 + 0x58) = 0;
    *(undefined1 *)(lVar1 + 0x48) = 0;
    FUN_1805c2570(lVar1 + 0x10,in_R9);
  }
  return lVar1;
}

