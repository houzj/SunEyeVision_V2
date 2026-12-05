
void FUN_1800dca60(longlong param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  
  plVar1 = *(longlong **)(param_1 + 8);
  plVar2 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(longlong *)(*(longlong *)(param_1 + 8) + 8) = *(longlong *)(param_1 + 8);
  *(undefined8 *)(param_1 + 0x10) = 0;
  if (plVar2 != *(longlong **)(param_1 + 8)) {
    do {
      plVar1 = (longlong *)*plVar2;
      operator_delete(plVar2);
      plVar2 = plVar1;
    } while (plVar1 != (longlong *)*(longlong *)(param_1 + 8));
  }
                    /* WARNING: Could not recover jumptable at 0x0001800dcab0. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(*(void **)(param_1 + 8));
  return;
}

