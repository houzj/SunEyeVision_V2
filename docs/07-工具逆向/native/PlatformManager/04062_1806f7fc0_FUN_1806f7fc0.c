
undefined8 * FUN_1806f7fc0(ulonglong *param_1,undefined8 *param_2)

{
  undefined1 uVar1;
  undefined8 uStackX_8;
  char acStack_18 [8];
  ulonglong uStack_10;
  
  if (((int)param_1[1] - (int)*param_1 < 10) &&
     ((param_1[1] <= *param_1 || ((*(byte *)(param_1[1] - 1) & 0x80) != 0)))) {
    uVar1 = FUN_1806f81b0(param_1,&uStackX_8);
    *(undefined1 *)(param_2 + 1) = uVar1;
    *param_2 = uStackX_8;
    return param_2;
  }
  FUN_1806f8060(acStack_18,*param_1,&uStackX_8);
  if (acStack_18[0] == '\0') {
    *param_2 = 0;
    *(undefined1 *)(param_2 + 1) = 0;
    return param_2;
  }
  *(undefined1 *)(param_2 + 1) = 1;
  *param_1 = uStack_10;
  *param_2 = uStackX_8;
  return param_2;
}

