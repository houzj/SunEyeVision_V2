
longlong FUN_18011ce70(void)

{
  undefined8 *puVar1;
  longlong lVar2;
  undefined8 uVar3;
  undefined4 *in_R9;
  
  lVar2 = FUN_1800735c0();
  if ((undefined4 *)(lVar2 + 0x10) != (undefined4 *)0x0) {
    *(undefined4 *)(lVar2 + 0x10) = *in_R9;
    puVar1 = (undefined8 *)(lVar2 + 0x18);
    *puVar1 = 0;
    *(undefined8 *)(lVar2 + 0x20) = 0;
    uVar3 = FUN_180079120(puVar1);
    *puVar1 = uVar3;
    *puVar1 = *(undefined8 *)(in_R9 + 2);
    *(undefined8 *)(in_R9 + 2) = uVar3;
    uVar3 = *(undefined8 *)(lVar2 + 0x20);
    *(undefined8 *)(lVar2 + 0x20) = *(undefined8 *)(in_R9 + 4);
    *(undefined8 *)(in_R9 + 4) = uVar3;
  }
  return lVar2;
}

