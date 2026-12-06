
undefined8 FUN_18007d650(longlong param_1,int param_2)

{
  char cVar1;
  undefined8 *puVar2;
  int iVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *local_res8;
  int local_res10 [2];
  
  local_res10[0] = param_2;
  iVar3 = _Mtx_lock(param_1 + 0x28);
  if (iVar3 != 0) {
    std::_Throw_C_error(iVar3);
  }
  puVar2 = *(undefined8 **)(param_1 + 8);
  cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
  local_res8 = puVar2;
  puVar5 = (undefined8 *)puVar2[1];
  while (cVar1 == '\0') {
    if (*(int *)(puVar5 + 4) < param_2) {
      puVar4 = (undefined8 *)puVar5[2];
      puVar5 = local_res8;
    }
    else {
      puVar4 = (undefined8 *)*puVar5;
    }
    local_res8 = puVar5;
    puVar5 = puVar4;
    cVar1 = *(char *)((longlong)puVar4 + 0x19);
  }
  if ((local_res8 == puVar2) || (param_2 < *(int *)(local_res8 + 4))) {
    local_res8 = puVar2;
  }
  if (local_res8 != puVar2) {
    FUN_18007db30(param_1 + 8,local_res10);
  }
  iVar3 = _Mtx_unlock(param_1 + 0x28);
  if (iVar3 != 0) {
    std::_Throw_C_error(iVar3);
  }
  return 0;
}

