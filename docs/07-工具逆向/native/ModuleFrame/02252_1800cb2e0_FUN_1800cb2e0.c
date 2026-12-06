
void FUN_1800cb2e0(longlong param_1,int param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  int iVar7;
  undefined8 **ppuVar8;
  void *pvVar9;
  longlong lVar10;
  longlong lVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  undefined8 *local_res8;
  int local_res10 [2];
  undefined8 *local_res18;
  void *local_res20;
  undefined8 local_d8;
  longlong *plStack_d0;
  void *local_c8;
  undefined8 local_c0;
  void *local_b8;
  undefined8 uStack_b0;
  undefined8 local_a8;
  undefined8 local_a0;
  undefined8 local_98;
  undefined4 local_90;
  undefined8 local_88;
  undefined1 local_80 [8];
  undefined1 local_78 [8];
  longlong *local_70;
  void *local_68 [2];
  void *local_58;
  undefined8 uStack_50;
  undefined8 local_48;
  
  local_88 = 0xfffffffffffffffe;
  local_res10[0] = param_2;
  FUN_1800cb5b0();
  puVar5 = *(undefined8 **)(param_1 + 0x98);
  cVar4 = *(char *)((longlong)puVar5[1] + 0x19);
  puVar6 = puVar5;
  puVar13 = (undefined8 *)puVar5[1];
  while (cVar4 == '\0') {
    if (*(int *)(puVar13 + 4) < local_res10[0]) {
      puVar12 = (undefined8 *)puVar13[2];
      puVar13 = puVar6;
    }
    else {
      puVar12 = (undefined8 *)*puVar13;
    }
    puVar6 = puVar13;
    puVar13 = puVar12;
    cVar4 = *(char *)((longlong)puVar12 + 0x19);
  }
  if ((puVar6 == puVar5) || (local_res10[0] < *(int *)(puVar6 + 4))) {
    local_res18 = puVar5;
    ppuVar8 = &local_res18;
  }
  else {
    local_res8 = puVar6;
    ppuVar8 = &local_res8;
  }
  if (*ppuVar8 == *(undefined8 **)(param_1 + 0x98)) {
    pvVar9 = operator_new(8);
    if (pvVar9 == (void *)0x0) {
      pvVar9 = (void *)0x0;
    }
    else {
      iVar7 = _Mtx_init(pvVar9,2);
      if (iVar7 != 0) {
        std::_Throw_C_error(iVar7);
      }
    }
    local_d8 = 0;
    plStack_d0 = (longlong *)0x0;
    FUN_1800b5350(&local_d8,pvVar9);
    local_c0 = 0;
    local_res20 = (void *)FUN_180091a10(&local_c8,0,0);
    local_b8 = (void *)0x0;
    local_a8 = 0;
    local_90 = DAT_18023a6b8;
    uStack_b0 = 0;
    local_c8 = local_res20;
    FUN_1800d0b40(&local_b8,local_80,0,0x10,&local_res20);
    local_a0 = 7;
    local_98 = 8;
    lVar10 = FUN_1800d0ed0(local_78,&local_d8,&local_c8);
    lVar11 = FUN_1800cf7a0(param_1 + 0x98,local_res10);
    FUN_18001d870(lVar11,lVar10);
    if (lVar11 + 0x10 != lVar10 + 0x10) {
      FUN_1800d0a40();
    }
    if (local_58 != (void *)0x0) {
      operator_delete(local_58);
      local_58 = (void *)0x0;
      uStack_50 = 0;
      local_48 = 0;
    }
    FUN_1800d0140(local_68);
    operator_delete(local_68[0]);
    if (local_70 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_70 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_70)(local_70);
        LOCK();
        piVar2 = (int *)((longlong)local_70 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_70 + 8))(local_70);
        }
      }
    }
    if (local_b8 != (void *)0x0) {
      operator_delete(local_b8);
      local_b8 = (void *)0x0;
      uStack_b0 = 0;
      local_a8 = 0;
    }
    FUN_1800d0140(&local_c8);
    operator_delete(local_c8);
    plVar1 = plStack_d0;
    if (plStack_d0 != (longlong *)0x0) {
      LOCK();
      plVar3 = plStack_d0 + 1;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)*plVar3 == 0) {
        (**(code **)*plStack_d0)(plStack_d0);
        LOCK();
        piVar2 = (int *)((longlong)plVar1 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_d0 + 8))();
        }
      }
    }
  }
  return;
}

