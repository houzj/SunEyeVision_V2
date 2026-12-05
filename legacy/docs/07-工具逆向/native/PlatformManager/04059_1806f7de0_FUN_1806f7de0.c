
ulonglong FUN_1806f7de0(ulonglong *param_1,undefined8 param_2)

{
  char cVar1;
  uint auStack_28 [2];
  char acStack_20 [8];
  ulonglong uStack_18;
  
  auStack_28[0] = 0;
  if (((int)param_1[1] - (int)*param_1 < 10) &&
     ((param_1[1] <= *param_1 || ((*(byte *)(param_1[1] - 1) & 0x80) != 0)))) {
    cVar1 = FUN_1806f7f10(param_1,auStack_28);
    if (cVar1 != '\0') {
      return (ulonglong)auStack_28[0];
    }
  }
  else {
    FUN_1806f7e60(acStack_20,param_2,*param_1,auStack_28);
    if (acStack_20[0] != '\0') {
      *param_1 = uStack_18;
      return (ulonglong)auStack_28[0];
    }
  }
  return 0xffffffffffffffff;
}

