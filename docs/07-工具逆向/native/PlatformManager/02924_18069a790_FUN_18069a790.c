
undefined8 FUN_18069a790(undefined8 param_1,undefined4 param_2,undefined8 param_3)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  undefined8 uVar4;
  longlong *plVar5;
  undefined8 uVar6;
  longlong *plStack_30;
  undefined8 uStack_28;
  longlong *plStack_20;
  longlong *plStack_18;
  
  uVar6 = 0xfffffffffffffffe;
  FUN_1806985d0(param_1,&plStack_20,param_2);
  if (plStack_20 == (longlong *)0x0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807e9f90,&UNK_1807e9fb8,0x25b,param_2,uVar6);
    }
    uVar6 = 0xe0000302;
  }
  else {
    uVar6 = 0;
    plStack_30 = (longlong *)0x0;
    uStack_28 = 0;
    plStack_30 = (longlong *)FUN_1805a18b0();
    (**(code **)(*plStack_20 + 0x128))(plStack_20,&plStack_30);
    FUN_18069a5e0(param_1,&plStack_30,param_3);
    plVar5 = (longlong *)*plStack_30;
    *plStack_30 = (longlong)plStack_30;
    plStack_30[1] = (longlong)plStack_30;
    uStack_28 = 0;
    if (plVar5 != plStack_30) {
      do {
        plVar5 = (longlong *)*plVar5;
        __3_YAXPEAX_Z();
      } while (plVar5 != plStack_30);
    }
    __3_YAXPEAX_Z(plStack_30);
  }
  plVar5 = plStack_18;
  if (plStack_18 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_18 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_18)(plStack_18);
      LOCK();
      piVar2 = (int *)((longlong)plVar5 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_18 + 8))();
      }
    }
  }
  return uVar6;
}

