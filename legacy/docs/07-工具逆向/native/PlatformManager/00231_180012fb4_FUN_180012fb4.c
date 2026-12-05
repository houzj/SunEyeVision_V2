
void FUN_180012fb4(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  longlong lStackX_8;
  longlong alStackX_10 [3];
  
  if (param_1 != 0) {
    plVar1 = &lStackX_8;
    lStackX_8 = param_1;
    alStackX_10[0] = param_2;
    alStackX_10[1] = param_3;
    alStackX_10[2] = param_4;
    do {
      FUN_180012bb0();
      plVar1 = plVar1 + 1;
    } while (*plVar1 != 0);
  }
  return;
}

