
void FUN_18009ea20(longlong *param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  
  plVar3 = (longlong *)*param_1;
  plVar5 = (longlong *)*plVar3;
  *plVar3 = (longlong)plVar3;
  *(longlong *)(*param_1 + 8) = *param_1;
  param_1[1] = 0;
  if (plVar5 != (longlong *)*param_1) {
    do {
      plVar3 = (longlong *)*plVar5;
      if (0xf < (ulonglong)plVar5[8]) {
        operator_delete((void *)plVar5[5]);
      }
      plVar5[8] = 0xf;
      plVar5[7] = 0;
      *(undefined1 *)(plVar5 + 5) = 0;
      plVar4 = (longlong *)plVar5[3];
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
            (**(code **)(*plVar4 + 8))(plVar4);
          }
        }
      }
      operator_delete(plVar5);
      plVar5 = plVar3;
    } while (plVar3 != (longlong *)*param_1);
  }
  return;
}

