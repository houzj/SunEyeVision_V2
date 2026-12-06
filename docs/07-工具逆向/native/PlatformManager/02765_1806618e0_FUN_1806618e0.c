
void FUN_1806618e0(longlong *param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong *plVar4;
  
  (**(code **)(*param_1 + 0xb0))();
  plVar3 = param_1 + 0x4a;
  if (plVar3 != (longlong *)0x0) {
    EnterCriticalSection(plVar3);
  }
  if ((longlong *)param_1[0x4f] != (longlong *)0x0) {
    (**(code **)(*(longlong *)param_1[0x4f] + 0x48))();
    plVar4 = (longlong *)param_1[0x50];
    param_1[0x50] = 0;
    param_1[0x4f] = 0;
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar4 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar4 + 8))();
        }
      }
    }
  }
  if (plVar3 != (longlong *)0x0) {
    LeaveCriticalSection(plVar3);
  }
  return;
}

