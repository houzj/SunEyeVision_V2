
undefined8 FUN_1805d72a0(undefined8 param_1,int param_2,int param_3)

{
  longlong *plVar1;
  longlong *plVar2;
  int *piVar3;
  char cVar4;
  undefined8 uVar5;
  longlong **pplVar6;
  undefined8 uVar7;
  undefined4 uVar8;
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
  if (param_2 == param_3) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807d5e60,&UNK_1807d5e98,0x570,param_2,param_3);
    }
  }
  else {
    pplVar6 = (longlong **)FUN_1805d6520(0,auStack_40,param_2);
    plStack_70 = (longlong *)0x0;
    plStack_68 = (longlong *)0x0;
    uVar5 = 0;
    if (&plStack_70 != pplVar6) {
      plStack_68 = pplVar6[1];
      pplVar6[1] = (longlong *)0x0;
      plStack_70 = *pplVar6;
      *pplVar6 = (longlong *)0x0;
    }
    plStack_60 = plStack_70;
    plStack_58 = plStack_68;
    if (plStack_38 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_38 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_38)(plStack_38);
        LOCK();
        piVar3 = (int *)((longlong)plStack_38 + 0xc);
        *piVar3 = *piVar3 + -1;
        UNLOCK();
        if (*piVar3 == 0) {
          (**(code **)(*plStack_38 + 8))(plStack_38);
        }
      }
    }
    if (plStack_70 == (longlong *)0x0) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar5 = FUN_18057a310();
        uVar8 = 0x576;
        param_3 = param_2;
code_r0x0001805d7432:
        FUN_18057a4b0(uVar5,4,&UNK_1807d5e30,&UNK_1807d5e98,uVar8,param_3);
      }
    }
    else {
      uVar7 = FUN_1805d6520(param_1,auStack_30,param_3);
      FUN_180581950(&plStack_50,uVar7);
      if (plStack_28 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_28 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_28)(plStack_28);
          LOCK();
          piVar3 = (int *)((longlong)plStack_28 + 0xc);
          *piVar3 = *piVar3 + -1;
          UNLOCK();
          if (*piVar3 == 0) {
            (**(code **)(*plStack_28 + 8))(plStack_28);
          }
        }
      }
      if (plStack_50 != (longlong *)0x0) {
        (**(code **)(*plStack_50 + 0xb8))(plStack_50,param_2);
        (**(code **)(*plStack_70 + 0xc0))(plStack_70,param_3);
        goto code_r0x0001805d7471;
      }
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar5 = FUN_18057a310();
        uVar8 = 0x57d;
        goto code_r0x0001805d7432;
      }
    }
  }
  uVar5 = 0xe0000001;
code_r0x0001805d7471:
  plVar1 = plStack_58;
  if (plStack_58 != (longlong *)0x0) {
    LOCK();
    plVar2 = plStack_58 + 1;
    *(int *)plVar2 = (int)*plVar2 + -1;
    UNLOCK();
    if ((int)*plVar2 == 0) {
      (**(code **)*plStack_58)(plStack_58);
      LOCK();
      piVar3 = (int *)((longlong)plVar1 + 0xc);
      *piVar3 = *piVar3 + -1;
      UNLOCK();
      if (*piVar3 == 0) {
        (**(code **)(*plStack_58 + 8))();
      }
    }
  }
  plVar1 = plStack_48;
  if (plStack_48 != (longlong *)0x0) {
    LOCK();
    plVar2 = plStack_48 + 1;
    *(int *)plVar2 = (int)*plVar2 + -1;
    UNLOCK();
    if ((int)*plVar2 == 0) {
      (**(code **)*plStack_48)(plStack_48);
      LOCK();
      piVar3 = (int *)((longlong)plVar1 + 0xc);
      *piVar3 = *piVar3 + -1;
      UNLOCK();
      if (*piVar3 == 0) {
        (**(code **)(*plStack_48 + 8))();
      }
    }
  }
  return uVar5;
}

