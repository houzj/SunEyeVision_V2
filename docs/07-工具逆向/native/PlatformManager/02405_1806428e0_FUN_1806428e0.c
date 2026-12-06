
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806428e0(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 uVar4;
  undefined1 auStack_e8 [32];
  undefined1 uStack_c8;
  undefined7 uStack_c7;
  undefined8 uStack_b8;
  ulonglong uStack_b0;
  longlong lStack_a8;
  longlong *plStack_a0;
  undefined1 *puStack_98;
  longlong *plStack_90;
  undefined8 uStack_88;
  undefined *apuStack_80 [3];
  undefined1 auStack_68 [16];
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined *apuStack_48 [3];
  undefined1 auStack_30 [32];
  ulonglong uStack_10;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  FUN_180645720(param_1 + 0x78,&lStack_a8);
  if (lStack_a8 == 0) {
    uStack_b0 = 0xf;
    uStack_b8 = 0;
    uStack_c8 = 0;
    FUN_180577de0(&uStack_c8,&UNK_1807e3f88,0x2e);
    puStack_98 = &uStack_c8;
    __0exception_std__QEAA_XZ(apuStack_48);
    apuStack_48[0] = &UNK_1807e4a18;
    FUN_180581460(auStack_30,&uStack_c8);
    if (0xf < uStack_b0) {
      __3_YAXPEAX_Z(CONCAT71(uStack_c7,uStack_c8));
    }
    uStack_b0 = 0xf;
    uStack_b8 = 0;
    uStack_c8 = 0;
    __0exception_std__QEAA_AEBV01__Z(apuStack_80,apuStack_48);
    apuStack_80[0] = &UNK_1807e4a18;
    uStack_50 = 0xf;
    uStack_58 = 0;
    auStack_68[0] = 0;
    FUN_180577f30(auStack_68,auStack_30,0,0xffffffffffffffff);
    func_0x0001807464e2(apuStack_80,&UNK_18084e428);
  }
  else {
    uVar4 = FUN_1806456d0(param_1 + 0x68,&puStack_98);
    FUN_180641f10(lStack_a8,uVar4,*(undefined4 *)(param_1 + 0x88));
    if (plStack_90 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_90 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_90)(plStack_90);
        LOCK();
        piVar2 = (int *)((longlong)plStack_90 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_90 + 8))(plStack_90);
        }
      }
    }
    plVar1 = plStack_a0;
    if (plStack_a0 != (longlong *)0x0) {
      LOCK();
      plVar3 = plStack_a0 + 1;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)*plVar3 == 0) {
        (**(code **)*plStack_a0)(plStack_a0);
        LOCK();
        piVar2 = (int *)((longlong)plVar1 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_a0 + 8))();
        }
      }
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_e8);
  return;
}

