
longlong FUN_180072870(void)

{
  longlong lVar1;
  undefined4 *in_R9;
  
  lVar1 = FUN_180070420();
  if ((undefined4 *)(lVar1 + 0x10) != (undefined4 *)0x0) {
    *(undefined4 *)(lVar1 + 0x10) = *in_R9;
    *(undefined8 *)(lVar1 + 0x30) = 0xf;
    *(undefined8 *)(lVar1 + 0x28) = 0;
    *(undefined1 *)(lVar1 + 0x18) = 0;
    FUN_18001f540((undefined1 *)(lVar1 + 0x18),in_R9 + 2);
  }
  return lVar1;
}

