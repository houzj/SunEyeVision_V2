
longlong FUN_1805a2d50(void)

{
  undefined1 *puVar1;
  longlong lVar2;
  undefined8 in_R9;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  lVar2 = FUN_1805a1950();
  puVar1 = (undefined1 *)(lVar2 + 0x10);
  if (puVar1 != (undefined1 *)0x0) {
    *(undefined8 *)(lVar2 + 0x28) = 0xf;
    *(undefined8 *)(lVar2 + 0x20) = 0;
    *puVar1 = 0;
    FUN_180577f30(puVar1,in_R9,0,0xffffffffffffffff,lVar2,uVar3,puVar1,puVar1);
  }
  return lVar2;
}

