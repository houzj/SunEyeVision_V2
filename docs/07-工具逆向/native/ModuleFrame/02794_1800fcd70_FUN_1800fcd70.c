
void FUN_1800fcd70(longlong *param_1,int param_2,longlong *param_3)

{
  int *piVar1;
  undefined8 *puVar2;
  longlong lVar3;
  char cVar4;
  int iVar5;
  int iVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  undefined8 **ppuVar9;
  undefined8 uVar10;
  longlong lVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  longlong *plVar14;
  bool bVar15;
  undefined4 uVar16;
  undefined8 *local_res8;
  int local_res10 [2];
  longlong *local_res18;
  undefined8 *local_res20;
  undefined8 in_stack_ffffffffffffff38;
  int *local_b8;
  undefined8 *local_b0;
  undefined8 *local_a8;
  undefined8 *local_a0;
  undefined8 *local_98;
  undefined8 *local_90;
  undefined8 local_88;
  undefined8 uStack_80;
  longlong *local_78;
  undefined8 local_70 [3];
  undefined8 local_58;
  undefined8 local_50;
  undefined8 *local_48;
  
  uVar16 = (undefined4)((ulonglong)in_stack_ffffffffffffff38 >> 0x20);
  local_res18 = param_3;
  local_res10[0] = param_2;
  local_50 = 0xfffffffffffffffe;
  puVar7 = (undefined8 *)*param_1;
  cVar4 = *(char *)((longlong)puVar7[1] + 0x19);
  puVar2 = puVar7;
  puVar12 = (undefined8 *)puVar7[1];
  while (cVar4 == '\0') {
    if (*(int *)(puVar12 + 4) < param_2) {
      puVar8 = (undefined8 *)puVar12[2];
      puVar12 = puVar2;
    }
    else {
      puVar8 = (undefined8 *)*puVar12;
    }
    puVar2 = puVar12;
    puVar12 = puVar8;
    cVar4 = *(char *)((longlong)puVar8 + 0x19);
  }
  if ((puVar2 == puVar7) || (param_2 < *(int *)(puVar2 + 4))) {
    local_res20 = puVar7;
    ppuVar9 = &local_res20;
  }
  else {
    local_res8 = puVar2;
    ppuVar9 = &local_res8;
  }
  puVar2 = *ppuVar9;
  if (puVar2 == puVar7) {
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      uVar10 = FUN_18001db50();
      FUN_180015b40(uVar10,4,"[%s@%d] Can not find any thread binded to procedure[%d]",
                    "CProcedureThreadPoolImpl::Async",CONCAT44(uVar16,0x2e),local_res10[0]);
    }
    goto LAB_1800fd0df;
  }
  lVar3 = puVar2[5];
  lVar11 = lVar3 + 8;
  iVar5 = _Mtx_lock(lVar11);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  iVar5 = *(int *)(lVar3 + 0x4c);
  iVar6 = _Mtx_unlock(lVar11);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  if (iVar5 == 0) {
    if ((DAT_1802b3df8 & 1) == 0) {
      DAT_1802b3df8 = DAT_1802b3df8 | 1;
      FUN_1800eca40();
      atexit(FUN_180203140);
    }
    iVar5 = local_res10[0];
    iVar6 = _Mtx_lock(&DAT_1802b3e08);
    if (iVar6 != 0) {
      std::_Throw_C_error(iVar6);
    }
    puVar7 = (undefined8 *)DAT_1802b3e18[1];
    puVar12 = DAT_1802b3e18;
    if (*(char *)((longlong)DAT_1802b3e18[1] + 0x19) == '\0') {
      do {
        if (*(int *)((longlong)puVar7 + 0x1c) < iVar5) {
          puVar8 = (undefined8 *)puVar7[2];
        }
        else {
          puVar8 = (undefined8 *)*puVar7;
          puVar12 = puVar7;
        }
        puVar7 = puVar8;
      } while (*(char *)((longlong)puVar8 + 0x19) == '\0');
      if ((puVar12 == DAT_1802b3e18) || (iVar5 < *(int *)((longlong)puVar12 + 0x1c)))
      goto LAB_1800fceb2;
      local_b0 = puVar12;
      ppuVar9 = &local_b0;
    }
    else {
LAB_1800fceb2:
      local_90 = DAT_1802b3e18;
      ppuVar9 = &local_90;
    }
    bVar15 = *ppuVar9 == DAT_1802b3e18;
    iVar5 = _Mtx_unlock(&DAT_1802b3e08);
    if (iVar5 != 0) {
      std::_Throw_C_error(iVar5);
    }
    if (bVar15) {
      cVar4 = FUN_18001dbc0(1);
      if (cVar4 != '\0') {
        uVar10 = FUN_18001db50();
        FUN_180015b40(uVar10,1,"[%s@%d] Add default custom policy for procedure[%d]",
                      "CProcedureThreadPoolImpl::Async",CONCAT44(uVar16,0x1a),local_res10[0]);
      }
      uVar10 = FUN_18008ec80();
      FUN_1800edff0(uVar10,local_res10[0]);
    }
  }
  plVar14 = param_1 + 4;
  local_78 = plVar14;
  iVar5 = _Mtx_lock(plVar14);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  param_1 = param_1 + 2;
  puVar7 = (undefined8 *)*param_1;
  cVar4 = *(char *)((longlong)puVar7[1] + 0x19);
  puVar12 = puVar7;
  puVar8 = (undefined8 *)puVar7[1];
  while (cVar4 == '\0') {
    if (*(int *)((longlong)puVar8 + 0x1c) < local_res10[0]) {
      puVar13 = (undefined8 *)puVar8[2];
      puVar8 = puVar12;
    }
    else {
      puVar13 = (undefined8 *)*puVar8;
    }
    puVar12 = puVar8;
    puVar8 = puVar13;
    cVar4 = *(char *)((longlong)puVar13 + 0x19);
  }
  if ((puVar12 == puVar7) || (local_res10[0] < *(int *)((longlong)puVar12 + 0x1c))) {
    local_98 = puVar7;
    ppuVar9 = &local_98;
  }
  else {
    local_a0 = puVar12;
    ppuVar9 = &local_a0;
  }
  if (*ppuVar9 != puVar7) {
    local_48 = &local_88;
    local_88 = 0;
    uStack_80 = 0;
    uVar10 = puVar2[5];
    if (puVar2[6] != 0) {
      LOCK();
      piVar1 = (int *)(puVar2[6] + 8);
      *piVar1 = *piVar1 + 1;
      UNLOCK();
      plVar14 = local_78;
    }
    uVar16 = FUN_180015c40(&local_88,uVar10);
    puVar7 = (undefined8 *)*param_1;
    cVar4 = *(char *)((longlong)puVar7[1] + 0x19);
    puVar12 = puVar7;
    puVar8 = (undefined8 *)puVar7[1];
    while (cVar4 == '\0') {
      if (*(int *)((longlong)puVar8 + 0x1c) < local_res10[0]) {
        puVar13 = (undefined8 *)puVar8[2];
        puVar8 = puVar12;
      }
      else {
        puVar13 = (undefined8 *)*puVar8;
      }
      puVar12 = puVar8;
      puVar8 = puVar13;
      cVar4 = *(char *)((longlong)puVar13 + 0x19);
    }
    if ((puVar12 == puVar7) || (local_res10[0] < *(int *)((longlong)puVar12 + 0x1c))) {
      local_b8 = local_res10;
      lVar11 = FUN_1800ee180(param_1,local_res10[0],&local_b8);
      uVar16 = FUN_1800ee1d0(param_1,&local_a8,puVar12,lVar11 + 0x1c,lVar11);
      puVar12 = local_a8;
    }
    FUN_1800fd6e0(uVar16,&local_88,puVar12 + 4);
    FUN_18006ded0(param_1,local_res10);
  }
  iVar5 = _Mtx_unlock(plVar14);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  local_res8 = local_70;
  local_58 = 0;
  plVar14 = (longlong *)param_3[3];
  if (plVar14 == (longlong *)0x0) {
    local_58 = 0;
  }
  else {
    if (plVar14 == param_3) {
      puVar7 = local_70;
    }
    else {
      puVar7 = (undefined8 *)0x0;
    }
    local_58 = (**(code **)*plVar14)(plVar14,puVar7);
  }
  FUN_1800fbd60(puVar2[5],local_70);
LAB_1800fd0df:
  plVar14 = (longlong *)param_3[3];
  if (plVar14 != (longlong *)0x0) {
    (**(code **)(*plVar14 + 0x20))(plVar14,plVar14 != param_3);
    param_3[3] = 0;
  }
  plVar14 = (longlong *)param_3[3];
  if (plVar14 != (longlong *)0x0) {
    (**(code **)(*plVar14 + 0x20))(plVar14,plVar14 != param_3);
    param_3[3] = 0;
  }
  return;
}

