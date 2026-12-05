
ulonglong FUN_1806f7d60(longlong *param_1)

{
  char cVar1;
  ulonglong uVar2;
  ulonglong uStackX_8;
  
  if (*param_1 == param_1[1]) {
    cVar1 = FUN_1806f8580();
    if (cVar1 == '\0') {
      if ((int)param_1[6] <= (int)param_1[3] - *(int *)((longlong)param_1 + 0x2c)) {
        *(bool *)((longlong)param_1 + 0x24) = (int)param_1[5] == (int)param_1[6];
        return 0;
      }
      *(undefined1 *)((longlong)param_1 + 0x24) = 1;
      return 0;
    }
  }
  uStackX_8 = 0;
  cVar1 = FUN_1806ef820(param_1,&uStackX_8);
  uVar2 = uStackX_8 & 0xffffffff;
  if (cVar1 == '\0') {
    uVar2 = 0;
  }
  return uVar2;
}

