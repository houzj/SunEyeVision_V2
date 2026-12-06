
void FUN_1800b27f0(undefined8 param_1,void *param_2)

{
  longlong *plVar1;
  longlong *plVar2;
  
  plVar1 = *(longlong **)((longlong)param_2 + 0x28);
  plVar2 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(longlong *)(*(longlong *)((longlong)param_2 + 0x28) + 8) =
       *(longlong *)((longlong)param_2 + 0x28);
  *(undefined8 *)((longlong)param_2 + 0x30) = 0;
  if (plVar2 != *(longlong **)((longlong)param_2 + 0x28)) {
    do {
      plVar1 = (longlong *)*plVar2;
      operator_delete(plVar2);
      plVar2 = plVar1;
    } while (plVar1 != (longlong *)*(longlong *)((longlong)param_2 + 0x28));
  }
  operator_delete(*(void **)((longlong)param_2 + 0x28));
                    /* WARNING: Could not recover jumptable at 0x0001800b2849. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(param_2);
  return;
}

