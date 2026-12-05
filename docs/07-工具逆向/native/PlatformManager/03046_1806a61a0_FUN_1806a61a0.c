
longlong FUN_1806a61a0(undefined8 param_1,longlong param_2)

{
  undefined1 *puVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  lVar2 = FUN_1806a5ea0();
  *(undefined2 *)(lVar2 + 0x18) = 0;
  puVar1 = (undefined1 *)(lVar2 + 0x20);
  if (puVar1 != (undefined1 *)0x0) {
    *(undefined8 *)(lVar2 + 0x38) = 0xf;
    *(undefined8 *)(lVar2 + 0x30) = 0;
    *puVar1 = 0;
    FUN_180577f30(puVar1,param_2,0,0xffffffffffffffff,uVar3,puVar1);
    *(undefined8 *)(lVar2 + 0x58) = 0xf;
    *(undefined8 *)(lVar2 + 0x50) = 0;
    *(undefined1 *)(lVar2 + 0x40) = 0;
    FUN_180577f30((undefined1 *)(lVar2 + 0x40),param_2 + 0x20,0,0xffffffffffffffff);
  }
  return lVar2;
}

