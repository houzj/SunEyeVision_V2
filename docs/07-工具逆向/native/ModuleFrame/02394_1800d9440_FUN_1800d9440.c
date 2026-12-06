
void FUN_1800d9440(longlong param_1,int param_2)

{
  int *piVar1;
  char cVar2;
  undefined8 *puVar3;
  int iVar4;
  undefined8 **ppuVar5;
  undefined8 uVar6;
  longlong lVar7;
  undefined8 uVar8;
  longlong *plVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined8 *local_res8;
  int local_res10 [2];
  undefined8 *local_res18;
  int *local_res20;
  undefined8 *local_68;
  longlong local_60;
  undefined8 local_58;
  undefined1 local_50 [8];
  longlong *local_48;
  undefined1 local_40 [8];
  longlong *local_38;
  
  local_58 = 0xfffffffffffffffe;
  local_60 = param_1 + 8;
  local_res10[0] = param_2;
  iVar4 = _Mtx_lock();
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  puVar3 = *(undefined8 **)(param_1 + 0x10);
  cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
  puVar12 = puVar3;
  puVar11 = (undefined8 *)puVar3[1];
  while (cVar2 == '\0') {
    if (*(int *)(puVar11 + 4) < local_res10[0]) {
      puVar10 = (undefined8 *)puVar11[2];
      puVar11 = puVar12;
    }
    else {
      puVar10 = (undefined8 *)*puVar11;
    }
    puVar12 = puVar11;
    puVar11 = puVar10;
    cVar2 = *(char *)((longlong)puVar10 + 0x19);
  }
  if ((puVar12 == puVar3) || (local_res10[0] < *(int *)(puVar12 + 4))) {
    local_res18 = puVar3;
    ppuVar5 = &local_res18;
  }
  else {
    local_res8 = puVar12;
    ppuVar5 = &local_res8;
  }
  if (*ppuVar5 == *(undefined8 **)(param_1 + 0x10)) {
    uVar6 = FUN_1800d9870(local_50);
    puVar3 = *(undefined8 **)(param_1 + 0x10);
    cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
    puVar12 = puVar3;
    puVar11 = (undefined8 *)puVar3[1];
    while (cVar2 == '\0') {
      if (*(int *)(puVar11 + 4) < local_res10[0]) {
        puVar10 = (undefined8 *)puVar11[2];
        puVar11 = puVar12;
      }
      else {
        puVar10 = (undefined8 *)*puVar11;
      }
      puVar12 = puVar11;
      puVar11 = puVar10;
      cVar2 = *(char *)((longlong)puVar10 + 0x19);
    }
    if ((puVar12 == puVar3) || (local_res10[0] < *(int *)(puVar12 + 4))) {
      local_res20 = local_res10;
      lVar7 = FUN_180085750(param_1 + 0x10,puVar11,&local_res20);
      FUN_180085790(param_1 + 0x10,&local_68,puVar12,lVar7 + 0x20,lVar7);
      puVar12 = local_68;
    }
    FUN_18001d870(puVar12 + 5,uVar6);
    if (local_48 != (longlong *)0x0) {
      LOCK();
      plVar9 = local_48 + 1;
      *(int *)plVar9 = (int)*plVar9 + -1;
      UNLOCK();
      if ((int)*plVar9 == 0) {
        (**(code **)*local_48)(local_48);
        LOCK();
        piVar1 = (int *)((longlong)local_48 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*local_48 + 8))(local_48);
        }
      }
    }
    uVar6 = FUN_1800d9910(local_40);
    uVar8 = FUN_1800854d0(param_1 + 0x20,local_res10);
    FUN_18001d870(uVar8,uVar6);
    if (local_38 != (longlong *)0x0) {
      LOCK();
      plVar9 = local_38 + 1;
      lVar7 = *plVar9;
      *(int *)plVar9 = (int)*plVar9 + -1;
      UNLOCK();
      if ((int)lVar7 == 1) {
        (**(code **)*local_38)(local_38);
        LOCK();
        piVar1 = (int *)((longlong)local_38 + 0xc);
        iVar4 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar4 == 1) {
          (**(code **)(*local_38 + 8))(local_38);
        }
      }
    }
    plVar9 = (longlong *)FUN_1800854d0(param_1 + 0x20,local_res10);
    *(undefined4 *)(*plVar9 + 4) = 2;
  }
  iVar4 = _Mtx_unlock(local_60);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  return;
}

