
undefined1 FUN_1800075f0(longlong *param_1,ulonglong *param_2)

{
  byte bVar1;
  ulonglong local_18;
  undefined1 local_10;
  
  if (((byte *)*param_1 < (byte *)param_1[1]) && (bVar1 = *(byte *)*param_1, bVar1 < 0x80)) {
    *param_2 = (ulonglong)bVar1;
    *param_1 = *param_1 + 1;
    return 1;
  }
  FUN_1801a6740(param_1,&local_18);
  *param_2 = local_18;
  return local_10;
}

