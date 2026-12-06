
void FUN_18000df30(longlong param_1)

{
  longlong *plVar1;
  
  plVar1 = *(longlong **)(param_1 + 8);
  if ((plVar1 != (longlong *)0x0) && (*plVar1 == 0)) {
                    /* WARNING: Could not recover jumptable at 0x00018000df3f. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    operator_delete__(plVar1);
    return;
  }
  return;
}

