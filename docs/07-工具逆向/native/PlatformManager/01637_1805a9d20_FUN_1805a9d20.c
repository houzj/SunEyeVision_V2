
longlong FUN_1805a9d20(void)

{
  undefined4 *puVar1;
  undefined4 *puVar2;
  longlong lVar3;
  undefined4 *in_R9;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  lVar3 = FUN_180596c10();
  puVar1 = (undefined4 *)(lVar3 + 0x10);
  if (puVar1 != (undefined4 *)0x0) {
    puVar2 = (undefined4 *)(lVar3 + 0x18);
    *(undefined8 *)(lVar3 + 0x30) = 0xf;
    *(undefined8 *)(lVar3 + 0x28) = 0;
    *(undefined1 *)puVar2 = 0;
    if (in_R9 != puVar1) {
      *puVar1 = *in_R9;
      *(undefined4 *)(lVar3 + 0x14) = in_R9[1];
      if (puVar2 != in_R9 + 2) {
        FUN_180577f30(puVar2,in_R9 + 2,0,0xffffffffffffffff,uVar4,puVar1,puVar1);
      }
    }
  }
  return lVar3;
}

