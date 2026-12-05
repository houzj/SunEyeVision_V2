
undefined8 FUN_1806f7f10(ulonglong *param_1,undefined4 *param_2)

{
  undefined8 uVar1;
  undefined4 auStackX_8 [2];
  char acStack_18 [8];
  ulonglong uStack_10;
  
  if (((int)param_1[1] - (int)*param_1 < 10) &&
     ((param_1[1] <= *param_1 || ((*(byte *)(param_1[1] - 1) & 0x80) != 0)))) {
    uVar1 = FUN_1806f81b0(param_1,auStackX_8);
    *param_2 = auStackX_8[0];
    return uVar1;
  }
  FUN_1806f8060(acStack_18,*param_1,auStackX_8);
  if (acStack_18[0] == '\0') {
    *param_2 = 0;
    return 0;
  }
  *param_1 = uStack_10;
  *param_2 = auStackX_8[0];
  return 1;
}

