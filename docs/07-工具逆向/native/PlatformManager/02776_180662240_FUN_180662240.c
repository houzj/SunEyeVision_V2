
longlong FUN_180662240(undefined8 param_1,undefined4 *param_2)

{
  undefined4 *puVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  lVar2 = FUN_1805a3b70();
  *(undefined2 *)(lVar2 + 0x18) = 0;
  puVar1 = (undefined4 *)(lVar2 + 0x20);
  if (puVar1 != (undefined4 *)0x0) {
    *puVar1 = *param_2;
    *(undefined8 *)(lVar2 + 0x40) = 0xf;
    *(undefined8 *)(lVar2 + 0x38) = 0;
    *(undefined1 *)(lVar2 + 0x28) = 0;
    FUN_180577f30((undefined1 *)(lVar2 + 0x28),param_2 + 2,0,0xffffffffffffffff,uVar3,puVar1);
  }
  return lVar2;
}

