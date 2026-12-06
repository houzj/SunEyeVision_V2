
int * FUN_18007d700(longlong param_1,int param_2)

{
  longlong lVar1;
  longlong *plVar2;
  char cVar3;
  int *piVar4;
  int iVar5;
  longlong lVar6;
  int *piVar7;
  int *piVar8;
  int *piVar9;
  int *piVar10;
  int *local_res8;
  int local_res10 [2];
  longlong local_res18;
  
  lVar1 = param_1 + 0x28;
  local_res10[0] = param_2;
  local_res18 = lVar1;
  iVar5 = _Mtx_lock(lVar1);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  plVar2 = (longlong *)(param_1 + 8);
  piVar4 = (int *)*plVar2;
  cVar3 = *(char *)((longlong)*(int **)(piVar4 + 2) + 0x19);
  local_res8 = piVar4;
  piVar10 = *(int **)(piVar4 + 2);
  while (cVar3 == '\0') {
    if (piVar10[8] < local_res10[0]) {
      piVar9 = *(int **)(piVar10 + 4);
      piVar10 = local_res8;
    }
    else {
      piVar9 = *(int **)piVar10;
    }
    local_res8 = piVar10;
    piVar10 = piVar9;
    cVar3 = *(char *)((longlong)piVar9 + 0x19);
  }
  if ((local_res8 == piVar4) || (local_res10[0] < local_res8[8])) {
    local_res8 = piVar4;
  }
  if (local_res8 == piVar4) {
    piVar9 = (int *)(param_1 + 0x18);
  }
  else {
    cVar3 = *(char *)((longlong)*(int **)(piVar4 + 2) + 0x19);
    piVar9 = piVar4;
    piVar8 = *(int **)(piVar4 + 2);
    while (cVar3 == '\0') {
      if (piVar8[8] < local_res10[0]) {
        piVar7 = *(int **)(piVar8 + 4);
        piVar8 = piVar9;
      }
      else {
        piVar7 = *(int **)piVar8;
      }
      piVar9 = piVar8;
      piVar8 = piVar7;
      cVar3 = *(char *)((longlong)piVar7 + 0x19);
    }
    if ((piVar9 == piVar4) || (local_res10[0] < piVar9[8])) {
      local_res8 = local_res10;
      lVar6 = FUN_18007eaf0(plVar2,piVar10,&local_res8);
      FUN_18007eb70(plVar2,&local_res8,piVar9,lVar6 + 0x20,lVar6);
      piVar9 = local_res8;
    }
    piVar9 = piVar9 + 10;
  }
  iVar5 = _Mtx_unlock(lVar1);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  return piVar9;
}

