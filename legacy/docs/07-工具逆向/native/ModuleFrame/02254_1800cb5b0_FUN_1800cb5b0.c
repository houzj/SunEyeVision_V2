
void FUN_1800cb5b0(longlong param_1,int param_2)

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
  int local_res10 [2];
  longlong local_res18;
  undefined8 *local_res20;
  longlong local_108;
  longlong *plStack_100;
  undefined8 local_f8;
  longlong *plStack_f0;
  void *local_e8;
  void *local_e0;
  undefined4 local_d8;
  void *local_d0;
  undefined8 local_c8;
  undefined8 local_c0;
  longlong *plStack_b8;
  void *local_b0 [2];
  undefined8 *local_a0;
  int *local_98;
  longlong local_90;
  undefined8 *local_88 [2];
  longlong *local_78;
  longlong *local_68;
  undefined8 local_60;
  undefined1 local_58 [16];
  longlong *local_48;
  undefined1 local_40 [32];
  
  local_60 = 0xfffffffffffffffe;
  local_90 = param_1 + 0x58;
  local_res10[0] = param_2;
  iVar5 = _Mtx_lock();
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  FUN_18009ac40(param_1 + 8,&local_res18,local_res10);
  if (local_res18 == *(longlong *)(param_1 + 8)) {
    local_res20 = operator_new(0x150);
    if (local_res20 == (undefined8 *)0x0) {
      uVar6 = 0;
    }
    else {
      uVar6 = FUN_1800f4900(local_res20);
    }
    local_108 = 0;
    plStack_100 = (longlong *)0x0;
    FUN_1800d1010(&local_108,uVar6);
    lVar13 = local_108;
    *(int *)(local_108 + 0x104) = local_res10[0];
    plVar7 = (longlong *)FUN_1800cf2f0(param_1 + 8,local_res10);
    if (plStack_100 != (longlong *)0x0) {
      LOCK();
      *(int *)(plStack_100 + 1) = (int)plStack_100[1] + 1;
      UNLOCK();
      lVar13 = local_108;
    }
    plVar3 = (longlong *)plVar7[1];
    plVar7[1] = (longlong)plStack_100;
    *plVar7 = lVar13;
    uVar17 = extraout_XMM0_Da;
    local_78 = plVar3;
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
          uVar17 = (**(code **)(*local_78 + 8))();
        }
      }
    }
    local_d0 = (void *)0x0;
    local_c8 = 0;
    local_d0 = (void *)FUN_18009af20(uVar17,0,0);
    FUN_1800cfcf0(local_b0,&local_d0);
    FUN_1800cfcf0(&local_e8,local_b0);
    local_d8 = DAT_1802a6680;
    ppvVar8 = (void **)FUN_1800cf480(param_1 + 0x60,local_res10);
    if (ppvVar8 != &local_e8) {
      FUN_1800cfd50(ppvVar8);
      pvVar9 = *ppvVar8;
      *ppvVar8 = local_e8;
      pvVar4 = ppvVar8[1];
      ppvVar8[1] = local_e0;
      local_e8 = pvVar9;
      local_e0 = pvVar4;
    }
    *(undefined4 *)(ppvVar8 + 2) = local_d8;
    FUN_1800cfd50(&local_e8);
    operator_delete(local_e8);
    FUN_1800cfd50(local_b0);
    operator_delete(local_b0[0]);
    FUN_1800cfd50(&local_d0);
    operator_delete(local_d0);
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
    local_c0 = 0;
    plStack_b8 = (longlong *)0x0;
    FUN_1800b5350(&local_c0,pvVar9);
    uVar6 = FUN_180091a60(local_58,local_res10,&local_c0);
    FUN_1800b53c0(param_1 + 0x88,uVar6);
    FUN_180085de0(param_1 + 0x88,local_40);
    if (local_48 != (longlong *)0x0) {
      LOCK();
      plVar7 = local_48 + 1;
      lVar13 = *plVar7;
      *(int *)plVar7 = (int)*plVar7 + -1;
      UNLOCK();
      if ((int)lVar13 == 1) {
        (**(code **)*local_48)(local_48);
        LOCK();
        piVar1 = (int *)((longlong)local_48 + 0xc);
        iVar5 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar5 == 1) {
          (**(code **)(*local_48 + 8))(local_48);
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
    if (*(int *)(puVar15 + 4) < local_res10[0]) {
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
  if ((puVar16 == puVar11) || (local_res10[0] < *(int *)(puVar16 + 4))) {
    local_a0 = puVar11;
    ppuVar10 = &local_a0;
  }
  else {
    ppuVar10 = &local_res20;
    local_res20 = puVar16;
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
    local_f8 = 0;
    plStack_f0 = (longlong *)0x0;
    FUN_1800d1080(&local_f8,puVar12);
    puVar11 = *(undefined8 **)(param_1 + 0x48);
    cVar2 = *(char *)((longlong)puVar11[1] + 0x19);
    puVar16 = puVar11;
    puVar15 = (undefined8 *)puVar11[1];
    while (cVar2 == '\0') {
      if (*(int *)(puVar15 + 4) < local_res10[0]) {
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
    if ((puVar16 == puVar11) || (local_res10[0] < *(int *)(puVar16 + 4))) {
      local_98 = local_res10;
      lVar13 = FUN_180085750(param_1 + 0x48,local_res10[0],&local_98);
      FUN_180085790(param_1 + 0x48,local_88,puVar16,lVar13 + 0x20,lVar13);
      puVar16 = local_88[0];
    }
    if (plStack_f0 != (longlong *)0x0) {
      LOCK();
      *(int *)(plStack_f0 + 1) = (int)plStack_f0[1] + 1;
      UNLOCK();
    }
    plVar7 = (longlong *)puVar16[6];
    puVar16[6] = plStack_f0;
    puVar16[5] = local_f8;
    local_68 = plVar7;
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
          (**(code **)(*local_68 + 8))();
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
  iVar5 = _Mtx_unlock(local_90);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  return;
}

