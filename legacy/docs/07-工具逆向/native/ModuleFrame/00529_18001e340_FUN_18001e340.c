
undefined8 FUN_18001e340(longlong param_1,longlong *param_2)

{
  int *piVar1;
  longlong *plVar2;
  longlong lVar3;
  longlong *plVar4;
  undefined8 uVar5;
  
  plVar2 = *(longlong **)(param_1 + 0x48);
  uVar5 = 0;
  plVar4 = (longlong *)*plVar2;
  if (plVar4 != plVar2) {
    do {
      if (plVar4[2] == *param_2) {
        uVar5 = 1;
        break;
      }
      plVar4 = (longlong *)*plVar4;
    } while (plVar4 != plVar2);
  }
  plVar2 = (longlong *)param_2[1];
  if (plVar2 == (longlong *)0x0) {
    return uVar5;
  }
  LOCK();
  plVar4 = plVar2 + 1;
  lVar3 = *plVar4;
  *(int *)plVar4 = (int)*plVar4 + -1;
  UNLOCK();
  if ((int)lVar3 == 1) {
    (**(code **)*plVar2)(plVar2);
    LOCK();
    piVar1 = (int *)((longlong)plVar2 + 0xc);
    *piVar1 = *piVar1 + -1;
    UNLOCK();
    if (*piVar1 == 0) {
      (**(code **)(*plVar2 + 8))(plVar2);
    }
  }
  return uVar5;
}

