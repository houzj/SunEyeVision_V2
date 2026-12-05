
undefined4
FUN_1805db1c0(undefined8 param_1,undefined4 param_2,undefined8 param_3,undefined4 param_4,
             undefined8 param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  undefined4 uVar5;
  undefined8 uVar6;
  undefined8 in_stack_ffffffffffffffc8;
  undefined8 uVar7;
  longlong lStack_20;
  longlong *plStack_18;
  
  uVar5 = (undefined4)((ulonglong)in_stack_ffffffffffffffc8 >> 0x20);
  uVar7 = 0xfffffffffffffffe;
  FUN_1805d6520(param_1,&lStack_20,param_2);
  if (lStack_20 == 0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807d6cb0,&UNK_1807d6cf8,CONCAT44(uVar5,0xb82),param_2,uVar7);
    }
    uVar5 = 0xe0000302;
  }
  else {
    uVar5 = FUN_1805dfd70(param_1,param_2,param_3,param_4,param_5);
  }
  plVar3 = plStack_18;
  if (plStack_18 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_18 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_18)(plStack_18);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_18 + 8))();
      }
    }
  }
  return uVar5;
}

