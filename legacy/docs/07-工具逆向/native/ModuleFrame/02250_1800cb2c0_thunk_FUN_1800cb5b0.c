
void thunk_FUN_1800cb5b0(longlong param_1,int param_2)

{
  int *piVar1;
  char cVar2;
  longlong *plVar3;
  void *pvVar4;
  int iVar5;
  undefined8 uVar6;
  longlong *plVar7;
  void **ppvVar8;
  void *pvVar9;
  undefined8 **ppuVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  longlong lVar13;
  undefined8 *puVar14;
  undefined8 *puVar15;
  undefined8 *puVar16;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar17;
  int aiStackX_10 [2];
  longlong lStackX_18;
  undefined8 *puStackX_20;
  longlong lStack_108;
  longlong *plStack_100;
  undefined8 uStack_f8;
  longlong *plStack_f0;
  void *pvStack_e8;
  void *pvStack_e0;
  undefined4 uStack_d8;
  void *pvStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  longlong *plStack_b8;
  void *apvStack_b0 [2];
  undefined8 *puStack_a0;
  int *piStack_98;
  longlong lStack_90;
  undefined8 *apuStack_88 [2];
  longlong *plStack_78;
  longlong *plStack_68;
  undefined8 uStack_60;
  undefined1 auStack_58 [16];
  longlong *plStack_48;
  undefined1 auStack_40 [32];
  
  uStack_60 = 0xfffffffffffffffe;
  lStack_90 = param_1 + 0x58;
  aiStackX_10[0] = param_2;
  iVar5 = _Mtx_lock();
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  FUN_18009ac40(param_1 + 8,&lStackX_18,aiStackX_10);
  if (lStackX_18 == *(longlong *)(param_1 + 8)) {
    puStackX_20 = operator_new(0x150);
    if (puStackX_20 == (undefined8 *)0x0) {
      uVar6 = 0;
    }
    else {
      uVar6 = FUN_1800f4900(puStackX_20);
    }
    lStack_108 = 0;
    plStack_100 = (longlong *)0x0;
    FUN_1800d1010(&lStack_108,uVar6);
    lVar13 = lStack_108;
    *(int *)(lStack_108 + 0x104) = aiStackX_10[0];
    plVar7 = (longlong *)FUN_1800cf2f0(param_1 + 8,aiStackX_10);
    if (plStack_100 != (longlong *)0x0) {
      LOCK();
      *(int *)(plStack_100 + 1) = (int)plStack_100[1] + 1;
      UNLOCK();
      lVar13 = lStack_108;
    }
    plVar3 = (longlong *)plVar7[1];
    plVar7[1] = (longlong)plStack_100;
    *plVar7 = lVar13;
    uVar17 = extraout_XMM0_Da;
    plStack_78 = plVar3;
    if (plVar3 != (longlong *)0x0) {
      LOCK();
      plVar7 = plVar3 + 1;
      *(int *)plVar7 = (int)*plVar7 + -1;
      UNLOCK();
      if ((int)*plVar7 == 0) {
        uVar17 = (**(code **)*plVar3)(plVar3);
        LOCK();
        piVar1 = (int *)((longlong)plVar3 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          uVar17 = (**(code **)(*plStack_78 + 8))();
        }
      }
    }
    pvStack_d0 = (void *)0x0;
    uStack_c8 = 0;
    pvStack_d0 = (void *)FUN_18009af20(uVar17,0,0);
    FUN_1800cfcf0(apvStack_b0,&pvStack_d0);
    FUN_1800cfcf0(&pvStack_e8,apvStack_b0);
    uStack_d8 = DAT_1802a6680;
    ppvVar8 = (void **)FUN_1800cf480(param_1 + 0x60,aiStackX_10);
    if (ppvVar8 != &pvStack_e8) {
      FUN_1800cfd50(ppvVar8);
      pvVar9 = *ppvVar8;
      *ppvVar8 = pvStack_e8;
      pvVar4 = ppvVar8[1];
      ppvVar8[1] = pvStack_e0;
      pvStack_e8 = pvVar9;
      pvStack_e0 = pvVar4;
    }
    *(undefined4 *)(ppvVar8 + 2) = uStack_d8;
    FUN_1800cfd50(&pvStack_e8);
    operator_delete(pvStack_e8);
    FUN_1800cfd50(apvStack_b0);
    operator_delete(apvStack_b0[0]);
    FUN_1800cfd50(&pvStack_d0);
    operator_delete(pvStack_d0);
    pvVar9 = operator_new(8);
    if (pvVar9 == (void *)0x0) {
      pvVar9 = (void *)0x0;
    }
    else {
      iVar5 = _Mtx_init(pvVar9,2);
      if (iVar5 != 0) {
        std::_Throw_C_error(iVar5);
      }
    }
    uStack_c0 = 0;
    plStack_b8 = (longlong *)0x0;
    FUN_1800b5350(&uStack_c0,pvVar9);
    uVar6 = FUN_180091a60(auStack_58,aiStackX_10,&uStack_c0);
    FUN_1800b53c0(param_1 + 0x88,uVar6);
    FUN_180085de0(param_1 + 0x88,auStack_40);
    if (plStack_48 != (longlong *)0x0) {
      LOCK();
      plVar7 = plStack_48 + 1;
      lVar13 = *plVar7;
      *(int *)plVar7 = (int)*plVar7 + -1;
      UNLOCK();
      if ((int)lVar13 == 1) {
        (**(code **)*plStack_48)(plStack_48);
        LOCK();
        piVar1 = (int *)((longlong)plStack_48 + 0xc);
        iVar5 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar5 == 1) {
          (**(code **)(*plStack_48 + 8))(plStack_48);
        }
      }
    }
    plVar7 = plStack_b8;
    if (plStack_b8 != (longlong *)0x0) {
      LOCK();
      plVar3 = plStack_b8 + 1;
      lVar13 = *plVar3;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)lVar13 == 1) {
        (**(code **)*plStack_b8)(plStack_b8);
        LOCK();
        piVar1 = (int *)((longlong)plVar7 + 0xc);
        iVar5 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar5 == 1) {
          (**(code **)(*plStack_b8 + 8))();
        }
      }
    }
    plVar7 = plStack_100;
    if (plStack_100 != (longlong *)0x0) {
      LOCK();
      plVar3 = plStack_100 + 1;
      lVar13 = *plVar3;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)lVar13 == 1) {
        (**(code **)*plStack_100)(plStack_100);
        LOCK();
        piVar1 = (int *)((longlong)plVar7 + 0xc);
        iVar5 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar5 == 1) {
          (**(code **)(*plStack_100 + 8))();
        }
      }
    }
  }
  puVar12 = (undefined8 *)0x0;
  puVar11 = *(undefined8 **)(param_1 + 0x48);
  cVar2 = *(char *)((longlong)puVar11[1] + 0x19);
  puVar16 = puVar11;
  puVar15 = (undefined8 *)puVar11[1];
  while (cVar2 == '\0') {
    if (*(int *)(puVar15 + 4) < aiStackX_10[0]) {
      puVar14 = (undefined8 *)puVar15[2];
      puVar15 = puVar16;
    }
    else {
      puVar14 = (undefined8 *)*puVar15;
    }
    puVar16 = puVar15;
    puVar15 = puVar14;
    cVar2 = *(char *)((longlong)puVar14 + 0x19);
  }
  if ((puVar16 == puVar11) || (aiStackX_10[0] < *(int *)(puVar16 + 4))) {
    puStack_a0 = puVar11;
    ppuVar10 = &puStack_a0;
  }
  else {
    ppuVar10 = &puStackX_20;
    puStackX_20 = puVar16;
  }
  if (*ppuVar10 == *(undefined8 **)(param_1 + 0x48)) {
    puVar11 = operator_new(0x28);
    if (puVar11 != (undefined8 *)0x0) {
      *puVar11 = 0;
      puVar11[1] = 0;
      *(undefined4 *)(puVar11 + 2) = 0;
      puVar11[3] = 0;
      puVar11[4] = 0;
      puVar12 = puVar11;
    }
    uStack_f8 = 0;
    plStack_f0 = (longlong *)0x0;
    FUN_1800d1080(&uStack_f8,puVar12);
    puVar11 = *(undefined8 **)(param_1 + 0x48);
    cVar2 = *(char *)((longlong)puVar11[1] + 0x19);
    puVar16 = puVar11;
    puVar15 = (undefined8 *)puVar11[1];
    while (cVar2 == '\0') {
      if (*(int *)(puVar15 + 4) < aiStackX_10[0]) {
        puVar12 = (undefined8 *)puVar15[2];
        puVar15 = puVar16;
      }
      else {
        puVar12 = (undefined8 *)*puVar15;
      }
      puVar16 = puVar15;
      puVar15 = puVar12;
      cVar2 = *(char *)((longlong)puVar12 + 0x19);
    }
    if ((puVar16 == puVar11) || (aiStackX_10[0] < *(int *)(puVar16 + 4))) {
      piStack_98 = aiStackX_10;
      lVar13 = FUN_180085750(param_1 + 0x48,aiStackX_10[0],&piStack_98);
      FUN_180085790(param_1 + 0x48,apuStack_88,puVar16,lVar13 + 0x20,lVar13);
      puVar16 = apuStack_88[0];
    }
    if (plStack_f0 != (longlong *)0x0) {
      LOCK();
      *(int *)(plStack_f0 + 1) = (int)plStack_f0[1] + 1;
      UNLOCK();
    }
    plVar7 = (longlong *)puVar16[6];
    puVar16[6] = plStack_f0;
    puVar16[5] = uStack_f8;
    plStack_68 = plVar7;
    if (plVar7 != (longlong *)0x0) {
      LOCK();
      plVar3 = plVar7 + 1;
      lVar13 = *plVar3;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)lVar13 == 1) {
        (**(code **)*plVar7)(plVar7);
        LOCK();
        piVar1 = (int *)((longlong)plVar7 + 0xc);
        iVar5 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar5 == 1) {
          (**(code **)(*plStack_68 + 8))();
        }
      }
    }
    plVar7 = plStack_f0;
    if (plStack_f0 != (longlong *)0x0) {
      LOCK();
      plVar3 = plStack_f0 + 1;
      lVar13 = *plVar3;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)lVar13 == 1) {
        (**(code **)*plStack_f0)(plStack_f0);
        LOCK();
        piVar1 = (int *)((longlong)plVar7 + 0xc);
        iVar5 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar5 == 1) {
          (**(code **)(*plStack_f0 + 8))();
        }
      }
    }
  }
  iVar5 = _Mtx_unlock(lStack_90);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  return;
}

