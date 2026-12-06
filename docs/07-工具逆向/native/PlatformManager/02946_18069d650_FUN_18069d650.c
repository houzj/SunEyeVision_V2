
undefined8 FUN_18069d650(void)

{
  int *piVar1;
  longlong lVar2;
  char cVar3;
  longlong *plVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  undefined1 auStack_30 [8];
  longlong *plStack_28;
  undefined1 auStack_20 [8];
  longlong *plStack_18;
  
  if ((uRam0000000180879578 & 1) == 0) {
    uRam0000000180879578 = uRam0000000180879578 | 1;
    FUN_1805a6e80();
    FUN_180745c88(&UNK_18075e9f0);
  }
  plVar4 = (longlong *)FUN_1805a8080(0x180879460,auStack_30);
  lVar2 = *plVar4;
  if (plStack_28 != (longlong *)0x0) {
    LOCK();
    plVar4 = plStack_28 + 1;
    *(int *)plVar4 = (int)*plVar4 + -1;
    UNLOCK();
    if ((int)*plVar4 == 0) {
      (**(code **)*plStack_28)(plStack_28);
      LOCK();
      piVar1 = (int *)((longlong)plStack_28 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plStack_28 + 8))(plStack_28);
      }
    }
  }
  if (lVar2 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807ea300,&UNK_1807ea2a0,0x22);
    }
    uVar5 = 0;
  }
  else {
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    puVar6 = (undefined8 *)FUN_1805a8080(0x180879460,auStack_20);
    uVar5 = (**(code **)(*(longlong *)*puVar6 + 0x60))();
    if (plStack_18 != (longlong *)0x0) {
      LOCK();
      plVar4 = plStack_18 + 1;
      *(int *)plVar4 = (int)*plVar4 + -1;
      UNLOCK();
      if ((int)*plVar4 == 0) {
        (**(code **)*plStack_18)(plStack_18);
        LOCK();
        piVar1 = (int *)((longlong)plStack_18 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plStack_18 + 8))(plStack_18);
        }
      }
    }
  }
  return uVar5;
}

