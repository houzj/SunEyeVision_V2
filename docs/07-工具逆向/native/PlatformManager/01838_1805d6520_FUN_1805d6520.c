
longlong * FUN_1805d6520(longlong param_1,longlong *param_2,int param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  longlong lVar6;
  longlong lStack_a8;
  longlong *plStack_a0;
  longlong lStack_98;
  longlong *plStack_90;
  longlong lStack_88;
  longlong *plStack_80;
  undefined4 uStack_78;
  longlong lStack_70;
  longlong *plStack_68;
  undefined1 auStack_60 [8];
  longlong *plStack_58;
  undefined1 auStack_50 [8];
  longlong *plStack_48;
  undefined1 auStack_40 [8];
  longlong *plStack_38;
  undefined1 auStack_30 [8];
  longlong *plStack_28;
  undefined8 uStack_20;
  undefined1 auStack_18 [8];
  longlong *plStack_10;
  
  uStack_20 = 0xfffffffffffffffe;
  uStack_78 = 0;
  lStack_a8 = 0;
  plStack_a0 = (longlong *)0x0;
  if ((param_3 - 0x18a88U < 4000) || (param_3 - 110000U < 10000)) {
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    puVar5 = (undefined8 *)FUN_1805a8080(0x180879460,auStack_18);
    uVar4 = (**(code **)(*(longlong *)*puVar5 + 0x60))();
    plVar3 = (longlong *)FUN_1806985d0(uVar4,auStack_30,param_3);
    lStack_88 = 0;
    plStack_80 = (longlong *)0x0;
    if (&lStack_88 != plVar3) {
      plStack_80 = (longlong *)plVar3[1];
      plVar3[1] = 0;
      lStack_88 = *plVar3;
      *plVar3 = 0;
    }
    lStack_a8 = lStack_88;
    plStack_a0 = plStack_80;
    if (plStack_28 != (longlong *)0x0) {
      LOCK();
      plVar3 = plStack_28 + 1;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)*plVar3 == 0) {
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
code_r0x0001805d67ee:
    if (plStack_10 != (longlong *)0x0) {
      LOCK();
      plVar3 = plStack_10 + 1;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)*plVar3 == 0) {
        (**(code **)*plStack_10)(plStack_10);
        LOCK();
        piVar2 = (int *)((longlong)plStack_10 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          lVar6 = *plStack_10;
          plStack_90 = plStack_10;
code_r0x0001805d680d:
          (**(code **)(lVar6 + 8))(plStack_90);
        }
      }
    }
  }
  else {
    if (param_3 == 70000) {
      if ((uRam0000000180976944 & 1) == 0) {
        uRam0000000180976944 = uRam0000000180976944 | 1;
        puRam0000000180976948 = &UNK_1807ecd40;
        uRam0000000180976950 = 0;
        uRam0000000180976958 = 0;
        FUN_180745c88(FUN_18075fac0);
      }
      plVar3 = (longlong *)FUN_1806b0e80(0x180976948,auStack_40);
      lStack_a8 = *plVar3;
      plStack_a0 = (longlong *)plVar3[1];
      *plVar3 = 0;
      plVar3[1] = 0;
      plStack_10 = plStack_38;
      lStack_70 = lStack_a8;
      plStack_68 = plStack_a0;
      goto code_r0x0001805d67ee;
    }
    if (0x3e6 < param_3 - 10000U) {
      if (((((param_3 - 27999U < 0xbb9) || (param_3 == 25999)) || (param_3 < 24000)) ||
          (0x84ce < param_3)) && (0xf9e < param_3 - 0x19a28U)) {
        uVar4 = FUN_1806985d0(param_1 + 0x7d490,auStack_50);
        FUN_180581950(&lStack_a8,uVar4);
        plStack_10 = plStack_48;
      }
      else {
        uVar4 = FUN_1805f8760(0,auStack_60);
        FUN_180581950(&lStack_a8,uVar4);
        plStack_10 = plStack_58;
      }
      goto code_r0x0001805d67ee;
    }
    FUN_1805dd580(0,&lStack_98);
    plVar3 = plStack_90;
    if (lStack_98 == 0) {
      *param_2 = 0;
      param_2[1] = 0;
      if (param_2 != &lStack_a8) {
        param_2[1] = 0;
        plStack_a0 = (longlong *)0x0;
        *param_2 = 0;
        lStack_a8 = 0;
      }
      if (plStack_90 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_90 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_90)(plStack_90);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_90 + 8))();
          }
        }
      }
      goto code_r0x0001805d6833;
    }
    if (plStack_90 != (longlong *)0x0) {
      LOCK();
      *(int *)(plStack_90 + 1) = (int)plStack_90[1] + 1;
      UNLOCK();
    }
    plStack_a0 = plStack_90;
    lStack_a8 = lStack_98;
    if (plStack_90 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_90 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 != 0) goto code_r0x0001805d6810;
      (**(code **)*plStack_90)(plStack_90);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 != 0) goto code_r0x0001805d6810;
      lVar6 = *plStack_90;
      goto code_r0x0001805d680d;
    }
  }
code_r0x0001805d6810:
  *param_2 = 0;
  param_2[1] = 0;
  if (param_2 != &lStack_a8) {
    param_2[1] = (longlong)plStack_a0;
    plStack_a0 = (longlong *)0x0;
    *param_2 = lStack_a8;
  }
code_r0x0001805d6833:
  plVar3 = plStack_a0;
  if (plStack_a0 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_a0 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_a0)(plStack_a0);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_a0 + 8))();
      }
    }
  }
  return param_2;
}

