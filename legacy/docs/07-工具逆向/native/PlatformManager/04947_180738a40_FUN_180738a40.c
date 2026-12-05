
void FUN_180738a40(undefined1 *param_1,ulonglong param_2,int param_3)

{
  longlong lVar1;
  longlong lVar2;
  
  lVar1 = 0;
  lVar2 = (longlong)param_3;
  if (0 < param_3) {
    do {
      param_1[lVar1] = (char)param_2;
      lVar1 = lVar1 + 1;
      param_2 = param_2 >> 8;
    } while (lVar1 < lVar2);
  }
  if ((param_2 != 0) && (0 < param_3)) {
    for (; lVar2 != 0; lVar2 = lVar2 + -1) {
      *param_1 = 0xff;
      param_1 = param_1 + 1;
    }
  }
  return;
}

