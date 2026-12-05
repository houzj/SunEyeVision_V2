
undefined8
FUN_1806b1020(undefined8 param_1,undefined4 param_2,undefined8 *param_3,undefined4 *param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  undefined4 uVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  longlong *plStack_30;
  longlong *plStack_28;
  longlong *plStack_18;
  
  uVar7 = 0xfffffffffffffffe;
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_1805d6520(0x180879580,&plStack_30,param_2);
  if (plStack_30 == (longlong *)0x0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807ecd70,&UNK_1807ecda0,0x5a,param_2,uVar7);
    }
    plVar3 = plStack_28;
    if (plStack_28 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_28 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_28)(plStack_28);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_28 + 8))();
        }
      }
    }
    uVar7 = 0xe0000302;
  }
  else {
    if (plStack_28 != (longlong *)0x0) {
      LOCK();
      *(int *)(plStack_28 + 1) = (int)plStack_28[1] + 1;
      UNLOCK();
    }
    plVar3 = (longlong *)param_3[1];
    param_3[1] = plStack_28;
    *param_3 = plStack_30;
    plStack_18 = plVar3;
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
          (**(code **)(*plStack_18 + 8))();
        }
      }
    }
    plVar3 = plStack_28;
    uVar5 = (**(code **)(*plStack_30 + 0x68))();
    plVar1 = plStack_28;
    *param_4 = uVar5;
    if (plVar3 != (longlong *)0x0) {
      LOCK();
      plVar3 = plVar3 + 1;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)*plVar3 == 0) {
        (**(code **)*plStack_28)(plStack_28);
        LOCK();
        piVar2 = (int *)((longlong)plVar1 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_28 + 8))();
        }
      }
    }
    uVar7 = 0;
  }
  return uVar7;
}

