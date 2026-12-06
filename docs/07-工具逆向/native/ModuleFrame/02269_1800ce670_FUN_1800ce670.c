
undefined8 FUN_1800ce670(longlong param_1,int param_2)

{
  undefined8 *puVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 *local_res8;
  int local_res10 [2];
  undefined8 uVar7;
  
  uVar7 = 0xfffffffffffffffe;
  puVar1 = *(undefined8 **)(param_1 + 0x88);
  cVar2 = *(char *)((longlong)puVar1[1] + 0x19);
  local_res8 = puVar1;
  puVar6 = (undefined8 *)puVar1[1];
  while (cVar2 == '\0') {
    if (*(int *)(puVar6 + 4) < param_2) {
      puVar5 = (undefined8 *)puVar6[2];
      puVar6 = local_res8;
    }
    else {
      puVar5 = (undefined8 *)*puVar6;
    }
    local_res8 = puVar6;
    puVar6 = puVar5;
    cVar2 = *(char *)((longlong)puVar5 + 0x19);
  }
  if ((local_res8 == puVar1) || (param_2 < *(int *)(local_res8 + 4))) {
    local_res8 = puVar1;
  }
  local_res10[0] = param_2;
  if (local_res8 == puVar1) {
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,4,"[%s@%d] Module id is not correct, id=%d",
                    "CModuleRstCache::ClearModuleHistoryResult",0x5d4,local_res10[0],uVar7);
    }
    uVar7 = 0xe0000007;
  }
  else {
    uVar7 = local_res8[5];
    iVar3 = _Mtx_lock(uVar7);
    if (iVar3 != 0) {
      std::_Throw_C_error(iVar3);
    }
    uVar4 = FUN_1800cf480(param_1 + 0x60,local_res10);
    FUN_1800cfd50(uVar4);
    cVar2 = FUN_18001dbc0(0);
    if (cVar2 != '\0') {
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,0,"[%s@%d] Clear module[%d] history result",
                    "CModuleRstCache::ClearModuleHistoryResult",0x5da,local_res10[0]);
    }
    iVar3 = _Mtx_unlock(uVar7);
    if (iVar3 != 0) {
      std::_Throw_C_error(iVar3);
    }
    uVar7 = 0;
  }
  return uVar7;
}

