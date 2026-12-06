
longlong FUN_1800c2490(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  undefined1 *puVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  lVar2 = FUN_180073350();
  *(undefined2 *)(lVar2 + 0x18) = 0;
  puVar1 = (undefined1 *)(lVar2 + 0x20);
  if (puVar1 != (undefined1 *)0x0) {
    uVar3 = *param_3;
    *(undefined8 *)(lVar2 + 0x38) = 0xf;
    *(undefined8 *)(lVar2 + 0x30) = 0;
    *puVar1 = 0;
    FUN_18001f540(puVar1,uVar3);
    *(undefined8 *)(lVar2 + 0x40) = 0;
    *(undefined8 *)(lVar2 + 0x48) = 0;
    uVar3 = FUN_1800c2880();
    *(undefined8 *)(lVar2 + 0x40) = uVar3;
  }
  return lVar2;
}

