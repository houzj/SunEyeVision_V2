
longlong FUN_18009f9b0(void)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined8 *in_R9;
  
  lVar3 = FUN_18009f230();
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
    *(undefined4 *)(lVar3 + 0x20) = *(undefined4 *)(in_R9 + 2);
    *(undefined8 *)(lVar3 + 0x38) = 0;
    *(undefined8 *)(lVar3 + 0x40) = 0xf;
    *(undefined1 *)(lVar3 + 0x28) = 0;
    FUN_18001f540((undefined1 *)(lVar3 + 0x28),in_R9 + 3);
    *(undefined4 *)(lVar3 + 0x48) = *(undefined4 *)(in_R9 + 7);
  }
  return lVar3;
}

