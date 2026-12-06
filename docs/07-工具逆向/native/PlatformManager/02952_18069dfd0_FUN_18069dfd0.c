
undefined8 FUN_18069dfd0(longlong *param_1,int param_2,int param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  longlong *plVar6;
  longlong *plStack_30;
  undefined8 uStack_28;
  longlong *plStack_20;
  longlong *plStack_18;
  
  FUN_18058c540(param_4);
  uVar5 = 0;
  plStack_30 = (longlong *)0x0;
  uStack_28 = 0;
  plStack_30 = (longlong *)FUN_1805a18b0();
  if (param_2 == 1) {
    if (param_3 - 10000U < 999) {
      uVar4 = FUN_1805d32d0();
      FUN_1805f0da0(uVar4,param_3,param_4);
      goto code_r0x00018069e1c0;
    }
code_r0x00018069e17d:
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807ea408,&UNK_1807ea5f0,0x3c,param_2,param_3);
    }
  }
  else {
    if (param_2 != 0x14) goto code_r0x00018069e17d;
    plVar6 = (longlong *)*plStack_30;
    *plStack_30 = (longlong)plStack_30;
    plStack_30[1] = (longlong)plStack_30;
    uStack_28 = 0;
    if (plVar6 != plStack_30) {
      do {
        plVar6 = (longlong *)*plVar6;
        __3_YAXPEAX_Z();
      } while (plVar6 != plStack_30);
    }
    uVar4 = (**(code **)(*param_1 + 0x28))(param_1);
    FUN_1806985d0(uVar4,&plStack_20,param_3);
    if (plStack_20 != (longlong *)0x0) {
      (**(code **)(*plStack_20 + 0x128))(plStack_20,&plStack_30);
      uVar4 = (**(code **)(*param_1 + 0x28))(param_1);
      FUN_18069a5e0(uVar4,&plStack_30,param_4);
      plVar6 = plStack_18;
      if (plStack_18 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_18 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_18)(plStack_18);
          LOCK();
          piVar2 = (int *)((longlong)plVar6 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_18 + 8))();
          }
        }
      }
      goto code_r0x00018069e1c0;
    }
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807e9f90,&UNK_1807ea5f0,0x34,param_3);
    }
    plVar6 = plStack_18;
    if (plStack_18 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_18 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_18)(plStack_18);
        LOCK();
        piVar2 = (int *)((longlong)plVar6 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_18 + 8))();
        }
      }
    }
  }
  uVar5 = 0xe0000302;
code_r0x00018069e1c0:
  plVar6 = (longlong *)*plStack_30;
  *plStack_30 = (longlong)plStack_30;
  plStack_30[1] = (longlong)plStack_30;
  uStack_28 = 0;
  if (plVar6 != plStack_30) {
    do {
      plVar6 = (longlong *)*plVar6;
      __3_YAXPEAX_Z();
    } while (plVar6 != plStack_30);
  }
  __3_YAXPEAX_Z(plStack_30);
  return uVar5;
}

