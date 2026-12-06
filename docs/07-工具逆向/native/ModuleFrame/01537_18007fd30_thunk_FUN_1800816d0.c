
void thunk_FUN_1800816d0(longlong *param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  
  if ((void *)param_1[2] != (void *)0x0) {
    operator_delete((void *)param_1[2]);
    param_1[2] = 0;
    param_1[3] = 0;
    param_1[4] = 0;
  }
  plVar1 = (longlong *)*param_1;
  plVar2 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(longlong *)(*param_1 + 8) = *param_1;
  param_1[1] = 0;
  if (plVar2 != (longlong *)*param_1) {
    do {
      plVar1 = (longlong *)*plVar2;
      operator_delete(plVar2);
      plVar2 = plVar1;
    } while (plVar1 != (longlong *)*param_1);
  }
                    /* WARNING: Could not recover jumptable at 0x000180081731. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete((void *)*param_1);
  return;
}

