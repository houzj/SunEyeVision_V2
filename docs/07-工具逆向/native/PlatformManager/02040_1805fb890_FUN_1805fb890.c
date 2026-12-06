
void FUN_1805fb890(undefined8 *param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 uStack_18;
  longlong *plStack_10;
  
  uStack_18 = 0;
  plStack_10 = (longlong *)0x0;
  FUN_1805fbe80(&uStack_18);
  plVar3 = (longlong *)param_1[1];
  param_1[1] = plStack_10;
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
  }
  return;
}

