
void FUN_180643980(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong lVar4;
  
  if (*(longlong *)(param_1 + 0x28) != 0) {
    SetEvent();
  }
  if (*(longlong *)(param_1 + 0x20) != 0) {
    WaitForSingleObject(*(longlong *)(param_1 + 0x20),0xffffffff);
    CloseHandle(*(undefined8 *)(param_1 + 0x20));
    *(undefined8 *)(param_1 + 0x20) = 0;
  }
  if (*(longlong *)(param_1 + 0x28) != 0) {
    CloseHandle();
    *(undefined8 *)(param_1 + 0x28) = 0;
  }
  lVar4 = FUN_18057a310();
  if (*(longlong *)(lVar4 + 0x40) != 0) {
    SetEvent();
    WaitForSingleObject(*(undefined8 *)(lVar4 + 0x38),0xffffffff);
    CloseHandle(*(undefined8 *)(lVar4 + 0x38));
    CloseHandle(*(undefined8 *)(lVar4 + 0x40));
    *(undefined8 *)(lVar4 + 0x38) = 0;
    *(undefined8 *)(lVar4 + 0x40) = 0;
  }
  if (*(longlong *)(lVar4 + 8) != 0) {
    FUN_18057a120();
  }
  plVar3 = *(longlong **)(lVar4 + 0x30);
  *(undefined8 *)(lVar4 + 0x30) = 0;
  *(undefined8 *)(lVar4 + 0x28) = 0;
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
  }
  plVar3 = *(longlong **)(lVar4 + 0x10);
  *(undefined8 *)(lVar4 + 0x10) = 0;
  *(undefined8 *)(lVar4 + 8) = 0;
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
  }
  plVar3 = *(longlong **)(lVar4 + 0x20);
  *(undefined8 *)(lVar4 + 0x20) = 0;
  *(undefined8 *)(lVar4 + 0x18) = 0;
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
  }
  *(undefined1 *)(lVar4 + 1) = 0;
  return;
}

