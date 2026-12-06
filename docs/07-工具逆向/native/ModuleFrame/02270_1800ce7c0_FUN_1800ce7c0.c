
undefined8 FUN_1800ce7c0(longlong param_1,int param_2,undefined4 param_3)

{
  undefined8 *puVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  undefined8 *local_res8;
  int local_res10 [2];
  undefined8 uVar8;
  
  uVar8 = 0xfffffffffffffffe;
  puVar1 = *(undefined8 **)(param_1 + 0x88);
  cVar2 = *(char *)((longlong)puVar1[1] + 0x19);
  local_res8 = puVar1;
  puVar7 = (undefined8 *)puVar1[1];
  while (cVar2 == '\0') {
    if (*(int *)(puVar7 + 4) < param_2) {
      puVar6 = (undefined8 *)puVar7[2];
      puVar7 = local_res8;
    }
    else {
      puVar6 = (undefined8 *)*puVar7;
    }
    local_res8 = puVar7;
    puVar7 = puVar6;
    cVar2 = *(char *)((longlong)puVar6 + 0x19);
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
                    "CModuleRstCache::SetModuleHistroyRstLimt",0x5e3,local_res10[0],uVar8);
    }
    uVar8 = 0xe0000007;
  }
  else {
    uVar8 = local_res8[5];
    iVar3 = _Mtx_lock(uVar8);
    if (iVar3 != 0) {
      std::_Throw_C_error(iVar3);
    }
    lVar5 = FUN_1800cf480(param_1 + 0x60,local_res10);
    *(undefined4 *)(lVar5 + 0x10) = param_3;
    iVar3 = _Mtx_unlock(uVar8);
    if (iVar3 != 0) {
      std::_Throw_C_error(iVar3);
    }
    uVar8 = 0;
  }
  return uVar8;
}

