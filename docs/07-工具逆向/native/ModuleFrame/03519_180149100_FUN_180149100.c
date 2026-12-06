
void FUN_180149100(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  
  plVar3 = (longlong *)(param_1 + 0x10);
  if (plVar3 != param_2) {
    lVar1 = *param_2;
    *param_2 = 0;
    puVar2 = (undefined8 *)*plVar3;
    *plVar3 = lVar1;
    if (puVar2 != (undefined8 *)0x0) {
      (**(code **)*puVar2)(puVar2,1);
    }
  }
  puVar2 = (undefined8 *)*param_2;
  if (puVar2 != (undefined8 *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x000180149149. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (**(code **)*puVar2)(puVar2,1);
    return;
  }
  return;
}

