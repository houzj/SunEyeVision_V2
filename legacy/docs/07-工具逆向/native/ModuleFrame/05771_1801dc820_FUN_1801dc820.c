
void FUN_1801dc820(longlong param_1)

{
  longlong *plVar1;
  
  plVar1 = *(longlong **)(param_1 + 8);
  if ((plVar1 != (longlong *)0x0) && (*plVar1 == 0)) {
                    /* WARNING: Could not recover jumptable at 0x0001801e8d28. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    operator_delete__(plVar1);
    return;
  }
  return;
}

