
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int * FUN_18009e0b0(longlong param_1,undefined8 param_2)

{
  longlong *plVar1;
  char cVar2;
  int *piVar3;
  int iVar4;
  int *piVar5;
  longlong lVar6;
  int *piVar7;
  int *piVar8;
  int *local_res8;
  int local_res10 [2];
  
  local_res10[0] = (int)param_2;
  plVar1 = (longlong *)(param_1 + 0x30);
  piVar3 = (int *)*plVar1;
  cVar2 = *(char *)((longlong)*(int **)(piVar3 + 2) + 0x19);
  local_res8 = piVar3;
  piVar8 = *(int **)(piVar3 + 2);
  while (cVar2 == '\0') {
    if (piVar8[8] < local_res10[0]) {
      piVar7 = *(int **)(piVar8 + 4);
      piVar8 = local_res8;
    }
    else {
      piVar7 = *(int **)piVar8;
    }
    local_res8 = piVar8;
    piVar8 = piVar7;
    cVar2 = *(char *)((longlong)piVar7 + 0x19);
  }
  if ((local_res8 == piVar3) || (local_res10[0] < local_res8[8])) {
    local_res8 = piVar3;
  }
  if (local_res8 == piVar3) {
    piVar3 = (int *)(param_1 + 0x28);
    local_res8 = piVar3;
    iVar4 = _Mtx_lock(piVar3);
    if (iVar4 != 0) {
      std::_Throw_C_error(iVar4);
    }
    if ((DAT_1802b45c0 & 1) == 0) {
      DAT_1802b45c0 = DAT_1802b45c0 | 1;
      DAT_1802b45d0 = 0;
      _DAT_1802b45d8 = 0;
      DAT_1802b45d0 = FUN_18009f230();
      atexit(FUN_180203700);
    }
    iVar4 = _Mtx_unlock(piVar3);
    if (iVar4 != 0) {
      std::_Throw_C_error(iVar4);
    }
    local_res8 = (int *)&DAT_1802b45d0;
  }
  else {
    cVar2 = *(char *)((longlong)*(int **)(piVar3 + 2) + 0x19);
    piVar8 = piVar3;
    piVar7 = *(int **)(piVar3 + 2);
    while (cVar2 == '\0') {
      if (piVar7[8] < local_res10[0]) {
        piVar5 = *(int **)(piVar7 + 4);
        piVar7 = piVar8;
      }
      else {
        piVar5 = *(int **)piVar7;
      }
      piVar8 = piVar7;
      piVar7 = piVar5;
      cVar2 = *(char *)((longlong)piVar5 + 0x19);
    }
    if ((piVar8 == piVar3) || (local_res8 = piVar8, local_res10[0] < piVar8[8])) {
      local_res8 = local_res10;
      lVar6 = FUN_18009f410(plVar1,param_2,&local_res8);
      FUN_18009f490(plVar1,&local_res8,piVar8,lVar6 + 0x20,lVar6);
    }
    local_res8 = local_res8 + 10;
  }
  return local_res8;
}

