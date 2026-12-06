
undefined4 FUN_18069dac0(longlong *param_1,undefined4 param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  undefined4 uVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  longlong *plStack_20;
  longlong *plStack_18;
  
  uVar7 = 0xfffffffffffffffe;
  uVar6 = (**(code **)(*param_1 + 0x28))();
  FUN_1806985d0(uVar6,&plStack_20,param_2);
  if (plStack_20 == (longlong *)0x0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807cd068,&UNK_1807ea3d8,0x58,param_2,uVar7);
    }
    uVar5 = 0;
  }
  else {
    uVar5 = (**(code **)(*plStack_20 + 0x68))();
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

