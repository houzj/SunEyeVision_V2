
void FUN_180007260(longlong *param_1)

{
  longlong *plVar1;
  longlong lStackX_8;
  longlong alStackX_10 [3];
  
  FUN_180008ce4(param_1[1]);
  FUN_180008ce4(param_1[4]);
  alStackX_10[1] = param_1[3];
  alStackX_10[0] = param_1[2];
  lStackX_8 = *param_1;
  if (lStackX_8 != 0) {
    alStackX_10[2] = 0;
    plVar1 = &lStackX_8;
    do {
      FUN_180012bb0();
      plVar1 = plVar1 + 1;
    } while (*plVar1 != 0);
  }
  return;
}

