
ulonglong FUN_1806f8450(ulonglong *param_1)

{
  char cVar1;
  ulonglong auStackX_8 [4];
  char acStack_18 [8];
  ulonglong uStack_10;
  
  if ((9 < (int)param_1[1] - (int)*param_1) ||
     ((*param_1 < param_1[1] && ((*(byte *)(param_1[1] - 1) & 0x80) == 0)))) {
    FUN_1806f8060(acStack_18,*param_1,auStackX_8);
    if ((acStack_18[0] != '\0') && (auStackX_8[0] < 0x80000000)) {
      *param_1 = uStack_10;
      return auStackX_8[0];
    }
    return 0xffffffff;
  }
  if (((int)param_1[1] - (int)*param_1 < 10) &&
     ((param_1[1] <= *param_1 || ((*(byte *)(param_1[1] - 1) & 0x80) != 0)))) {
    cVar1 = FUN_1806f81b0(param_1,auStackX_8);
    if (cVar1 == '\0') {
      return 0xffffffff;
    }
  }
  else {
    FUN_1806f8060(acStack_18,*param_1,auStackX_8);
    if (acStack_18[0] == '\0') {
      return 0xffffffff;
    }
    *param_1 = uStack_10;
  }
  if (0x7fffffff < auStackX_8[0]) {
    return 0xffffffff;
  }
  return auStackX_8[0] & 0xffffffff;
}

