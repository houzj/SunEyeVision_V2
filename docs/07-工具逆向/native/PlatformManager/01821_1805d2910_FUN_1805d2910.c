
longlong FUN_1805d2910(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  undefined1 *puVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  lVar3 = FUN_1805b3dd0();
  *(undefined2 *)(lVar3 + 0x18) = 0;
  puVar1 = (undefined1 *)(lVar3 + 0x20);
  if (puVar1 != (undefined1 *)0x0) {
    uVar2 = *param_3;
    *(undefined8 *)(lVar3 + 0x38) = 0xf;
    *(undefined8 *)(lVar3 + 0x30) = 0;
    *puVar1 = 0;
    FUN_180577f30(puVar1,uVar2,0,0xffffffffffffffff,uVar4,puVar1);
    *(undefined8 *)(lVar3 + 0x40) = 0;
    *(undefined8 *)(lVar3 + 0x48) = 0;
    uVar4 = FUN_180596c10();
    *(undefined8 *)(lVar3 + 0x40) = uVar4;
  }
  return lVar3;
}

