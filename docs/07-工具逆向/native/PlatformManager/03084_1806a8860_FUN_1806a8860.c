
longlong FUN_1806a8860(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  undefined1 *puVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  lVar3 = FUN_1806a5ea0();
  *(undefined2 *)(lVar3 + 0x18) = 0;
  puVar1 = (undefined1 *)(lVar3 + 0x20);
  if (puVar1 != (undefined1 *)0x0) {
    uVar2 = *param_3;
    *(undefined8 *)(lVar3 + 0x38) = 0xf;
    *(undefined8 *)(lVar3 + 0x30) = 0;
    *puVar1 = 0;
    FUN_180577f30(puVar1,uVar2,0,0xffffffffffffffff,uVar4,puVar1);
    *(undefined8 *)(lVar3 + 0x58) = 0xf;
    *(undefined8 *)(lVar3 + 0x50) = 0;
    *(undefined1 *)(lVar3 + 0x40) = 0;
  }
  return lVar3;
}

