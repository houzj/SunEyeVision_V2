
longlong FUN_1806a8550(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  longlong lVar1;
  
  lVar1 = FUN_1806a5ea0();
  *(undefined2 *)(lVar1 + 0x18) = 0;
  if (lVar1 + 0x20 != 0) {
    FUN_180581460(lVar1 + 0x20,*param_3);
    *(undefined8 *)(lVar1 + 0x58) = 0xf;
    *(undefined8 *)(lVar1 + 0x50) = 0;
    *(undefined1 *)(lVar1 + 0x40) = 0;
  }
  return lVar1;
}

