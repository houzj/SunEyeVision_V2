
longlong FUN_1805a39d0(void)

{
  undefined8 *puVar1;
  int *piVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined8 *in_R9;
  
  lVar4 = FUN_18058c5d0();
  puVar1 = (undefined8 *)(lVar4 + 0x10);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = 0;
    *(undefined8 *)(lVar4 + 0x18) = 0;
    uVar3 = *in_R9;
    if (in_R9[1] != 0) {
      LOCK();
      piVar2 = (int *)(in_R9[1] + 8);
      *piVar2 = *piVar2 + 1;
      UNLOCK();
    }
    FUN_180583d90(puVar1,uVar3);
  }
  return lVar4;
}

