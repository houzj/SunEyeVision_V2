
void FUN_1806bdeb0(longlong *param_1)

{
  longlong *plVar1;
  
  plVar1 = (longlong *)(**(code **)(*param_1 + 0xa8))();
                    /* WARNING: Could not recover jumptable at 0x0001806bded0. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*plVar1 + 0x18))(plVar1,param_1);
  return;
}

