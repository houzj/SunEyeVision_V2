
undefined4 FUN_1800fb5e0(longlong param_1,int param_2,undefined8 param_3)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  undefined4 uVar6;
  undefined8 **ppuVar7;
  longlong lVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined8 *local_res8;
  int local_res10 [4];
  undefined8 *local_res20;
  int *local_48;
  undefined8 *local_40;
  undefined8 local_38;
  longlong local_30;
  longlong *local_28;
  
  local_38 = 0xfffffffffffffffe;
  local_res10[0] = param_2;
  FUN_180070280(param_3);
  puVar4 = *(undefined8 **)(param_1 + 8);
  cVar3 = *(char *)((longlong)puVar4[1] + 0x19);
  puVar11 = puVar4;
  puVar12 = (undefined8 *)puVar4[1];
  while (cVar3 == '\0') {
    if (*(int *)(puVar12 + 4) < local_res10[0]) {
      puVar10 = (undefined8 *)puVar12[2];
      puVar12 = puVar11;
    }
    else {
      puVar10 = (undefined8 *)*puVar12;
    }
    puVar11 = puVar12;
    puVar12 = puVar10;
    cVar3 = *(char *)((longlong)puVar10 + 0x19);
  }
  if ((puVar11 == puVar4) || (local_res10[0] < *(int *)(puVar11 + 4))) {
    local_res20 = puVar4;
    ppuVar7 = &local_res20;
  }
  else {
    local_res8 = puVar11;
    ppuVar7 = &local_res8;
  }
  if (*ppuVar7 != puVar4) {
    cVar3 = *(char *)((longlong)puVar4[1] + 0x19);
    puVar11 = puVar4;
    puVar10 = (undefined8 *)puVar4[1];
    while (cVar3 == '\0') {
      if (*(int *)(puVar10 + 4) < local_res10[0]) {
        puVar9 = (undefined8 *)puVar10[2];
        puVar10 = puVar11;
      }
      else {
        puVar9 = (undefined8 *)*puVar10;
      }
      puVar11 = puVar10;
      puVar10 = puVar9;
      cVar3 = *(char *)((longlong)puVar9 + 0x19);
    }
    if ((puVar11 == puVar4) || (local_res10[0] < *(int *)(puVar11 + 4))) {
      local_48 = local_res10;
      lVar8 = FUN_180085750(param_1 + 8,puVar12,&local_48);
      FUN_180085790(param_1 + 8,&local_40,puVar11,lVar8 + 0x20,lVar8);
      puVar11 = local_40;
    }
    plVar5 = (longlong *)puVar11[6];
    local_30 = puVar11[5];
    if (plVar5 != (longlong *)0x0) {
      LOCK();
      *(int *)(plVar5 + 1) = (int)plVar5[1] + 1;
      UNLOCK();
    }
    local_28 = plVar5;
    if (local_30 != 0) {
      uVar6 = FUN_1800d9bc0(local_30,param_3);
      if (plVar5 == (longlong *)0x0) {
        return uVar6;
      }
      LOCK();
      plVar1 = plVar5 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 != 0) {
        return uVar6;
      }
      (**(code **)*plVar5)(plVar5);
      LOCK();
      piVar2 = (int *)((longlong)plVar5 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 != 0) {
        return uVar6;
      }
      (**(code **)(*plVar5 + 8))(plVar5);
      return uVar6;
    }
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
  }
  return 0;
}

