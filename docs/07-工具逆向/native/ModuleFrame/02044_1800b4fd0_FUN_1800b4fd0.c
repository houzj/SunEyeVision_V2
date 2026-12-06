
void FUN_1800b4fd0(longlong param_1,int param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  longlong lVar7;
  int iVar8;
  undefined8 **ppuVar9;
  void *pvVar10;
  undefined8 uVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  undefined8 *local_res8;
  int local_res10 [2];
  undefined8 *local_res18;
  longlong local_res20;
  undefined8 local_50;
  longlong *plStack_48;
  undefined1 local_40 [16];
  undefined1 local_30 [16];
  longlong *local_20;
  
  local_res10[0] = param_2;
  FUN_1800cb2e0();
  local_res20 = param_1 + 0xc0;
  iVar8 = _Mtx_lock();
  if (iVar8 != 0) {
    std::_Throw_C_error(iVar8);
  }
  puVar5 = *(undefined8 **)(param_1 + 0xb0);
  cVar4 = *(char *)((longlong)puVar5[1] + 0x19);
  puVar6 = puVar5;
  puVar13 = (undefined8 *)puVar5[1];
  while (cVar4 == '\0') {
    if (*(int *)(puVar13 + 4) < param_2) {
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
  if ((puVar6 == puVar5) || (param_2 < *(int *)(puVar6 + 4))) {
    local_res18 = puVar5;
    ppuVar9 = &local_res18;
  }
  else {
    local_res8 = puVar6;
    ppuVar9 = &local_res8;
  }
  if (*ppuVar9 == *(undefined8 **)(param_1 + 0xb0)) {
    pvVar10 = operator_new(8);
    if (pvVar10 == (void *)0x0) {
      pvVar10 = (void *)0x0;
    }
    else {
      iVar8 = _Mtx_init(pvVar10,2);
      if (iVar8 != 0) {
        std::_Throw_C_error(iVar8);
      }
    }
    local_50 = 0;
    plStack_48 = (longlong *)0x0;
    FUN_1800b5350(&local_50,pvVar10);
    uVar11 = FUN_180091a60(local_30,local_res10,&local_50);
    FUN_1800b53c0(param_1 + 0xb0,uVar11);
    FUN_180085de0(param_1 + 0xb0,local_40);
    if (local_20 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_20 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_20)(local_20);
        LOCK();
        piVar2 = (int *)((longlong)local_20 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_20 + 8))(local_20);
        }
      }
    }
    plVar1 = plStack_48;
    if (plStack_48 != (longlong *)0x0) {
      LOCK();
      plVar3 = plStack_48 + 1;
      lVar7 = *plVar3;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)lVar7 == 1) {
        (**(code **)*plStack_48)(plStack_48);
        LOCK();
        piVar2 = (int *)((longlong)plVar1 + 0xc);
        iVar8 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar8 == 1) {
          (**(code **)(*plStack_48 + 8))();
        }
      }
    }
  }
  iVar8 = _Mtx_unlock(local_res20);
  if (iVar8 != 0) {
    std::_Throw_C_error(iVar8);
  }
  return;
}

