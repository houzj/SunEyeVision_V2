
void FUN_1805e56a0(undefined8 param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined4 uVar7;
  longlong *plVar8;
  longlong *plVar9;
  longlong *plStack_20;
  undefined8 uStack_18;
  
  uStack_18 = 0;
  plStack_20 = (longlong *)FUN_18058c5d0(param_1,0,0);
  FUN_1805dd720(param_1,&plStack_20);
  plVar9 = plStack_20;
  for (plVar8 = (longlong *)*plStack_20; plVar8 != plVar9; plVar8 = (longlong *)*plVar8) {
    iVar6 = (**(code **)(*(longlong *)(plVar8[2] + 0x218) + 0x10))();
    if ((iVar6 != 0) && (cVar5 = FUN_18057a5b0(4), cVar5 != '\0')) {
      plVar3 = (longlong *)plVar8[2];
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        uRam0000000180879368 = 0;
        uRam0000000180879370 = 0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      uVar7 = (**(code **)(*plVar3 + 0xf0))(plVar3);
      FUN_18057a4b0(0x180879360,4,&UNK_1807d8e30,&UNK_1807d8e58,0x159a,uVar7);
    }
  }
  plVar8 = (longlong *)*plVar9;
  *plVar9 = (longlong)plVar9;
  plVar9[1] = (longlong)plVar9;
  if (plVar8 != plVar9) {
    do {
      plVar3 = (longlong *)*plVar8;
      plVar4 = (longlong *)plVar8[3];
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar4 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        plVar9 = plStack_20;
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          plVar9 = plStack_20;
          if (*piVar2 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
            plVar9 = plStack_20;
          }
        }
      }
      __3_YAXPEAX_Z(plVar8);
      plVar8 = plVar3;
    } while (plVar3 != plVar9);
  }
                    /* WARNING: Could not recover jumptable at 0x0001805e5836. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(plVar9);
  return;
}

