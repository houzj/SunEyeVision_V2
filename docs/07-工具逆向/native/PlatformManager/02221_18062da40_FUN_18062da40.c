
void FUN_18062da40(void)

{
  int *piVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  longlong *plVar7;
  longlong *plVar8;
  longlong *plStack_30;
  undefined8 uStack_28;
  undefined1 auStack_20 [8];
  longlong *plStack_18;
  
  if ((uRam0000000180879578 & 1) == 0) {
    uRam0000000180879578 = uRam0000000180879578 | 1;
    FUN_1805a6e80();
    FUN_180745c88(&UNK_18075e9f0);
  }
  puVar5 = (undefined8 *)FUN_1805a8080(0x180879460,auStack_20);
  uVar6 = (**(code **)(*(longlong *)*puVar5 + 0x60))();
  FUN_18069aa10(uVar6);
  if (plStack_18 != (longlong *)0x0) {
    LOCK();
    plVar7 = plStack_18 + 1;
    *(int *)plVar7 = (int)*plVar7 + -1;
    UNLOCK();
    if ((int)*plVar7 == 0) {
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
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_18069aa10(0x1808f6a10);
  uStack_28 = 0;
  plStack_30 = (longlong *)FUN_18058c5d0();
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_1805dd720(0x180879580,&plStack_30);
  for (plVar7 = (longlong *)*plStack_30; plVar7 != plStack_30; plVar7 = (longlong *)*plVar7) {
    *(undefined1 *)(plVar7[2] + 0x1d0) = 0;
  }
  plVar7 = (longlong *)*plStack_30;
  *plStack_30 = (longlong)plStack_30;
  plStack_30[1] = (longlong)plStack_30;
  plVar8 = plStack_30;
  if (plVar7 != plStack_30) {
    do {
      plVar3 = (longlong *)*plVar7;
      plVar4 = (longlong *)plVar7[3];
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar4 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        plVar8 = plStack_30;
        if ((int)*plVar2 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar1 = (int *)((longlong)plVar4 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar8 = plStack_30;
          if (*piVar1 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
            plVar8 = plStack_30;
          }
        }
      }
      __3_YAXPEAX_Z(plVar7);
      plVar7 = plVar3;
    } while (plVar3 != plVar8);
  }
                    /* WARNING: Could not recover jumptable at 0x00018062dbd8. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(plVar8);
  return;
}

