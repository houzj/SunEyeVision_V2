
ulonglong FUN_180197b00(longlong param_1,longlong param_2)

{
  longlong lVar1;
  
  lVar1 = (longlong)*(int *)(param_1 + 0x38);
  if (*(int *)(param_1 + 0x38) == -1) {
    return 0;
  }
  if (*(int *)(param_1 + 0x30) == -1) {
    if ((*(byte *)(lVar1 + param_2) & 1) != 0) {
      return *(ulonglong *)((*(ulonglong *)(lVar1 + param_2) & 0xfffffffffffffffe) + 8);
    }
    return *(ulonglong *)(lVar1 + param_2) & 0xfffffffffffffffe;
  }
  return *(ulonglong *)(lVar1 + param_2);
}

