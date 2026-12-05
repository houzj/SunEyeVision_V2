
undefined8 FUN_1800eb020(longlong param_1,longlong *param_2)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  code *pcVar6;
  undefined8 uVar7;
  longlong lVar8;
  longlong lVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined4 uVar13;
  int local_res8 [2];
  longlong *local_res10;
  ulonglong local_res18;
  int *local_res20;
  longlong *local_a8;
  longlong *plStack_a0;
  undefined8 *local_98;
  undefined8 *local_90;
  int *local_88;
  ulonglong *local_80;
  undefined8 *local_78 [2];
  longlong *local_68;
  undefined8 local_60;
  longlong local_58;
  longlong *local_50;
  undefined1 local_48 [16];
  
  local_60 = 0xfffffffffffffffe;
  local_res8[0] = *(int *)(*param_2 + 0x50);
  local_res18 = *(ulonglong *)(*param_2 + 0x198);
  local_res10 = param_2;
  local_res20 = operator_new(0xb0);
  uVar7 = 0;
  if (local_res20 != (int *)0x0) {
    uVar7 = FUN_1800c92a0(local_res20);
  }
  local_a8 = (longlong *)0x0;
  plStack_a0 = (longlong *)0x0;
  FUN_180091ed0(&local_a8,uVar7);
  uVar13 = (**(code **)*local_a8)(local_a8,local_res8[0]);
  puVar4 = *(undefined8 **)(*param_2 + 0x118);
  for (puVar12 = (undefined8 *)*puVar4; puVar12 != puVar4; puVar12 = (undefined8 *)*puVar12) {
    plVar5 = (longlong *)puVar12[3];
    local_58 = puVar12[2];
    if (plVar5 != (longlong *)0x0) {
      LOCK();
      *(int *)(plVar5 + 1) = (int)plVar5[1] + 1;
      UNLOCK();
    }
    local_50 = plVar5;
    uVar13 = (**(code **)(*local_a8 + 0x10))(local_a8,*(undefined4 *)(local_58 + 0x2c));
    if (plVar5 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar5 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        uVar13 = (**(code **)*plVar5)(plVar5);
        LOCK();
        piVar2 = (int *)((longlong)plVar5 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          uVar13 = (**(code **)(*plVar5 + 8))(plVar5);
        }
      }
    }
  }
  puVar4 = *(undefined8 **)(param_1 + 0x48);
  cVar3 = *(char *)((longlong)puVar4[1] + 0x19);
  puVar12 = puVar4;
  puVar11 = (undefined8 *)puVar4[1];
  while (cVar3 == '\0') {
    if (*(int *)(puVar11 + 4) < local_res8[0]) {
      puVar10 = (undefined8 *)puVar11[2];
      puVar11 = puVar12;
    }
    else {
      puVar10 = (undefined8 *)*puVar11;
    }
    puVar12 = puVar11;
    puVar11 = puVar10;
    cVar3 = *(char *)((longlong)puVar10 + 0x19);
  }
  if ((puVar12 == puVar4) || (local_res8[0] < *(int *)(puVar12 + 4))) {
    local_res20 = local_res8;
    lVar8 = FUN_1800eba20(param_1 + 0x48,local_res8[0],&local_res20);
    uVar13 = FUN_1800ebaa0(param_1 + 0x48,&local_90,puVar12,lVar8 + 0x20,lVar8);
    puVar12 = local_90;
  }
  lVar8 = puVar12[5];
  lVar9 = FUN_18001f260(uVar13,lVar8,*(undefined8 *)(lVar8 + 8),&local_a8);
  if (puVar12[6] != 0x7fffffffffffffe) {
    puVar12[6] = puVar12[6] + 1;
    *(longlong *)(lVar8 + 8) = lVar9;
    **(longlong **)(lVar9 + 8) = lVar9;
    puVar4 = *(undefined8 **)(param_1 + 0x38);
    cVar3 = *(char *)((longlong)puVar4[1] + 0x19);
    puVar12 = puVar4;
    puVar11 = (undefined8 *)puVar4[1];
    while (cVar3 == '\0') {
      if ((ulonglong)puVar11[4] < local_res18) {
        puVar10 = (undefined8 *)puVar11[2];
        puVar11 = puVar12;
      }
      else {
        puVar10 = (undefined8 *)*puVar11;
      }
      puVar12 = puVar11;
      puVar11 = puVar10;
      cVar3 = *(char *)((longlong)puVar10 + 0x19);
    }
    if ((puVar12 == puVar4) || (local_res18 < (ulonglong)puVar12[4])) {
      local_80 = &local_res18;
      lVar8 = FUN_1800b4c40(param_1 + 0x38,local_res18,&local_80);
      FUN_180091f80(param_1 + 0x38,local_78,puVar12,lVar8 + 0x20,lVar8);
      puVar12 = local_78[0];
    }
    if (plStack_a0 != (longlong *)0x0) {
      LOCK();
      *(int *)(plStack_a0 + 1) = (int)plStack_a0[1] + 1;
      UNLOCK();
    }
    plVar5 = (longlong *)puVar12[6];
    puVar12[6] = plStack_a0;
    puVar12[5] = local_a8;
    local_68 = plVar5;
    if (plVar5 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar5 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar5)(plVar5);
        LOCK();
        piVar2 = (int *)((longlong)plVar5 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_68 + 8))();
        }
      }
    }
    plVar5 = plStack_a0;
    puVar4 = *(undefined8 **)(param_1 + 0x58);
    cVar3 = *(char *)((longlong)puVar4[1] + 0x19);
    puVar12 = puVar4;
    puVar11 = (undefined8 *)puVar4[1];
    while (cVar3 == '\0') {
      if (*(int *)(puVar11 + 4) < local_res8[0]) {
        puVar10 = (undefined8 *)puVar11[2];
        puVar11 = puVar12;
      }
      else {
        puVar10 = (undefined8 *)*puVar11;
      }
      puVar12 = puVar11;
      puVar11 = puVar10;
      cVar3 = *(char *)((longlong)puVar10 + 0x19);
    }
    if ((puVar12 == puVar4) || (local_res8[0] < *(int *)(puVar12 + 4))) {
      local_88 = local_res8;
      lVar8 = FUN_1800ebcf0(param_1 + 0x58,local_res8[0],&local_88);
      FUN_1800ebd70(param_1 + 0x58,&local_98,puVar12,lVar8 + 0x20,lVar8);
      puVar12 = local_98;
    }
    FUN_1800b7c60(puVar12 + 5,local_48);
    plVar1 = plStack_a0;
    if (plVar5 != (longlong *)0x0) {
      LOCK();
      plVar5 = plVar5 + 1;
      *(int *)plVar5 = (int)*plVar5 + -1;
      UNLOCK();
      if ((int)*plVar5 == 0) {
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
    plVar5 = (longlong *)param_2[1];
    if (plVar5 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar5 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar5)(plVar5);
        LOCK();
        piVar2 = (int *)((longlong)plVar5 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar5 + 8))(plVar5);
        }
      }
    }
    return 0;
  }
  std::_Xlength_error("list<T> too long");
  pcVar6 = (code *)swi(3);
  uVar7 = (*pcVar6)();
  return uVar7;
}

