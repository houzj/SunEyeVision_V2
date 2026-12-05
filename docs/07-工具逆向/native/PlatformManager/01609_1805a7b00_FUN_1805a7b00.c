
undefined8 FUN_1805a7b00(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  char cVar4;
  undefined8 uVar5;
  longlong *plVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  longlong *plStack_30;
  longlong *plStack_28;
  undefined8 uStack_20;
  
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    uVar5 = FUN_18057a310();
    FUN_18057a4b0(uVar5,2,&UNK_1807cdff8,&UNK_1807cdef0,0xc0);
  }
  if (*(longlong *)(param_1 + 0x60) != 0) {
    SetEvent();
  }
  if (*(longlong *)(param_1 + 0x68) != 0) {
    SetEvent();
  }
  if (*(longlong *)(param_1 + 0x70) != 0) {
    SetEvent();
  }
  *(undefined1 *)(param_1 + 8) = 1;
  plStack_30 = (longlong *)0x0;
  plStack_28 = (longlong *)0x0;
  uVar7 = 0;
  uStack_20 = 0;
  FUN_1805a7df0(param_1,&plStack_30);
  uVar8 = (ulonglong)((longlong)plStack_28 + (7 - (longlong)plStack_30)) >> 3;
  if (plStack_28 < plStack_30) {
    uVar8 = uVar7;
  }
  plVar6 = plStack_30;
  if (uVar8 != 0) {
    do {
      lVar3 = *plVar6;
      *(undefined1 *)(lVar3 + 8) = 1;
      if (*(longlong *)(lVar3 + 0x130) != 0) {
        SetEvent();
      }
      if (*(longlong *)(lVar3 + 0x140) != 0) {
        SetEvent();
      }
      uVar7 = uVar7 + 1;
      plVar6 = plVar6 + 1;
    } while (uVar7 != uVar8);
  }
  if (*(longlong *)(param_1 + 0x18) != 0) {
    SetEvent();
  }
  if (*(longlong *)(param_1 + 0x10) != 0) {
    WaitForSingleObject(*(longlong *)(param_1 + 0x10),0xffffffff);
    CloseHandle(*(undefined8 *)(param_1 + 0x10));
    *(undefined8 *)(param_1 + 0x10) = 0;
  }
  if (*(longlong *)(param_1 + 0x18) != 0) {
    CloseHandle();
    *(undefined8 *)(param_1 + 0x18) = 0;
  }
  if (*(longlong *)(param_1 + 0x60) != 0) {
    CloseHandle();
    *(undefined8 *)(param_1 + 0x60) = 0;
  }
  if (*(longlong *)(param_1 + 0x68) != 0) {
    CloseHandle();
    *(undefined8 *)(param_1 + 0x68) = 0;
  }
  if (*(longlong *)(param_1 + 0x70) != 0) {
    CloseHandle();
    *(undefined8 *)(param_1 + 0x70) = 0;
  }
  if (*(longlong **)(param_1 + 0x20) != (longlong *)0x0) {
    (**(code **)(**(longlong **)(param_1 + 0x20) + 0x18))();
    plVar6 = *(longlong **)(param_1 + 0x28);
    *(undefined8 *)(param_1 + 0x28) = 0;
    *(undefined8 *)(param_1 + 0x20) = 0;
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar6 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar6)(plVar6);
        LOCK();
        piVar2 = (int *)((longlong)plVar6 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar6 + 8))();
        }
      }
    }
  }
  if (*(longlong **)(param_1 + 0x30) != (longlong *)0x0) {
    (**(code **)(**(longlong **)(param_1 + 0x30) + 0x18))();
    plVar6 = *(longlong **)(param_1 + 0x38);
    *(undefined8 *)(param_1 + 0x38) = 0;
    *(undefined8 *)(param_1 + 0x30) = 0;
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar6 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar6)(plVar6);
        LOCK();
        piVar2 = (int *)((longlong)plVar6 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar6 + 8))();
        }
      }
    }
  }
  if (*(longlong **)(param_1 + 0x40) != (longlong *)0x0) {
    (**(code **)(**(longlong **)(param_1 + 0x40) + 0x18))();
    plVar6 = *(longlong **)(param_1 + 0x48);
    *(undefined8 *)(param_1 + 0x48) = 0;
    *(undefined8 *)(param_1 + 0x40) = 0;
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar6 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar6)(plVar6);
        LOCK();
        piVar2 = (int *)((longlong)plVar6 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar6 + 8))();
        }
      }
    }
  }
  if (*(longlong **)(param_1 + 0x50) != (longlong *)0x0) {
    (**(code **)(**(longlong **)(param_1 + 0x50) + 0x18))();
    plVar6 = *(longlong **)(param_1 + 0x58);
    *(undefined8 *)(param_1 + 0x58) = 0;
    *(undefined8 *)(param_1 + 0x50) = 0;
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar6 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar6)(plVar6);
        LOCK();
        piVar2 = (int *)((longlong)plVar6 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar6 + 8))();
        }
      }
    }
  }
  if (plStack_30 != (longlong *)0x0) {
    __3_YAXPEAX_Z(plStack_30);
  }
  return 0;
}

