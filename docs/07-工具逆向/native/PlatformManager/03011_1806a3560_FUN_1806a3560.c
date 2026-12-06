
void FUN_1806a3560(longlong *param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong *plVar4;
  
  FUN_1806a39d0();
  plVar3 = param_1 + 0x56;
  if (plVar3 != (longlong *)0x0) {
    EnterCriticalSection(plVar3);
  }
  if ((longlong *)param_1[0x5b] != (longlong *)0x0) {
    (**(code **)(*(longlong *)param_1[0x5b] + 0x48))();
    plVar4 = (longlong *)param_1[0x5c];
    param_1[0x5c] = 0;
    param_1[0x5b] = 0;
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
  if ((longlong *)param_1[0x5d] != (longlong *)0x0) {
    (**(code **)(*(longlong *)param_1[0x5d] + 0x48))();
    plVar4 = (longlong *)param_1[0x5e];
    param_1[0x5e] = 0;
    param_1[0x5d] = 0;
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
                    /* WARNING: Could not recover jumptable at 0x0001806a3679. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_1 + 0xb0))(param_1);
  return;
}

