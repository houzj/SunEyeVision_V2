
longlong FUN_1800388e0(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  longlong lVar1;
  
  lVar1 = FUN_180020970();
  *(undefined2 *)(lVar1 + 0x18) = 0;
  if (lVar1 + 0x20 != 0) {
    FUN_180032590(lVar1 + 0x20,*param_3);
    *(undefined8 *)(lVar1 + 0x38) = 0;
  }
  return lVar1;
}

