
void FUN_1800d0000(undefined8 param_1,longlong *param_2)

{
  int *piVar1;
  char cVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  
  cVar2 = *(char *)((longlong)param_2 + 0x19);
  while (cVar2 == '\0') {
    FUN_1800d0000(param_1,param_2[2]);
    plVar3 = (longlong *)*param_2;
    if ((void *)param_2[9] != (void *)0x0) {
      operator_delete((void *)param_2[9]);
      param_2[9] = 0;
      param_2[10] = 0;
      param_2[0xb] = 0;
    }
    plVar4 = (longlong *)param_2[7];
    plVar5 = (longlong *)*plVar4;
    *plVar4 = (longlong)plVar4;
    *(longlong *)(param_2[7] + 8) = param_2[7];
    param_2[8] = 0;
    if (plVar5 != (longlong *)param_2[7]) {
      do {
        plVar4 = (longlong *)*plVar5;
        if (0xf < (ulonglong)plVar5[5]) {
          operator_delete((void *)plVar5[2]);
        }
        plVar5[5] = 0xf;
        plVar5[4] = 0;
        *(undefined1 *)(plVar5 + 2) = 0;
        operator_delete(plVar5);
        plVar5 = plVar4;
      } while (plVar4 != (longlong *)param_2[7]);
    }
    operator_delete((void *)param_2[7]);
    plVar4 = (longlong *)param_2[6];
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar5 = plVar4 + 1;
      *(int *)plVar5 = (int)*plVar5 + -1;
      UNLOCK();
      if ((int)*plVar5 == 0) {
        (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar1 = (int *)((longlong)plVar4 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar4 + 8))(plVar4);
        }
      }
    }
    operator_delete(param_2);
    param_2 = plVar3;
    cVar2 = *(char *)((longlong)plVar3 + 0x19);
  }
  return;
}

