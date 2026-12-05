
void FUN_1806e27b0(longlong *param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong lStackX_8;
  undefined1 auStackX_10 [8];
  
  plVar1 = (longlong *)*param_1;
  plVar2 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(longlong *)(*param_1 + 8) = *param_1;
  param_1[1] = 0;
  if (plVar2 != (longlong *)*param_1) {
    do {
      plVar2 = (longlong *)*plVar2;
      func_0x000180745cac();
    } while (plVar2 != (longlong *)*param_1);
  }
  lStackX_8 = *param_1;
  param_1[3] = param_1[2];
  FUN_1806e1250(param_1 + 2,auStackX_10,param_1[2],0x10,&lStackX_8);
  param_1[5] = 7;
  param_1[6] = 8;
  return;
}

