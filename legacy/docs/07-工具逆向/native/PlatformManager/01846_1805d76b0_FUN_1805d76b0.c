
undefined8 FUN_1805d76b0(undefined8 param_1,undefined4 param_2,undefined4 param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  longlong **pplVar5;
  undefined8 uVar6;
  undefined4 uVar7;
  longlong *plStack_80;
  longlong *plStack_78;
  longlong *plStack_70;
  longlong *plStack_68;
  longlong *plStack_60;
  longlong *plStack_58;
  longlong *plStack_50;
  longlong *plStack_48;
  undefined1 auStack_40 [8];
  longlong *plStack_38;
  undefined1 auStack_30 [8];
  longlong *plStack_28;
  
  plStack_50 = (longlong *)0x0;
  plStack_48 = (longlong *)0x0;
  plStack_60 = (longlong *)0x0;
  plStack_58 = (longlong *)0x0;
  pplVar5 = (longlong **)FUN_1805d6520(0,auStack_40);
  plStack_80 = (longlong *)0x0;
  plStack_78 = (longlong *)0x0;
  uVar6 = 0;
  if (&plStack_80 != pplVar5) {
    plStack_78 = pplVar5[1];
    pplVar5[1] = (longlong *)0x0;
    plStack_80 = *pplVar5;
    *pplVar5 = (longlong *)0x0;
  }
  plStack_48 = plStack_78;
  plStack_50 = plStack_80;
  if (plStack_38 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_38 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_38)(plStack_38);
      LOCK();
      piVar2 = (int *)((longlong)plStack_38 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_38 + 8))(plStack_38);
      }
    }
  }
  if (plStack_80 == (longlong *)0x0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      uVar7 = 0x5b0;
      param_2 = param_3;
code_r0x0001805d781e:
      FUN_18057a4b0(uVar6,4,&UNK_1807d5fb0,&UNK_1807d5fe8,uVar7,param_2);
    }
  }
  else {
    pplVar5 = (longlong **)FUN_1805d6520(param_1,auStack_30,param_2);
    plStack_70 = (longlong *)0x0;
    plStack_68 = (longlong *)0x0;
    if (&plStack_70 != pplVar5) {
      plStack_68 = pplVar5[1];
      pplVar5[1] = (longlong *)0x0;
      plStack_70 = *pplVar5;
      *pplVar5 = (longlong *)0x0;
    }
    plStack_60 = plStack_70;
    plStack_58 = plStack_68;
    if (plStack_28 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_28 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_28)(plStack_28);
        LOCK();
        piVar2 = (int *)((longlong)plStack_28 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_28 + 8))(plStack_28);
        }
      }
    }
    plVar1 = plStack_70;
    if (plStack_70 != (longlong *)0x0) {
      (**(code **)(*plStack_80 + 200))(plStack_80,param_2);
      (**(code **)(*plVar1 + 0xd0))(plVar1,param_3);
      goto code_r0x0001805d7860;
    }
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      uVar7 = 0x5b7;
      goto code_r0x0001805d781e;
    }
  }
  uVar6 = 0xe0000001;
code_r0x0001805d7860:
  plVar1 = plStack_58;
  if (plStack_58 != (longlong *)0x0) {
    LOCK();
    plVar3 = plStack_58 + 1;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)*plVar3 == 0) {
      (**(code **)*plStack_58)(plStack_58);
      LOCK();
      piVar2 = (int *)((longlong)plVar1 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_58 + 8))();
      }
    }
  }
  plVar1 = plStack_78;
  if (plStack_78 != (longlong *)0x0) {
    LOCK();
    plVar3 = plStack_78 + 1;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)*plVar3 == 0) {
      (**(code **)*plStack_78)(plStack_78);
      LOCK();
      piVar2 = (int *)((longlong)plVar1 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_78 + 8))();
      }
    }
  }
  return uVar6;
}

