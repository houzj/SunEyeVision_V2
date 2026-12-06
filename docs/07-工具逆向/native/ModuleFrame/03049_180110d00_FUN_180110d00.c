
undefined8 FUN_180110d00(longlong param_1,int param_2)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined8 **ppuVar7;
  longlong lVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined8 uVar12;
  longlong lVar13;
  int local_res8 [2];
  int local_res10 [2];
  longlong local_res18;
  undefined8 *local_res20;
  undefined8 *local_68;
  int *local_60;
  undefined8 *local_58;
  undefined8 local_50;
  longlong local_48;
  longlong *local_40;
  
  local_50 = 0xfffffffffffffffe;
  lVar13 = param_1 + 0x138;
  local_res10[0] = param_2;
  local_res18 = lVar13;
  iVar6 = _Mtx_lock(lVar13);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  puVar3 = *(undefined8 **)(param_1 + 0xa0);
  cVar5 = *(char *)((longlong)puVar3[1] + 0x19);
  puVar11 = puVar3;
  puVar10 = (undefined8 *)puVar3[1];
  while (cVar5 == '\0') {
    if (*(int *)(puVar10 + 4) < param_2) {
      puVar9 = (undefined8 *)puVar10[2];
      puVar10 = puVar11;
    }
    else {
      puVar9 = (undefined8 *)*puVar10;
    }
    puVar11 = puVar10;
    puVar10 = puVar9;
    cVar5 = *(char *)((longlong)puVar9 + 0x19);
  }
  if ((puVar11 == puVar3) || (param_2 < *(int *)(puVar11 + 4))) {
    local_68 = puVar3;
    ppuVar7 = &local_68;
  }
  else {
    ppuVar7 = &local_res20;
    local_res20 = puVar11;
  }
  if (*ppuVar7 == *(undefined8 **)(param_1 + 0xa0)) {
    uVar12 = 0;
  }
  else {
    local_res8[0] = *(int *)((*ppuVar7)[5] + 0x28);
    FUN_180108f30(param_1,&local_48);
    if ((local_48 == 0) || (cVar5 = FUN_1800dd590(), cVar5 == '\0')) {
      puVar3 = *(undefined8 **)(param_1 + 0x20);
      cVar5 = *(char *)((longlong)puVar3[1] + 0x19);
      puVar11 = puVar3;
      puVar10 = (undefined8 *)puVar3[1];
      while (cVar5 == '\0') {
        if (*(int *)(puVar10 + 4) < local_res8[0]) {
          puVar9 = (undefined8 *)puVar10[2];
          puVar10 = puVar11;
        }
        else {
          puVar9 = (undefined8 *)*puVar10;
        }
        puVar11 = puVar10;
        puVar10 = puVar9;
        cVar5 = *(char *)((longlong)puVar9 + 0x19);
      }
      if ((puVar11 == puVar3) || (local_res8[0] < *(int *)(puVar11 + 4))) {
        local_60 = local_res8;
        lVar8 = FUN_18009f6e0(param_1 + 0x20,local_res8[0],&local_60);
        FUN_18009f760(param_1 + 0x20,&local_58,puVar11,lVar8 + 0x20,lVar8);
        puVar11 = local_58;
      }
      FUN_18006ded0(puVar11 + 5,local_res10);
      FUN_180085560(param_1 + 0xa0,local_res10);
      FUN_180085560(param_1 + 0xb0,local_res10);
      FUN_1801131b0(param_1,local_res8[0]);
      uVar12 = 0;
    }
    else {
      uVar12 = 0xe0000300;
    }
    plVar4 = local_40;
    if (local_40 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_40 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      lVar13 = local_res18;
      if ((int)*plVar1 == 0) {
        (**(code **)*local_40)(local_40);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        lVar13 = local_res18;
        if (*piVar2 == 0) {
          (**(code **)(*local_40 + 8))();
          lVar13 = local_res18;
        }
      }
    }
  }
  iVar6 = _Mtx_unlock(lVar13);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  return uVar12;
}

