
undefined8 *
FUN_1801539a0(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
             undefined8 param_5,undefined8 param_6)

{
  longlong lVar1;
  int *piVar2;
  longlong *plVar3;
  void *pvVar4;
  longlong lVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  
  uVar7 = 0xfffffffffffffffe;
  uVar6 = 0;
  pvVar4 = operator_new(0xa0);
  if (pvVar4 == (void *)0x0) {
    lVar5 = 0;
  }
  else {
    lVar5 = FUN_180153890(pvVar4,param_2,param_3,param_4,param_5,param_6,uVar6,uVar7,pvVar4);
  }
  *param_1 = 0;
  param_1[1] = 0;
  lVar1 = lVar5 + 0x10;
  FUN_180015c40(param_1,lVar1,lVar5);
  if (lVar1 != 0) {
    if (lVar5 != 0) {
      LOCK();
      *(int *)(lVar5 + 0xc) = *(int *)(lVar5 + 0xc) + 1;
      UNLOCK();
    }
    plVar3 = *(longlong **)(lVar5 + 0x80);
    if (plVar3 != (longlong *)0x0) {
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar3 + 8))();
      }
    }
    *(longlong *)(lVar5 + 0x80) = lVar5;
    *(longlong *)(lVar5 + 0x78) = lVar1;
  }
  return param_1;
}

