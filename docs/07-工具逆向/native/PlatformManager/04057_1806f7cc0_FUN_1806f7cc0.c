
undefined4 FUN_1806f7cc0(longlong *param_1,undefined8 param_2)

{
  char cVar1;
  int iVar2;
  undefined8 uStackX_8;
  undefined4 auStack_28 [2];
  char acStack_20 [8];
  longlong lStack_18;
  
  auStack_28[0] = 0;
  iVar2 = (int)param_1[1] - (int)*param_1;
  if ((9 < iVar2) || ((0 < iVar2 && ((*(byte *)(param_1[1] + -1) & 0x80) == 0)))) {
    if ((int)param_2 == 0) {
      *param_1 = *param_1 + 1;
    }
    else {
      FUN_1806f7e60(acStack_20,param_2,*param_1,auStack_28);
      if (acStack_20[0] != '\0') {
        *param_1 = lStack_18;
        return auStack_28[0];
      }
    }
    return 0;
  }
  if (((int)param_1[1] == (int)*param_1) &&
     (((0 < *(int *)((longlong)param_1 + 0x2c) || ((int)param_1[3] == (int)param_1[5])) &&
      ((int)param_1[3] - *(int *)((longlong)param_1 + 0x2c) < (int)param_1[6])))) {
    *(undefined1 *)((longlong)param_1 + 0x24) = 1;
    return 0;
  }
  if ((*param_1 == param_1[1]) && (cVar1 = FUN_1806f8580(), cVar1 == '\0')) {
    if ((int)param_1[3] - *(int *)((longlong)param_1 + 0x2c) < (int)param_1[6]) {
      *(undefined1 *)((longlong)param_1 + 0x24) = 1;
      return 0;
    }
    *(bool *)((longlong)param_1 + 0x24) = (int)param_1[5] == (int)param_1[6];
    return 0;
  }
  uStackX_8 = 0;
  cVar1 = FUN_1806ef820(param_1,&uStackX_8);
  if (cVar1 == '\0') {
    uStackX_8._0_4_ = 0;
  }
  return (undefined4)uStackX_8;
}

