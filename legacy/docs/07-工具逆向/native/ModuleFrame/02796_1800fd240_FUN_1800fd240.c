
void FUN_1800fd240(longlong *param_1,int param_2)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  char cVar6;
  undefined8 uVar7;
  longlong lVar8;
  undefined8 **ppuVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined8 *local_res8;
  int local_res10 [2];
  undefined8 *local_res18;
  int *local_res20;
  undefined8 in_stack_ffffffffffffffa8;
  undefined4 uVar13;
  undefined8 *local_48;
  undefined8 local_40;
  undefined8 local_38;
  longlong *plStack_30;
  longlong *local_20;
  
  uVar13 = (undefined4)((ulonglong)in_stack_ffffffffffffffa8 >> 0x20);
  local_res10[0] = param_2;
  local_40 = 0xfffffffffffffffe;
  puVar4 = (undefined8 *)*param_1;
  cVar6 = *(char *)((longlong)puVar4[1] + 0x19);
  puVar12 = puVar4;
  puVar11 = (undefined8 *)puVar4[1];
  while (cVar6 == '\0') {
    if (*(int *)(puVar11 + 4) < param_2) {
      puVar10 = (undefined8 *)puVar11[2];
      puVar11 = puVar12;
    }
    else {
      puVar10 = (undefined8 *)*puVar11;
    }
    puVar12 = puVar11;
    puVar11 = puVar10;
    cVar6 = *(char *)((longlong)puVar10 + 0x19);
  }
  if ((puVar12 == puVar4) || (param_2 < *(int *)(puVar12 + 4))) {
    local_res18 = puVar4;
    ppuVar9 = &local_res18;
  }
  else {
    local_res8 = puVar12;
    ppuVar9 = &local_res8;
  }
  if (*ppuVar9 != puVar4) {
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      uVar7 = FUN_18001db50();
      FUN_180015b40(uVar7,4,"[%s@%d] Should not receive this notify more than once",
                    "CProcedureThreadPoolImpl::OnAddProcedure",CONCAT44(uVar13,0x40));
    }
    FUN_180085560(param_1,local_res10);
  }
  local_res20 = operator_new(0x78);
  uVar7 = 0;
  if (local_res20 != (int *)0x0) {
    uVar7 = FUN_1800fb860(local_res20);
  }
  local_38 = 0;
  plStack_30 = (longlong *)0x0;
  FUN_1800fd840(&local_38,uVar7);
  puVar4 = (undefined8 *)*param_1;
  cVar6 = *(char *)((longlong)puVar4[1] + 0x19);
  puVar12 = puVar4;
  puVar11 = (undefined8 *)puVar4[1];
  while (cVar6 == '\0') {
    if (*(int *)(puVar11 + 4) < local_res10[0]) {
      puVar10 = (undefined8 *)puVar11[2];
      puVar11 = puVar12;
    }
    else {
      puVar10 = (undefined8 *)*puVar11;
    }
    puVar12 = puVar11;
    puVar11 = puVar10;
    cVar6 = *(char *)((longlong)puVar10 + 0x19);
  }
  if ((puVar12 == puVar4) || (local_res10[0] < *(int *)(puVar12 + 4))) {
    local_res20 = local_res10;
    lVar8 = FUN_180085750(param_1,local_res10[0],&local_res20);
    FUN_180085790(param_1,&local_48,puVar12,lVar8 + 0x20,lVar8);
    puVar12 = local_48;
  }
  if (plStack_30 != (longlong *)0x0) {
    LOCK();
    *(int *)(plStack_30 + 1) = (int)plStack_30[1] + 1;
    UNLOCK();
  }
  plVar5 = (longlong *)puVar12[6];
  puVar12[6] = plStack_30;
  puVar12[5] = local_38;
  local_20 = plVar5;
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
        (**(code **)(*local_20 + 8))();
      }
    }
  }
  plVar5 = plStack_30;
  FUN_1800fb9f0(local_38,0,1);
  plVar1 = plStack_30;
  if (plVar5 != (longlong *)0x0) {
    LOCK();
    plVar5 = plVar5 + 1;
    lVar8 = *plVar5;
    *(int *)plVar5 = (int)*plVar5 + -1;
    UNLOCK();
    if ((int)lVar8 == 1) {
      (**(code **)*plStack_30)(plStack_30);
      LOCK();
      piVar2 = (int *)((longlong)plVar1 + 0xc);
      iVar3 = *piVar2;
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (iVar3 == 1) {
        (**(code **)(*plStack_30 + 8))();
      }
    }
  }
  return;
}

