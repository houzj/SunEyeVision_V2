
void FUN_1805d7a60(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong *plVar4;
  char cVar5;
  undefined8 uVar6;
  longlong *plVar7;
  longlong *plVar8;
  longlong *plStack_20;
  undefined8 uStack_18;
  
  cVar5 = FUN_18057a5b0(2);
  if (cVar5 != '\0') {
    uVar6 = FUN_18057a310();
    FUN_18057a4b0(uVar6,2,&UNK_1807d6128,&UNK_1807d6148,0x5e5);
  }
  FUN_180699bd0(param_1 + 0x7d490);
  cVar5 = FUN_18057a5b0(2);
  if (cVar5 != '\0') {
    uVar6 = FUN_18057a310();
    FUN_18057a4b0(uVar6,2,&UNK_1807d6108,&UNK_1807d6148,0x5e7);
  }
  uStack_18 = 0;
  plStack_20 = (longlong *)FUN_18058c5d0();
  FUN_1805dd720(param_1,&plStack_20);
  plVar8 = plStack_20;
  for (plVar7 = (longlong *)*plStack_20; plVar7 != plVar8; plVar7 = (longlong *)*plVar7) {
    FUN_1806a39d0(plVar7[2]);
  }
  plVar7 = (longlong *)*plVar8;
  *plVar8 = (longlong)plVar8;
  plVar8[1] = (longlong)plVar8;
  if (plVar7 != plVar8) {
    do {
      plVar3 = (longlong *)*plVar7;
      plVar4 = (longlong *)plVar7[3];
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar4 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        plVar8 = plStack_20;
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          plVar8 = plStack_20;
          if (*piVar2 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
            plVar8 = plStack_20;
          }
        }
      }
      __3_YAXPEAX_Z(plVar7);
      plVar7 = plVar3;
    } while (plVar3 != plVar8);
  }
                    /* WARNING: Could not recover jumptable at 0x0001805d7ba6. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(plVar8);
  return;
}

