
longlong FUN_180093460(undefined8 param_1,undefined8 param_2)

{
  undefined1 *puVar1;
  longlong lVar2;
  
  lVar2 = FUN_180020970();
  puVar1 = (undefined1 *)(lVar2 + 0x20);
  *(undefined2 *)(lVar2 + 0x18) = 0;
  if (puVar1 != (undefined1 *)0x0) {
    *(undefined8 *)(lVar2 + 0x38) = 0xf;
    *(undefined8 *)(lVar2 + 0x30) = 0;
    *puVar1 = 0;
    FUN_18001f540(puVar1,param_2);
  }
  return lVar2;
}

