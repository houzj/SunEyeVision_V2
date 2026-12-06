
undefined8 FUN_1800d5c90(longlong param_1,undefined8 param_2,ulonglong param_3)

{
  char cVar1;
  int *piVar2;
  int *piVar3;
  DWORD DVar4;
  int *piVar5;
  longlong lVar6;
  undefined8 uVar7;
  undefined4 extraout_var;
  int *piVar8;
  int *local_res8;
  int local_18 [2];
  ulonglong local_10;
  
  piVar2 = *(int **)(param_1 + 0x20);
  local_18[0] = (int)param_2;
  cVar1 = *(char *)((longlong)*(int **)(piVar2 + 2) + 0x19);
  piVar8 = piVar2;
  piVar3 = *(int **)(piVar2 + 2);
  while (cVar1 == '\0') {
    if ((piVar3[8] < local_18[0]) ||
       ((piVar3[8] <= local_18[0] && (*(ulonglong *)(piVar3 + 10) < param_3)))) {
      piVar5 = *(int **)(piVar3 + 4);
    }
    else {
      piVar5 = *(int **)piVar3;
      piVar8 = piVar3;
    }
    piVar3 = piVar5;
    cVar1 = *(char *)((longlong)piVar5 + 0x19);
  }
  local_res8 = piVar2;
  if (((piVar8 != piVar2) && (piVar8[8] <= local_18[0])) &&
     ((piVar8[8] < local_18[0] || (*(ulonglong *)(piVar8 + 10) <= param_3)))) {
    local_res8 = piVar8;
  }
  if (local_res8 == piVar2) {
    return CONCAT71((int7)((ulonglong)piVar2 >> 8),1);
  }
  cVar1 = *(char *)((longlong)*(int **)(piVar2 + 2) + 0x19);
  piVar8 = piVar2;
  piVar3 = *(int **)(piVar2 + 2);
  while (cVar1 == '\0') {
    if ((piVar3[8] < local_18[0]) ||
       ((piVar3[8] <= local_18[0] && (*(ulonglong *)(piVar3 + 10) < param_3)))) {
      piVar5 = *(int **)(piVar3 + 4);
    }
    else {
      piVar5 = *(int **)piVar3;
      piVar8 = piVar3;
    }
    piVar3 = piVar5;
    cVar1 = *(char *)((longlong)piVar5 + 0x19);
  }
  local_10 = param_3;
  if (((piVar8 == piVar2) || (local_18[0] < piVar8[8])) ||
     ((local_18[0] <= piVar8[8] && (param_3 < *(ulonglong *)(piVar8 + 10))))) {
    local_res8 = local_18;
    lVar6 = FUN_1800d7140(param_1 + 0x20,param_2,&local_res8);
    FUN_1800d7180(param_1 + 0x20,&local_res8,piVar8,lVar6 + 0x20,lVar6);
    piVar8 = local_res8;
  }
  DVar4 = WaitForSingleObject(*(HANDLE *)(piVar8 + 0xc),0);
  uVar7 = 0;
  if (((DVar4 & 0xffffff7f) != 0) && (uVar7 = 0x102, DVar4 != 0x102)) {
    DVar4 = GetLastError();
    return CONCAT71((int7)(CONCAT44(extraout_var,DVar4) >> 8),DVar4 == 0);
  }
  return CONCAT71((int7)((ulonglong)uVar7 >> 8),(int)uVar7 == 0);
}

