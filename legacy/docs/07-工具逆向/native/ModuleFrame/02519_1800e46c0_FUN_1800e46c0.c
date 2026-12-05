
undefined8 FUN_1800e46c0(longlong param_1,int param_2,undefined4 param_3,int *param_4)

{
  longlong *plVar1;
  char cVar2;
  undefined8 *puVar3;
  int iVar4;
  longlong lVar5;
  longlong lVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined8 *local_res8;
  int local_res10 [2];
  undefined4 local_res18 [4];
  
  plVar1 = (longlong *)(param_1 + 0x18);
  puVar3 = (undefined8 *)*plVar1;
  cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
  local_res8 = puVar3;
  puVar9 = (undefined8 *)puVar3[1];
  while (cVar2 == '\0') {
    if (*(int *)(puVar9 + 4) < param_2) {
      puVar8 = (undefined8 *)puVar9[2];
      puVar9 = local_res8;
    }
    else {
      puVar8 = (undefined8 *)*puVar9;
    }
    local_res8 = puVar9;
    puVar9 = puVar8;
    cVar2 = *(char *)((longlong)puVar8 + 0x19);
  }
  if ((local_res8 == puVar3) || (param_2 < *(int *)(local_res8 + 4))) {
    local_res8 = puVar3;
  }
  if (local_res8 == puVar3) {
    uVar7 = 0xe0000001;
  }
  else {
    local_res10[0] = param_2;
    local_res18[0] = param_3;
    iVar4 = _Mtx_lock(param_1 + 0x28);
    if (iVar4 != 0) {
      std::_Throw_C_error(iVar4);
    }
    lVar5 = FUN_1800e4900(plVar1,local_res10);
    FUN_18006ded0(lVar5 + 0x10,local_res18);
    lVar5 = FUN_1800e4900(plVar1,local_res10);
    iVar4 = (int)*(undefined8 *)(lVar5 + 0x18);
    *param_4 = iVar4;
    if (iVar4 == 0) {
      lVar6 = FUN_1800e4900(plVar1,local_res10);
      lVar5 = FUN_1800e4900(plVar1,local_res10);
      lVar5 = lVar5 + 0x10;
      if (lVar5 != lVar6) {
        FUN_180070280(lVar5);
        FUN_180077c20(lVar5,lVar6,0);
      }
    }
    iVar4 = _Mtx_unlock(param_1 + 0x28);
    if (iVar4 != 0) {
      std::_Throw_C_error(iVar4);
    }
    uVar7 = 0;
  }
  return uVar7;
}

