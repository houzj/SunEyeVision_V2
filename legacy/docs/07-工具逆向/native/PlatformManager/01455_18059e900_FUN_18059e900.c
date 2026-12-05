
void FUN_18059e900(longlong *param_1,undefined4 param_2,longlong *param_3,undefined4 param_4,
                  undefined4 param_5,longlong *param_6)

{
  longlong *plVar1;
  int *piVar2;
  undefined4 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  longlong *plVar7;
  longlong lStack_30;
  longlong *plStack_28;
  
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_1805dd580(0x180879580,&lStack_30,param_2);
  plVar7 = *(longlong **)*param_3;
  if (plVar7 != (longlong *)*param_3) {
    do {
      uVar3 = *(undefined4 *)((longlong)plVar7 + 0x24);
      uVar6 = (**(code **)(*param_1 + 0x60))(param_1);
      FUN_180698490(uVar6,uVar3);
      if (lStack_30 != 0) {
        FUN_1806a38f0(lStack_30,uVar3);
      }
      if ((int)plVar7[2] == 0x14) {
        if ((uRam000000018087957c & 1) == 0) {
          uRam000000018087957c = uRam000000018087957c | 1;
          FUN_1805d2e40();
          FUN_180745c88(&UNK_18075ec30);
        }
        FUN_1805ebfb0(0x180879580,uVar3);
      }
      else {
        if ((uRam000000018087957c & 1) == 0) {
          uRam000000018087957c = uRam000000018087957c | 1;
          FUN_1805d2e40();
          FUN_180745c88(&UNK_18075ec30);
        }
        FUN_1805df790(0x180879580,uVar3);
      }
      plVar7 = (longlong *)*plVar7;
    } while (plVar7 != (longlong *)*param_3);
  }
  puVar4 = (undefined8 *)*param_6;
  for (puVar5 = (undefined8 *)*puVar4; puVar5 != puVar4; puVar5 = (undefined8 *)*puVar5) {
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805df790(0x180879580,*(undefined4 *)(puVar5 + 2));
  }
  (**(code **)(*param_1 + 0xa8))(param_1,param_4,param_5);
  plVar7 = plStack_28;
  if (plStack_28 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_28 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_28)(plStack_28);
      LOCK();
      piVar2 = (int *)((longlong)plVar7 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_28 + 8))();
      }
    }
  }
  return;
}

