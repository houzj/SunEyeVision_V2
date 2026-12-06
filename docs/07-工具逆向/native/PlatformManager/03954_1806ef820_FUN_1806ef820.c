
undefined1 FUN_1806ef820(longlong *param_1,ulonglong *param_2)

{
  byte bVar1;
  ulonglong uStack_18;
  undefined1 uStack_10;
  
  if (((byte *)*param_1 < (byte *)param_1[1]) && (bVar1 = *(byte *)*param_1, bVar1 < 0x80)) {
    *param_2 = (ulonglong)bVar1;
    *param_1 = *param_1 + 1;
    return 1;
  }
  FUN_1806f7fc0(param_1,&uStack_18);
  *param_2 = uStack_18;
  return uStack_10;
}

