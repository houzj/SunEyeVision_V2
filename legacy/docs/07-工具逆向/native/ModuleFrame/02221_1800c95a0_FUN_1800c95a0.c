
undefined8 FUN_1800c95a0(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong *plVar4;
  char cVar5;
  undefined8 *puVar6;
  int iVar7;
  void *pvVar8;
  longlong lVar9;
  longlong lVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  int local_res8 [2];
  int local_res10 [2];
  void *local_res18;
  int *local_res20;
  undefined8 local_1e8;
  longlong *plStack_1e0;
  undefined8 local_1d8;
  longlong *plStack_1d0;
  undefined8 *local_1c8;
  void *local_1c0;
  void *local_1b8;
  undefined8 local_1b0;
  void *local_1a8;
  undefined8 uStack_1a0;
  undefined8 local_198;
  undefined8 local_190;
  undefined8 local_188;
  undefined4 local_180;
  int *local_178;
  undefined8 *local_170;
  void *local_168;
  undefined8 local_160;
  void *local_158;
  undefined8 uStack_150;
  undefined8 local_148;
  undefined8 local_140;
  undefined8 local_138;
  undefined4 local_130;
  undefined1 local_128 [8];
  undefined8 local_120;
  undefined1 local_118 [8];
  undefined1 local_110 [8];
  longlong *local_108;
  void *local_100 [2];
  void *local_f0;
  undefined8 uStack_e8;
  undefined8 local_e0;
  undefined1 local_c0 [8];
  longlong *local_b8;
  void *local_b0 [2];
  void *local_a0;
  undefined8 uStack_98;
  undefined8 local_90;
  _SYSTEM_INFO local_70;
  
  local_120 = 0xfffffffffffffffe;
  pvVar8 = operator_new(8);
  if (pvVar8 == (void *)0x0) {
    pvVar8 = (void *)0x0;
  }
  else {
    iVar7 = _Mtx_init(pvVar8,2);
    if (iVar7 != 0) {
      std::_Throw_C_error(iVar7);
    }
  }
  local_1d8 = 0;
  plStack_1d0 = (longlong *)0x0;
  FUN_1800b5350(&local_1d8,pvVar8);
  local_160 = 0;
  local_res18 = (void *)FUN_180091a10(&local_168,0,0);
  local_158 = (void *)0x0;
  local_148 = 0;
  local_130 = 0x3f800000;
  uStack_150 = 0;
  local_168 = local_res18;
  FUN_1800d0b40(&local_158,local_118,0,0x10,&local_res18);
  local_140 = 7;
  local_138 = 8;
  local_res8[0] = 10999;
  lVar9 = FUN_1800d0ed0(local_c0,&local_1d8,&local_168);
  plVar4 = (longlong *)(param_1 + 0x98);
  puVar6 = (undefined8 *)*plVar4;
  cVar5 = *(char *)((longlong)puVar6[1] + 0x19);
  puVar13 = puVar6;
  puVar12 = (undefined8 *)puVar6[1];
  while (cVar5 == '\0') {
    if (*(int *)(puVar12 + 4) < local_res8[0]) {
      puVar11 = (undefined8 *)puVar12[2];
      puVar12 = puVar13;
    }
    else {
      puVar11 = (undefined8 *)*puVar12;
    }
    puVar13 = puVar12;
    puVar12 = puVar11;
    cVar5 = *(char *)((longlong)puVar11 + 0x19);
  }
  if ((puVar13 == puVar6) || (local_res8[0] < *(int *)(puVar13 + 4))) {
    local_res20 = local_res8;
    lVar10 = FUN_1800d15f0(plVar4,puVar12,&local_res20);
    FUN_1800d1670(plVar4,&local_170,puVar13,lVar10 + 0x20,lVar10);
    puVar13 = local_170;
  }
  FUN_18001d870(puVar13 + 5,lVar9);
  if (puVar13 + 7 != (undefined8 *)(lVar9 + 0x10)) {
    FUN_1800d0a40();
  }
  if (local_a0 != (void *)0x0) {
    operator_delete(local_a0);
    local_a0 = (void *)0x0;
    uStack_98 = 0;
    local_90 = 0;
  }
  FUN_1800d0140(local_b0);
  operator_delete(local_b0[0]);
  if (local_b8 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_b8 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_b8)(local_b8);
      LOCK();
      piVar2 = (int *)((longlong)local_b8 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_b8 + 8))(local_b8);
      }
    }
  }
  if (local_158 != (void *)0x0) {
    operator_delete(local_158);
    local_158 = (void *)0x0;
    uStack_150 = 0;
    local_148 = 0;
  }
  FUN_1800d0140(&local_168);
  operator_delete(local_168);
  plVar1 = plStack_1d0;
  if (plStack_1d0 != (longlong *)0x0) {
    LOCK();
    plVar3 = plStack_1d0 + 1;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)*plVar3 == 0) {
      (**(code **)*plStack_1d0)(plStack_1d0);
      LOCK();
      piVar2 = (int *)((longlong)plVar1 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_1d0 + 8))();
      }
    }
  }
  pvVar8 = operator_new(8);
  if (pvVar8 == (void *)0x0) {
    pvVar8 = (void *)0x0;
  }
  else {
    iVar7 = _Mtx_init(pvVar8,2);
    if (iVar7 != 0) {
      std::_Throw_C_error(iVar7);
    }
  }
  local_1e8 = 0;
  plStack_1e0 = (longlong *)0x0;
  FUN_1800b5350(&local_1e8,pvVar8);
  local_1b0 = 0;
  local_1c0 = (void *)FUN_180091a10(&local_1b8,0,0);
  local_1a8 = (void *)0x0;
  local_198 = 0;
  local_180 = 0x3f800000;
  uStack_1a0 = 0;
  local_1b8 = local_1c0;
  FUN_1800d0b40(&local_1a8,local_128,0,0x10,&local_1c0);
  local_190 = 7;
  local_188 = 8;
  local_res10[0] = 100000;
  lVar9 = FUN_1800d0ed0(local_110,&local_1e8,&local_1b8);
  puVar6 = (undefined8 *)*plVar4;
  cVar5 = *(char *)((longlong)puVar6[1] + 0x19);
  puVar13 = puVar6;
  puVar12 = (undefined8 *)puVar6[1];
  while (cVar5 == '\0') {
    if (*(int *)(puVar12 + 4) < local_res10[0]) {
      puVar11 = (undefined8 *)puVar12[2];
      puVar12 = puVar13;
    }
    else {
      puVar11 = (undefined8 *)*puVar12;
    }
    puVar13 = puVar12;
    puVar12 = puVar11;
    cVar5 = *(char *)((longlong)puVar11 + 0x19);
  }
  if ((puVar13 == puVar6) || (local_res10[0] < *(int *)(puVar13 + 4))) {
    local_178 = local_res10;
    lVar10 = FUN_1800d15f0(plVar4,puVar12,&local_178);
    FUN_1800d1670(plVar4,&local_1c8,puVar13,lVar10 + 0x20,lVar10);
    puVar13 = local_1c8;
  }
  FUN_18001d870(puVar13 + 5,lVar9);
  if (puVar13 + 7 != (undefined8 *)(lVar9 + 0x10)) {
    FUN_1800d0a40();
  }
  if (local_f0 != (void *)0x0) {
    operator_delete(local_f0);
    local_f0 = (void *)0x0;
    uStack_e8 = 0;
    local_e0 = 0;
  }
  FUN_1800d0140(local_100);
  operator_delete(local_100[0]);
  if (local_108 != (longlong *)0x0) {
    LOCK();
    plVar4 = local_108 + 1;
    *(int *)plVar4 = (int)*plVar4 + -1;
    UNLOCK();
    if ((int)*plVar4 == 0) {
      (**(code **)*local_108)(local_108);
      LOCK();
      piVar2 = (int *)((longlong)local_108 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_108 + 8))(local_108);
      }
    }
  }
  if (local_1a8 != (void *)0x0) {
    operator_delete(local_1a8);
    local_1a8 = (void *)0x0;
    uStack_1a0 = 0;
    local_198 = 0;
  }
  FUN_1800d0140(&local_1b8);
  operator_delete(local_1b8);
  plVar4 = plStack_1e0;
  if (plStack_1e0 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_1e0 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_1e0)(plStack_1e0);
      LOCK();
      piVar2 = (int *)((longlong)plVar4 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_1e0 + 8))();
      }
    }
  }
  GetSystemInfo(&local_70);
  *(DWORD *)(param_1 + 0xa8) = local_70.dwPageSize;
  return CONCAT71((uint7)(uint3)(local_70.dwPageSize >> 8),1);
}

