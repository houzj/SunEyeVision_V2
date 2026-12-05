
undefined8 FUN_1806b0d90(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  longlong lVar5;
  undefined8 uVar6;
  undefined8 uStack_20;
  longlong *plStack_18;
  
  lVar5 = __2_YAPEAX_K_Z(0x218);
  uVar6 = 0;
  if (lVar5 != 0) {
    uVar6 = FUN_1806b9630(lVar5);
  }
  uStack_20 = 0;
  plStack_18 = (longlong *)0x0;
  FUN_1806b4da0(&uStack_20,uVar6);
  FUN_180581950(param_1 + 8,&uStack_20);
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
  if (*(longlong *)(param_1 + 8) == 0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807ecdc8,&UNK_1807ece18,0x30);
    }
    uVar6 = 0xe0000003;
  }
  else {
    uVar6 = 0;
  }
  return uVar6;
}

