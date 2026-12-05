
longlong FUN_1807022e0(undefined8 param_1,longlong param_2)

{
  undefined1 *puVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  lVar2 = FUN_180704da0();
  *(undefined2 *)(lVar2 + 0x18) = 0;
  puVar1 = (undefined1 *)(lVar2 + 0x20);
  if (puVar1 != (undefined1 *)0x0) {
    *(undefined8 *)(lVar2 + 0x38) = 0xf;
    *(undefined8 *)(lVar2 + 0x30) = 0;
    *puVar1 = 0;
    FUN_180577f30(puVar1,param_2,0,0xffffffffffffffff,uVar3,puVar1);
    *(undefined4 *)(lVar2 + 0x40) = *(undefined4 *)(param_2 + 0x20);
    uVar3 = *(undefined8 *)(param_2 + 0x30);
    *(undefined8 *)(lVar2 + 0x48) = *(undefined8 *)(param_2 + 0x28);
    *(undefined8 *)(lVar2 + 0x50) = uVar3;
  }
  return lVar2;
}

