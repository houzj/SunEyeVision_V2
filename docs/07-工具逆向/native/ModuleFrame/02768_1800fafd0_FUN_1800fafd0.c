
longlong FUN_1800fafd0(void)

{
  undefined1 *puVar1;
  longlong lVar2;
  undefined8 in_R9;
  
  lVar2 = FUN_180091a10();
  puVar1 = (undefined1 *)(lVar2 + 0x10);
  if (puVar1 != (undefined1 *)0x0) {
    *(undefined8 *)(lVar2 + 0x28) = 0xf;
    *(undefined8 *)(lVar2 + 0x20) = 0;
    *puVar1 = 0;
    FUN_18001f540(puVar1,in_R9);
  }
  return lVar2;
}

