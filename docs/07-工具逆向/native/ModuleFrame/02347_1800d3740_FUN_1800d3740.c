
undefined8 * FUN_1800d3740(undefined8 *param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  void *pvVar5;
  undefined8 uVar6;
  undefined4 uVar7;
  undefined8 local_18;
  longlong *plStack_10;
  
  if (DAT_1802b21e0 == 0) {
    pvVar5 = operator_new(0xe8);
    uVar6 = 0;
    if (pvVar5 != (void *)0x0) {
      uVar6 = FUN_1800d3430(pvVar5);
    }
    local_18 = 0;
    plStack_10 = (longlong *)0x0;
    uVar7 = FUN_1800d70d0(&local_18,uVar6);
    FUN_1800d6760(uVar7,&local_18);
    plVar4 = plStack_10;
    if (plStack_10 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_10 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_10)(plStack_10);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_10 + 8))();
        }
      }
    }
  }
  *param_1 = 0;
  param_1[1] = 0;
  lVar3 = DAT_1802b21e0;
  if (DAT_1802b21e8 != 0) {
    LOCK();
    *(int *)(DAT_1802b21e8 + 8) = *(int *)(DAT_1802b21e8 + 8) + 1;
    UNLOCK();
  }
  FUN_180015c40(param_1,lVar3);
  return param_1;
}

