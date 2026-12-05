
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180642730(longlong param_1,undefined8 param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 uVar4;
  undefined1 auStack_f8 [32];
  undefined1 uStack_d8;
  undefined7 uStack_d7;
  undefined8 uStack_c8;
  ulonglong uStack_c0;
  longlong lStack_b8;
  longlong *plStack_b0;
  undefined1 *puStack_a8;
  longlong *plStack_a0;
  undefined8 uStack_98;
  undefined *apuStack_90 [3];
  undefined1 auStack_78 [16];
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined *apuStack_58 [3];
  undefined1 auStack_40 [32];
  ulonglong uStack_20;
  
  uStack_98 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  FUN_180645720(param_1 + 0x78,&lStack_b8);
  if (lStack_b8 == 0) {
    uStack_c0 = 0xf;
    uStack_c8 = 0;
    uStack_d8 = 0;
    FUN_180577de0(&uStack_d8,&UNK_1807e3f58,0x2c);
    puStack_a8 = &uStack_d8;
    __0exception_std__QEAA_XZ(apuStack_58);
    apuStack_58[0] = &UNK_1807e4a18;
    FUN_180581460(auStack_40,&uStack_d8);
    if (0xf < uStack_c0) {
      __3_YAXPEAX_Z(CONCAT71(uStack_d7,uStack_d8));
    }
    uStack_c0 = 0xf;
    uStack_c8 = 0;
    uStack_d8 = 0;
    __0exception_std__QEAA_AEBV01__Z(apuStack_90,apuStack_58);
    apuStack_90[0] = &UNK_1807e4a18;
    uStack_60 = 0xf;
    uStack_68 = 0;
    auStack_78[0] = 0;
    FUN_180577f30(auStack_78,auStack_40,0,0xffffffffffffffff);
    func_0x0001807464e2(apuStack_90,&UNK_18084e428);
  }
  else {
    uVar4 = FUN_1806456d0(param_1 + 0x68,&puStack_a8);
    FUN_180641dc0(lStack_b8,uVar4,param_2,*(undefined4 *)(param_1 + 0x88));
    if (plStack_a0 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_a0 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_a0)(plStack_a0);
        LOCK();
        piVar2 = (int *)((longlong)plStack_a0 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_a0 + 8))(plStack_a0);
        }
      }
    }
    plVar1 = plStack_b0;
    if (plStack_b0 != (longlong *)0x0) {
      LOCK();
      plVar3 = plStack_b0 + 1;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)*plVar3 == 0) {
        (**(code **)*plStack_b0)(plStack_b0);
        LOCK();
        piVar2 = (int *)((longlong)plVar1 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_b0 + 8))();
        }
      }
    }
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_f8);
  return;
}

