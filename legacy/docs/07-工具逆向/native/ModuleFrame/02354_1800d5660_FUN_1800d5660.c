
bool FUN_1800d5660(longlong param_1,int param_2,ulonglong param_3)

{
  char cVar1;
  int *piVar2;
  int *piVar3;
  longlong lVar4;
  int *piVar5;
  int *piVar6;
  int *local_res8;
  int local_30 [2];
  ulonglong local_28;
  
  FUN_1801e56b0();
  piVar2 = *(int **)(param_1 + 0x60);
  cVar1 = *(char *)((longlong)*(int **)(piVar2 + 2) + 0x19);
  piVar5 = piVar2;
  piVar3 = *(int **)(piVar2 + 2);
  while (cVar1 == '\0') {
    if ((piVar3[8] < param_2) || ((piVar3[8] <= param_2 && (*(ulonglong *)(piVar3 + 10) < param_3)))
       ) {
      piVar6 = *(int **)(piVar3 + 4);
    }
    else {
      piVar6 = *(int **)piVar3;
      piVar5 = piVar3;
    }
    piVar3 = piVar6;
    cVar1 = *(char *)((longlong)piVar6 + 0x19);
  }
  local_30[0] = param_2;
  local_28 = param_3;
  if (((piVar5 == piVar2) || (param_2 < piVar5[8])) ||
     ((param_2 <= piVar5[8] && (param_3 < *(ulonglong *)(piVar5 + 10))))) {
    local_res8 = local_30;
    lVar4 = FUN_1800d7460(param_1 + 0x60);
    FUN_1800d74e0(param_1 + 0x60,&local_res8,piVar5,lVar4 + 0x20,lVar4);
    piVar5 = local_res8;
  }
  lVar4 = *(longlong *)(piVar5 + 0xe);
  FUN_1801e5770(param_1);
  return lVar4 == 0;
}

