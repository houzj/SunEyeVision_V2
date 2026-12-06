
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int * FUN_1800bec10(longlong param_1,undefined8 param_2)

{
  longlong *plVar1;
  char cVar2;
  int *piVar3;
  int *piVar4;
  longlong lVar5;
  int *piVar6;
  int *piVar7;
  int *local_res8;
  int local_res10 [2];
  
  local_res10[0] = (int)param_2;
  plVar1 = (longlong *)(param_1 + 0x28);
  piVar3 = (int *)*plVar1;
  cVar2 = *(char *)((longlong)*(int **)(piVar3 + 2) + 0x19);
  local_res8 = piVar3;
  piVar7 = *(int **)(piVar3 + 2);
  while (cVar2 == '\0') {
    if (piVar7[8] < local_res10[0]) {
      piVar6 = *(int **)(piVar7 + 4);
      piVar7 = local_res8;
    }
    else {
      piVar6 = *(int **)piVar7;
    }
    local_res8 = piVar7;
    piVar7 = piVar6;
    cVar2 = *(char *)((longlong)piVar6 + 0x19);
  }
  if ((local_res8 == piVar3) || (local_res10[0] < local_res8[8])) {
    local_res8 = piVar3;
  }
  if (local_res8 == piVar3) {
    if ((DAT_1802b45e0 & 1) == 0) {
      DAT_1802b45e0 = DAT_1802b45e0 | 1;
      DAT_1802b45f0 = 0;
      _DAT_1802b45f8 = 0;
      DAT_1802b45f0 = FUN_18009f230(piVar3,0,0);
      atexit(FUN_180203750);
    }
    local_res8 = (int *)&DAT_1802b45f0;
  }
  else {
    cVar2 = *(char *)((longlong)*(int **)(piVar3 + 2) + 0x19);
    piVar7 = piVar3;
    piVar6 = *(int **)(piVar3 + 2);
    while (cVar2 == '\0') {
      if (piVar6[8] < local_res10[0]) {
        piVar4 = *(int **)(piVar6 + 4);
        piVar6 = piVar7;
      }
      else {
        piVar4 = *(int **)piVar6;
      }
      piVar7 = piVar6;
      piVar6 = piVar4;
      cVar2 = *(char *)((longlong)piVar4 + 0x19);
    }
    if ((piVar7 == piVar3) || (local_res8 = piVar7, local_res10[0] < piVar7[8])) {
      local_res8 = local_res10;
      lVar5 = FUN_18009f410(plVar1,param_2,&local_res8);
      FUN_18009f490(plVar1,&local_res8,piVar7,lVar5 + 0x20,lVar5);
    }
    local_res8 = local_res8 + 10;
  }
  return local_res8;
}

