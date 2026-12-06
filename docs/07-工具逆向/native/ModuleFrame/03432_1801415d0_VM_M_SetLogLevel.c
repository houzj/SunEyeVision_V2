
undefined8 VM_M_SetLogLevel(undefined4 param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong lVar4;
  
                    /* 0x1415d0  214  VM_M_SetLogLevel */
  lVar4 = FUN_18001db50();
  plVar3 = *(longlong **)(lVar4 + 0x10);
  lVar4 = *(longlong *)(lVar4 + 8);
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    *(int *)(plVar3 + 1) = (int)plVar3[1] + 1;
    UNLOCK();
  }
  if (lVar4 != 0) {
    LOCK();
    *(undefined4 *)(lVar4 + 0x40) = param_1;
    UNLOCK();
  }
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
        (**(code **)(*plVar3 + 8))(plVar3);
      }
    }
  }
  return 0;
}

