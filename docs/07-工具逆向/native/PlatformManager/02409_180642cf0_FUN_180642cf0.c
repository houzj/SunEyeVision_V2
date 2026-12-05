
undefined8 FUN_180642cf0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined1 *param_4)

{
  int *piVar1;
  int iVar2;
  longlong *plVar3;
  longlong lVar4;
  longlong lVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  longlong *plVar8;
  longlong *plVar9;
  undefined8 uStackX_10;
  undefined8 uStackX_18;
  undefined1 *puStackX_20;
  undefined8 uStack0000000000000028;
  undefined4 uStack_b8;
  undefined4 uStack_b4;
  undefined4 uStack_b0;
  undefined4 uStack_ac;
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined8 auStack_98 [2];
  longlong *plStack_88;
  undefined1 auStack_80 [8];
  longlong *plStack_78;
  undefined8 uStack_70;
  undefined1 auStack_68 [8];
  longlong *plStack_60;
  undefined1 auStack_58 [8];
  longlong *plStack_50;
  undefined1 auStack_48 [24];
  undefined8 *puStack_30;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_a0 = 10;
  auStack_98[0] = 0x1400000;
  uStack_a8 = 0x800;
  uStack0000000000000028 = 1;
  uStackX_10 = param_2;
  uStackX_18 = param_3;
  puStackX_20 = param_4;
  uVar6 = FUN_1806481e0(auStack_58,&uStackX_18,auStack_98,&uStack_a0);
  FUN_180581950(param_1 + 0x18,uVar6);
  if (plStack_50 != (longlong *)0x0) {
    LOCK();
    plVar3 = plStack_50 + 1;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)*plVar3 == 0) {
      (**(code **)*plStack_50)(plStack_50);
      LOCK();
      piVar1 = (int *)((longlong)plStack_50 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plStack_50 + 8))(plStack_50);
      }
    }
  }
  if (*(longlong *)(param_1 + 0x18) == 0) {
    uStack_ac = 0xe0000203;
    func_0x0001807464e2(&uStack_ac,&UNK_18084e4a8);
  }
  uVar6 = FUN_1806482f0(auStack_80,&uStack_a8,&stack0x00000028);
  FUN_180581950(param_1 + 0x28,uVar6);
  if (plStack_78 != (longlong *)0x0) {
    LOCK();
    plVar3 = plStack_78 + 1;
    lVar4 = *plVar3;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)lVar4 == 1) {
      (**(code **)*plStack_78)(plStack_78);
      LOCK();
      piVar1 = (int *)((longlong)plStack_78 + 0xc);
      iVar2 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (iVar2 == 1) {
        (**(code **)(*plStack_78 + 8))(plStack_78);
      }
    }
  }
  if (*(longlong *)(param_1 + 0x28) == 0) {
    uStack_b0 = 0xe0000203;
    func_0x0001807464e2(&uStack_b0,&UNK_18084e4a8);
  }
  puStackX_20 = auStack_48;
  puStack_30 = (undefined8 *)0x0;
  puVar7 = (undefined8 *)__2_YAPEAX_K_Z(0x20);
  if (puVar7 == (undefined8 *)0x0) {
    puVar7 = (undefined8 *)__Xbad_alloc_std__YAXXZ();
  }
  *puVar7 = &UNK_1807e49a8;
  puVar7[1] = &UNK_180643150;
  puVar7[2] = param_1;
  puStack_30 = puVar7;
  FUN_180642350(*(undefined8 *)(param_1 + 0x28),auStack_48);
  puStackX_20 = (undefined1 *)CONCAT44(puStackX_20._4_4_,1);
  plVar8 = (longlong *)
           FUN_1806483b0(auStack_68,&uStackX_10,param_1 + 0x18,param_1 + 0x28,&puStackX_20);
  lVar4 = *plVar8;
  plVar3 = (longlong *)plVar8[1];
  *plVar8 = 0;
  plVar8[1] = 0;
  if (plStack_60 != (longlong *)0x0) {
    LOCK();
    plVar8 = plStack_60 + 1;
    lVar5 = *plVar8;
    *(int *)plVar8 = (int)*plVar8 + -1;
    UNLOCK();
    if ((int)lVar5 == 1) {
      (**(code **)*plStack_60)(plStack_60);
      LOCK();
      piVar1 = (int *)((longlong)plStack_60 + 0xc);
      iVar2 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (iVar2 == 1) {
        (**(code **)(*plStack_60 + 8))(plStack_60);
      }
    }
  }
  plVar8 = plVar3;
  if (lVar4 == 0) {
    uStack_b8 = 0xe0000203;
    plVar8 = (longlong *)&uStack_b8;
    func_0x0001807464e2(plVar8,&UNK_18084e4a8);
  }
  plVar9 = (longlong *)0x0;
  if (plVar8 != (longlong *)0x0) {
    LOCK();
    *(int *)(plVar8 + 1) = (int)plVar8[1] + 1;
    UNLOCK();
    plVar9 = plVar3;
  }
  plVar8 = *(longlong **)(param_1 + 0x10);
  plStack_88 = plVar8;
  *(longlong **)(param_1 + 0x10) = plVar9;
  *(longlong *)(param_1 + 8) = lVar4;
  if (plVar8 != (longlong *)0x0) {
    LOCK();
    plVar9 = plVar8 + 1;
    lVar4 = *plVar9;
    *(int *)plVar9 = (int)*plVar9 + -1;
    UNLOCK();
    plVar9 = plVar3;
    if ((int)lVar4 == 1) {
      (**(code **)*plVar8)(plVar8);
      LOCK();
      piVar1 = (int *)((longlong)plVar8 + 0xc);
      iVar2 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (iVar2 == 1) {
        (**(code **)(*plStack_88 + 8))();
      }
    }
  }
  if (*(longlong *)(param_1 + 8) == 0) {
    uStack_b4 = 0xe0000203;
    plVar9 = (longlong *)&uStack_b4;
    func_0x0001807464e2(plVar9,&UNK_18084e4a8);
  }
  if (plVar9 != (longlong *)0x0) {
    LOCK();
    plVar9 = plVar9 + 1;
    lVar4 = *plVar9;
    *(int *)plVar9 = (int)*plVar9 + -1;
    UNLOCK();
    if ((int)lVar4 == 1) {
      (**(code **)*plVar3)(plVar3);
      LOCK();
      piVar1 = (int *)((longlong)plVar3 + 0xc);
      iVar2 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (iVar2 == 1) {
        (**(code **)(*plVar3 + 8))();
      }
    }
  }
  return 0;
}

