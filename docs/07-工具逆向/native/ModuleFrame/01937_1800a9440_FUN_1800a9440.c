
longlong FUN_1800a9440(void)

{
  longlong lVar1;
  undefined4 *in_R9;
  
  lVar1 = FUN_1800a8d20();
  if ((undefined4 *)(lVar1 + 0x10) != (undefined4 *)0x0) {
    *(undefined4 *)(lVar1 + 0x10) = *in_R9;
    *(undefined4 *)(lVar1 + 0x14) = in_R9[1];
    FUN_1800a9a20(lVar1 + 0x18,in_R9 + 2);
    FUN_1800a9b60(lVar1 + 0xa8,in_R9 + 0x26);
  }
  return lVar1;
}

