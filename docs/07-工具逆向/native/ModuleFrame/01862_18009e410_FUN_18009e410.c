
void FUN_18009e410(longlong *param_1,longlong *param_2)

{
  int *piVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong *plVar6;
  
  plVar6 = (longlong *)*param_1;
  plVar3 = (longlong *)*plVar6;
  if (plVar3 != plVar6) {
    do {
      plVar5 = plVar6;
      if ((plVar3[2] == *param_2) && (plVar5 = plVar3, plVar3 + 2 != param_2)) {
        plVar4 = (longlong *)*plVar3;
        *(longlong **)plVar3[1] = plVar4;
        *(longlong *)(*plVar3 + 8) = plVar3[1];
        param_1[1] = param_1[1] + -1;
        plVar5 = (longlong *)plVar3[3];
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar2 = plVar5 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          if ((int)*plVar2 == 0) {
            (**(code **)*plVar5)(plVar5);
            LOCK();
            piVar1 = (int *)((longlong)plVar5 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar5 + 8))(plVar5);
            }
          }
        }
        operator_delete(plVar3);
      }
      else {
        plVar4 = (longlong *)*plVar3;
        plVar6 = plVar5;
      }
      plVar3 = plVar4;
    } while (plVar4 != (longlong *)*param_1);
  }
  if (plVar6 != (longlong *)*param_1) {
    *(longlong *)plVar6[1] = *plVar6;
    *(longlong *)(*plVar6 + 8) = plVar6[1];
    param_1[1] = param_1[1] + -1;
    plVar3 = (longlong *)plVar6[3];
    if (plVar3 != (longlong *)0x0) {
      LOCK();
      plVar5 = plVar3 + 1;
      *(int *)plVar5 = (int)*plVar5 + -1;
      UNLOCK();
      if ((int)*plVar5 == 0) {
        (**(code **)*plVar3)(plVar3);
        LOCK();
        piVar1 = (int *)((longlong)plVar3 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar3 + 8))(plVar3);
        }
      }
    }
    operator_delete(plVar6);
  }
  return;
}

