
void FUN_18011ca50(void)

{
  longlong lVar1;
  undefined4 *in_R9;
  
  lVar1 = FUN_180082170();
  if ((undefined4 *)(lVar1 + 0x10) != (undefined4 *)0x0) {
    *(undefined4 *)(lVar1 + 0x10) = *in_R9;
    *(undefined4 *)(lVar1 + 0x14) = in_R9[1];
  }
  return;
}

