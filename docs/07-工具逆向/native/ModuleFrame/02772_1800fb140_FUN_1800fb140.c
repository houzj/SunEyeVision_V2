
undefined4 FUN_1800fb140(longlong param_1,int param_2,undefined8 param_3,undefined8 param_4)

{
  int *piVar1;
  int iVar2;
  char cVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  longlong lVar6;
  undefined4 uVar7;
  undefined8 **ppuVar8;
  undefined8 *puVar9;
  undefined8 uVar10;
  longlong *plVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  longlong *plVar14;
  longlong *plVar15;
  int local_res10 [2];
  undefined8 *local_78;
  undefined8 *local_70;
  undefined8 local_68;
  undefined8 *local_60;
  longlong *plStack_58;
  undefined8 *local_50;
  longlong *plStack_48;
  longlong *local_38;
  
  local_68 = 0xfffffffffffffffe;
  local_res10[0] = param_2;
  FUN_1801e5810();
  puVar9 = *(undefined8 **)(param_1 + 8);
  cVar3 = *(char *)((longlong)puVar9[1] + 0x19);
  puVar5 = puVar9;
  puVar13 = (undefined8 *)puVar9[1];
  while (cVar3 == '\0') {
    if (*(int *)(puVar13 + 4) < local_res10[0]) {
      puVar12 = (undefined8 *)puVar13[2];
      puVar13 = puVar5;
    }
    else {
      puVar12 = (undefined8 *)*puVar13;
    }
    puVar5 = puVar13;
    puVar13 = puVar12;
    cVar3 = *(char *)((longlong)puVar12 + 0x19);
  }
  if ((puVar5 == puVar9) || (local_res10[0] < *(int *)(puVar5 + 4))) {
    local_70 = puVar9;
    ppuVar8 = &local_70;
  }
  else {
    local_78 = puVar5;
    ppuVar8 = &local_78;
  }
  puVar9 = *ppuVar8;
  local_50 = (undefined8 *)0x0;
  plStack_48 = (longlong *)0x0;
  if (puVar9 == *(undefined8 **)(param_1 + 8)) {
    puVar9 = operator_new(0x10);
    if (puVar9 == (undefined8 *)0x0) {
      puVar9 = (undefined8 *)0x0;
    }
    else {
      *puVar9 = 0;
      puVar9[1] = 0;
      local_60 = puVar9;
      uVar10 = FUN_1800704c0();
      *puVar9 = uVar10;
    }
    local_60 = (undefined8 *)0x0;
    plStack_58 = (longlong *)0x0;
    FUN_1800fb760(&local_60,puVar9);
    plVar14 = plStack_58;
    puVar9 = local_60;
    plStack_48 = plStack_58;
    local_50 = local_60;
    plVar11 = (longlong *)FUN_1800854d0(param_1 + 8,local_res10);
    plVar15 = plVar14;
    if (plVar14 != (longlong *)0x0) {
      LOCK();
      *(int *)(plVar14 + 1) = (int)plVar14[1] + 1;
      UNLOCK();
      plVar14 = plStack_48;
      puVar9 = local_60;
      plVar15 = plStack_58;
    }
    plVar4 = (longlong *)plVar11[1];
    plVar11[1] = (longlong)plVar15;
    *plVar11 = (longlong)puVar9;
    local_38 = plVar4;
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar15 = plVar4 + 1;
      *(int *)plVar15 = (int)*plVar15 + -1;
      UNLOCK();
      plVar14 = plStack_48;
      if ((int)*plVar15 == 0) {
        (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar1 = (int *)((longlong)plVar4 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        plVar14 = plStack_48;
        if (*piVar1 == 0) {
          (**(code **)(*local_38 + 8))();
          plVar14 = plStack_48;
        }
      }
    }
  }
  else {
    plStack_48 = (longlong *)puVar9[6];
    local_50 = (undefined8 *)puVar9[5];
    plVar14 = plStack_48;
    if (plStack_48 != (longlong *)0x0) {
      LOCK();
      *(int *)(plStack_48 + 1) = (int)plStack_48[1] + 1;
      UNLOCK();
    }
  }
  plVar15 = plStack_48;
  if (local_50 == (undefined8 *)0x0) {
    if (plVar14 != (longlong *)0x0) {
      LOCK();
      plVar14 = plVar14 + 1;
      lVar6 = *plVar14;
      *(int *)plVar14 = (int)*plVar14 + -1;
      UNLOCK();
      if ((int)lVar6 == 1) {
        (**(code **)*plStack_48)(plStack_48);
        LOCK();
        piVar1 = (int *)((longlong)plVar15 + 0xc);
        iVar2 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar2 == 1) {
          (**(code **)(*plStack_48 + 8))();
        }
      }
    }
    FUN_1801e5770(param_1 + 0x20);
    uVar7 = 0xe0000018;
  }
  else {
    uVar7 = FUN_1800d99b0(local_50,param_3,param_4);
    plVar15 = plStack_48;
    if (plVar14 != (longlong *)0x0) {
      LOCK();
      plVar14 = plVar14 + 1;
      lVar6 = *plVar14;
      *(int *)plVar14 = (int)*plVar14 + -1;
      UNLOCK();
      if ((int)lVar6 == 1) {
        (**(code **)*plStack_48)(plStack_48);
        LOCK();
        piVar1 = (int *)((longlong)plVar15 + 0xc);
        iVar2 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar2 == 1) {
          (**(code **)(*plStack_48 + 8))();
        }
      }
    }
    FUN_1801e5770(param_1 + 0x20);
  }
  return uVar7;
}

