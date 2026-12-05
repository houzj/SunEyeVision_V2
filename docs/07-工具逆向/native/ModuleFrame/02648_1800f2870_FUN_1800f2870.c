
longlong FUN_1800f2870(void)

{
  undefined8 *puVar1;
  longlong lVar2;
  undefined8 uVar3;
  undefined8 *in_R9;
  
  lVar2 = FUN_18001f150();
  puVar1 = (undefined8 *)(lVar2 + 0x10);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = 0;
    *(undefined8 *)(lVar2 + 0x18) = 0;
    uVar3 = FUN_18001f150();
    *puVar1 = uVar3;
    *puVar1 = *in_R9;
    *in_R9 = uVar3;
    uVar3 = *(undefined8 *)(lVar2 + 0x18);
    *(undefined8 *)(lVar2 + 0x18) = in_R9[1];
    in_R9[1] = uVar3;
  }
  return lVar2;
}

