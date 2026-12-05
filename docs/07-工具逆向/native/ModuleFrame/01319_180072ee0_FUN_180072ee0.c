
longlong FUN_180072ee0(void)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined8 *in_R9;
  
  lVar3 = FUN_18001f150();
  puVar1 = (undefined8 *)(lVar3 + 0x10);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = 0;
    *(undefined8 *)(lVar3 + 0x18) = 0;
    if (puVar1 != in_R9) {
      *(undefined8 *)(lVar3 + 0x18) = in_R9[1];
      in_R9[1] = 0;
      uVar2 = *puVar1;
      *puVar1 = *in_R9;
      *in_R9 = uVar2;
    }
  }
  return lVar3;
}

