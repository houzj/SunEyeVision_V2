
int FUN_1806b4890(undefined8 param_1,undefined4 param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  longlong *plStack_20;
  longlong *plStack_18;
  
  uVar7 = 0xfffffffffffffffe;
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    uVar6 = FUN_18057a310();
    FUN_18057a4b0(uVar6,2,&UNK_1807ed480,&UNK_1807ed4a0,0x3c8,param_2,uVar7);
  }
  plStack_20 = (longlong *)0x0;
  plStack_18 = (longlong *)0x0;
  iVar5 = FUN_1806b0ec0(0,param_2,&plStack_20);
  if (iVar5 == 0) {
    (**(code **)(*plStack_20 + 0x20))();
    iVar5 = 0;
  }
  else {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_18057a310();
      FUN_18057a4b0(uVar7,4,&UNK_1807ed458,&UNK_1807ed4a0,0x3cd,param_2);
    }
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
  return iVar5;
}

