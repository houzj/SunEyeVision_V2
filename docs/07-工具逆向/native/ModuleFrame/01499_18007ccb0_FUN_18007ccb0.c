
undefined8
FUN_18007ccb0(longlong param_1,undefined4 param_2,undefined8 param_3,undefined4 param_4,
             undefined4 *param_5)

{
  longlong *plVar1;
  int *piVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  int iVar9;
  longlong *plVar10;
  longlong lVar11;
  longlong *plVar12;
  void *pvVar13;
  undefined4 *puVar14;
  undefined8 *puVar15;
  undefined8 *puVar16;
  undefined4 local_res10 [2];
  undefined4 *local_88;
  longlong *plStack_80;
  undefined4 *local_78;
  longlong *plStack_70;
  undefined4 local_68;
  undefined8 local_60;
  longlong *plStack_58;
  undefined4 local_50;
  undefined8 local_48;
  longlong *plStack_40;
  longlong local_38;
  longlong local_30 [3];
  
  local_30[1] = 0xfffffffffffffffe;
  local_res10[0] = param_2;
  iVar9 = _Mtx_lock();
  if (iVar9 != 0) {
    std::_Throw_C_error(iVar9);
  }
  plVar10 = (longlong *)FUN_18007daa0(param_1 + 8,local_res10);
  lVar11 = FUN_1800202d0(plVar10,param_3);
  if ((lVar11 == *plVar10) || (iVar9 = FUN_180020a60(param_3,lVar11 + 0x20), iVar9 < 0)) {
    local_30[0] = *plVar10;
    plVar12 = local_30;
  }
  else {
    local_38 = lVar11;
    plVar12 = &local_38;
  }
  lVar11 = *plVar12;
  if (lVar11 == *plVar10) {
    pvVar13 = operator_new(0x110);
    local_78 = (undefined4 *)0x0;
    plStack_70 = (longlong *)0x0;
    FUN_18007ea80(&local_78,pvVar13);
    plStack_80 = plStack_70;
    local_88 = local_78;
    local_48 = 0;
    plStack_40 = (longlong *)0x0;
    if (plStack_70 != (longlong *)0x0) {
      LOCK();
      *(int *)(plStack_70 + 1) = (int)plStack_70[1] + 1;
      UNLOCK();
    }
    local_50 = param_4;
    FUN_180015c40(&local_48,local_78,plStack_70);
    puVar14 = (undefined4 *)FUN_18007dc40(plVar10,param_3);
    *puVar14 = local_50;
    FUN_18001d870(puVar14 + 2,&local_48);
    plVar12 = plStack_40;
    if (plStack_40 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_40 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_40)(plStack_40);
        LOCK();
        piVar2 = (int *)((longlong)plVar12 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_40 + 8))();
        }
      }
    }
  }
  else {
    plStack_80 = *(longlong **)(lVar11 + 0x50);
    local_88 = *(undefined4 **)(lVar11 + 0x48);
    if (plStack_80 != (longlong *)0x0) {
      LOCK();
      *(int *)(plStack_80 + 1) = (int)plStack_80[1] + 1;
      UNLOCK();
    }
  }
  *local_88 = *param_5;
  lVar11 = 2;
  puVar7 = (undefined8 *)(local_88 + 1);
  puVar8 = (undefined8 *)(param_5 + 1);
  do {
    puVar16 = puVar8;
    puVar15 = puVar7;
    uVar6 = puVar16[1];
    *puVar15 = *puVar16;
    puVar15[1] = uVar6;
    uVar6 = puVar16[3];
    puVar15[2] = puVar16[2];
    puVar15[3] = uVar6;
    uVar6 = puVar16[5];
    puVar15[4] = puVar16[4];
    puVar15[5] = uVar6;
    uVar6 = puVar16[7];
    puVar15[6] = puVar16[6];
    puVar15[7] = uVar6;
    uVar6 = puVar16[9];
    puVar15[8] = puVar16[8];
    puVar15[9] = uVar6;
    uVar6 = puVar16[0xb];
    puVar15[10] = puVar16[10];
    puVar15[0xb] = uVar6;
    uVar6 = puVar16[0xd];
    puVar15[0xc] = puVar16[0xc];
    puVar15[0xd] = uVar6;
    uVar3 = *(undefined4 *)((longlong)puVar16 + 0x74);
    uVar4 = *(undefined4 *)(puVar16 + 0xf);
    uVar5 = *(undefined4 *)((longlong)puVar16 + 0x7c);
    *(undefined4 *)(puVar15 + 0xe) = *(undefined4 *)(puVar16 + 0xe);
    *(undefined4 *)((longlong)puVar15 + 0x74) = uVar3;
    *(undefined4 *)(puVar15 + 0xf) = uVar4;
    *(undefined4 *)((longlong)puVar15 + 0x7c) = uVar5;
    lVar11 = lVar11 + -1;
    puVar7 = puVar15 + 0x10;
    puVar8 = puVar16 + 0x10;
  } while (lVar11 != 0);
  puVar15[0x10] = puVar16[0x10];
  *(undefined4 *)(puVar15 + 0x11) = *(undefined4 *)(puVar16 + 0x11);
  local_60 = 0;
  plStack_58 = (longlong *)0x0;
  if (plStack_80 != (longlong *)0x0) {
    LOCK();
    *(int *)(plStack_80 + 1) = (int)plStack_80[1] + 1;
    UNLOCK();
  }
  local_68 = param_4;
  FUN_180015c40(&local_60,local_88,plStack_80);
  puVar14 = (undefined4 *)FUN_18007dc40(plVar10,param_3);
  *puVar14 = local_68;
  FUN_18001d870(puVar14 + 2,&local_60);
  plVar10 = plStack_58;
  if (plStack_58 != (longlong *)0x0) {
    LOCK();
    plVar12 = plStack_58 + 1;
    lVar11 = *plVar12;
    *(int *)plVar12 = (int)*plVar12 + -1;
    UNLOCK();
    if ((int)lVar11 == 1) {
      (**(code **)*plStack_58)(plStack_58);
      LOCK();
      piVar2 = (int *)((longlong)plVar10 + 0xc);
      iVar9 = *piVar2;
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (iVar9 == 1) {
        (**(code **)(*plStack_58 + 8))();
      }
    }
  }
  if (plStack_80 != (longlong *)0x0) {
    LOCK();
    plVar10 = plStack_80 + 1;
    lVar11 = *plVar10;
    *(int *)plVar10 = (int)*plVar10 + -1;
    UNLOCK();
    if ((int)lVar11 == 1) {
      (**(code **)*plStack_80)(plStack_80);
      LOCK();
      piVar2 = (int *)((longlong)plStack_80 + 0xc);
      iVar9 = *piVar2;
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (iVar9 == 1) {
        (**(code **)(*plStack_80 + 8))();
      }
    }
  }
  iVar9 = _Mtx_unlock(param_1 + 0x28);
  if (iVar9 != 0) {
    std::_Throw_C_error(iVar9);
  }
  return 0;
}

