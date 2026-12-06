
longlong FUN_1800a8ff0(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  undefined1 *puVar1;
  undefined8 uVar2;
  longlong lVar3;
  
  lVar3 = FUN_1800a9530();
  puVar1 = (undefined1 *)(lVar3 + 0x20);
  *(undefined2 *)(lVar3 + 0x18) = 0;
  if (puVar1 != (undefined1 *)0x0) {
    uVar2 = *param_3;
    *(undefined8 *)(lVar3 + 0x38) = 0xf;
    *(undefined8 *)(lVar3 + 0x30) = 0;
    *puVar1 = 0;
    FUN_18001f540(puVar1,uVar2);
    *(undefined8 *)(lVar3 + 0x58) = 0xf;
    *(undefined8 *)(lVar3 + 0x50) = 0;
    *(undefined1 *)(lVar3 + 0x40) = 0;
  }
  return lVar3;
}

