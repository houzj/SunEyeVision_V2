
void FUN_1805da610(longlong *param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  
  plVar1 = (longlong *)param_1[6];
  plVar2 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(longlong *)(param_1[6] + 8) = param_1[6];
  param_1[7] = 0;
  if (plVar2 != (longlong *)param_1[6]) {
    do {
      plVar2 = (longlong *)*plVar2;
      __3_YAXPEAX_Z();
    } while (plVar2 != (longlong *)param_1[6]);
  }
  __3_YAXPEAX_Z(param_1[6]);
  plVar1 = (longlong *)param_1[4];
  plVar2 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(longlong *)(param_1[4] + 8) = param_1[4];
  param_1[5] = 0;
  if (plVar2 != (longlong *)param_1[4]) {
    do {
      plVar2 = (longlong *)*plVar2;
      __3_YAXPEAX_Z();
    } while (plVar2 != (longlong *)param_1[4]);
  }
  __3_YAXPEAX_Z(param_1[4]);
  plVar1 = (longlong *)param_1[2];
  plVar2 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(longlong *)(param_1[2] + 8) = param_1[2];
  param_1[3] = 0;
  if (plVar2 != (longlong *)param_1[2]) {
    do {
      plVar2 = (longlong *)*plVar2;
      __3_YAXPEAX_Z();
    } while (plVar2 != (longlong *)param_1[2]);
  }
  __3_YAXPEAX_Z(param_1[2]);
  plVar1 = (longlong *)*param_1;
  plVar2 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(longlong *)(*param_1 + 8) = *param_1;
  param_1[1] = 0;
  if (plVar2 != (longlong *)*param_1) {
    do {
      plVar2 = (longlong *)*plVar2;
      __3_YAXPEAX_Z();
    } while (plVar2 != (longlong *)*param_1);
  }
                    /* WARNING: Could not recover jumptable at 0x0001805da71e. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(*param_1);
  return;
}

