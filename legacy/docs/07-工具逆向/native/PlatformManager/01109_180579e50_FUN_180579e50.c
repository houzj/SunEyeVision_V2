
void FUN_180579e50(longlong *param_1)

{
  longlong *plVar1;
  int *piVar2;
  
  LOCK();
  plVar1 = param_1 + 1;
  *(int *)plVar1 = (int)*plVar1 + -1;
  UNLOCK();
  if ((int)*plVar1 == 0) {
    (**(code **)*param_1)();
    LOCK();
    piVar2 = (int *)((longlong)param_1 + 0xc);
    *piVar2 = *piVar2 + -1;
    UNLOCK();
    if (*piVar2 == 0) {
      (**(code **)(*param_1 + 8))(param_1);
    }
  }
  return;
}

