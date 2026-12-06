
longlong FUN_180072e60(void)

{
  undefined4 *puVar1;
  longlong lVar2;
  undefined4 *in_R9;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  lVar2 = FUN_180070420();
  puVar1 = (undefined4 *)(lVar2 + 0x10);
  if (puVar1 != (undefined4 *)0x0) {
    *puVar1 = *in_R9;
    *(undefined4 *)(lVar2 + 0x14) = in_R9[1];
    *(undefined8 *)(lVar2 + 0x30) = 0xf;
    *(undefined8 *)(lVar2 + 0x28) = 0;
    *(undefined1 *)(lVar2 + 0x18) = 0;
    FUN_180006470((undefined1 *)(lVar2 + 0x18),in_R9 + 2,0,0xffffffffffffffff,uVar3,puVar1,puVar1);
  }
  return lVar2;
}

