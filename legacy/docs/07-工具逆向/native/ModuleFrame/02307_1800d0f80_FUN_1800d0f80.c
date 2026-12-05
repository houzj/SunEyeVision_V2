
undefined8 * FUN_1800d0f80(undefined8 *param_1,longlong param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  
  FUN_18001d870(param_1 + 4,param_2 + 0x18);
  *(undefined4 *)(param_1 + 3) = *(undefined4 *)(param_2 + 0x10);
  *(undefined4 *)(param_1 + 2) = *(undefined4 *)(param_2 + 8);
  plVar3 = (longlong *)param_1[1];
  param_1[1] = 0;
  *param_1 = 0;
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar3 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar3)(plVar3);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar3 + 8))();
      }
    }
    return param_1;
  }
  return param_1;
}

