
undefined8 * FUN_180581950(undefined8 *param_1,undefined8 *param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 uVar4;
  undefined8 uStack_18;
  longlong *plStack_10;
  
  uStack_18 = 0;
  if (&uStack_18 == param_2) {
    uVar4 = 0;
  }
  else {
    uVar4 = param_2[1];
    param_2[1] = 0;
    uStack_18 = *param_2;
    *param_2 = 0;
  }
  plVar3 = (longlong *)param_1[1];
  param_1[1] = uVar4;
  *param_1 = uStack_18;
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar3 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      plStack_10 = plVar3;
      (**(code **)*plVar3)(plVar3);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_10 + 8))();
      }
    }
    return param_1;
  }
  return param_1;
}

