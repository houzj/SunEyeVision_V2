
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805ecb70(longlong param_1,int param_2)

{
  int *piVar1;
  longlong *plVar2;
  char cVar3;
  int iVar4;
  undefined4 uVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  longlong lVar8;
  longlong *plVar9;
  undefined1 auStack_d8 [32];
  undefined4 uStack_b8;
  int iStack_b0;
  longlong *plStack_a8;
  undefined8 uStack_a0;
  longlong lStack_98;
  longlong *plStack_90;
  longlong *plStack_88;
  longlong *plStack_80;
  undefined1 auStack_78 [8];
  longlong *plStack_70;
  undefined8 uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  undefined8 uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  iVar4 = FUN_1805ebfb0();
  if ((iVar4 != 0) && (cVar3 = FUN_18057a5b0(4), cVar3 != '\0')) {
    uVar6 = FUN_18057a310();
    uStack_b8 = 0x1cad;
    iStack_b0 = iVar4;
    FUN_18057a4b0(uVar6,4,&UNK_1807da788,&UNK_1807da618);
  }
  if (param_2 - 0x18a88U < 4000) {
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    puVar7 = (undefined8 *)FUN_1805a8080(0x180879460,auStack_78);
    lVar8 = (**(code **)(*(longlong *)*puVar7 + 0x60))();
    if (plStack_70 != (longlong *)0x0) {
      LOCK();
      plVar9 = plStack_70 + 1;
      *(int *)plVar9 = (int)*plVar9 + -1;
      UNLOCK();
      if ((int)*plVar9 == 0) {
        (**(code **)*plStack_70)(plStack_70);
        LOCK();
        piVar1 = (int *)((longlong)plStack_70 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plStack_70 + 8))(plStack_70);
        }
      }
    }
  }
  else {
    lVar8 = param_1 + 0x7d490;
  }
  if (lVar8 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_b8 = 0x1cbd;
      FUN_18057a4b0(uVar6,4,&UNK_1807da768,&UNK_1807da618);
    }
  }
  else {
    plStack_a8 = (longlong *)0x0;
    uStack_a0 = 0;
    plStack_a8 = (longlong *)FUN_1805a18b0();
    FUN_18069a3d0(lVar8,param_2,&plStack_a8);
    uStack_48 = 0xf;
    uStack_50 = 0;
    uStack_60 = 0;
    FUN_180577de0(&uStack_60,&UNK_1807c90ad,0);
    FUN_1805d6520(param_1,&plStack_88,param_2);
    if (plStack_88 == (longlong *)0x0) {
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_b8 = 0x1cca;
        iStack_b0 = param_2;
        FUN_18057a4b0(uVar6,4,&UNK_1807da6b8,&UNK_1807da618);
      }
    }
    else {
      uVar5 = (**(code **)(*plStack_88 + 0xf0))();
      FUN_1805dd580(param_1,&lStack_98,uVar5);
      plVar9 = (longlong *)*plStack_a8;
      if (plVar9 != plStack_a8) {
        do {
          if ((param_2 != (int)plVar9[2]) && (FUN_180698490(lVar8), lStack_98 != 0)) {
            FUN_1806a38f0(lStack_98,(int)plVar9[2]);
          }
          plVar9 = (longlong *)*plVar9;
        } while (plVar9 != plStack_a8);
      }
      FUN_1805d5b20(param_1,param_2,lVar8);
      FUN_180698490(lVar8,param_2);
      if (3999 < param_2 - 0x18a88U) {
        FUN_1805f49e0(param_1,param_2,&plStack_a8);
      }
      plVar9 = plStack_90;
      if (plStack_90 != (longlong *)0x0) {
        LOCK();
        plVar2 = plStack_90 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)*plVar2 == 0) {
          (**(code **)*plStack_90)(plStack_90);
          LOCK();
          piVar1 = (int *)((longlong)plVar9 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plStack_90 + 8))();
          }
        }
      }
    }
    plVar9 = plStack_80;
    if (plStack_80 != (longlong *)0x0) {
      LOCK();
      plVar2 = plStack_80 + 1;
      *(int *)plVar2 = (int)*plVar2 + -1;
      UNLOCK();
      if ((int)*plVar2 == 0) {
        (**(code **)*plStack_80)(plStack_80);
        LOCK();
        piVar1 = (int *)((longlong)plVar9 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plStack_80 + 8))();
        }
      }
    }
    if (0xf < uStack_48) {
      __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
    }
    uStack_48 = 0xf;
    uStack_50 = 0;
    uStack_60 = 0;
    plVar9 = (longlong *)*plStack_a8;
    *plStack_a8 = (longlong)plStack_a8;
    plStack_a8[1] = (longlong)plStack_a8;
    uStack_a0 = 0;
    if (plVar9 != plStack_a8) {
      do {
        plVar9 = (longlong *)*plVar9;
        __3_YAXPEAX_Z();
      } while (plVar9 != plStack_a8);
    }
    __3_YAXPEAX_Z(plStack_a8);
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_d8);
  return;
}

