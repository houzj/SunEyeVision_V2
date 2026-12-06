
int FUN_1801a6160(int *param_1,int param_2)

{
  int *piVar1;
  int iVar2;
  int iVar3;
  int *piVar4;
  int local_res10 [6];
  
  iVar3 = param_1[6];
  local_res10[0] = param_1[10];
  piVar4 = param_1 + 10;
  iVar2 = ((iVar3 - param_1[2]) - param_1[0xb]) + *param_1;
  if ((param_2 < 0) || (0x7fffffff - iVar2 < param_2)) {
    *piVar4 = 0x7fffffff;
  }
  else {
    *piVar4 = iVar2 + param_2;
  }
  piVar1 = local_res10;
  if (*piVar4 <= local_res10[0]) {
    piVar1 = piVar4;
  }
  *piVar4 = *piVar1;
  *(longlong *)(param_1 + 2) = *(longlong *)(param_1 + 2) + (longlong)param_1[0xb];
  if (param_1[0xc] < *piVar4) {
    piVar4 = param_1 + 0xc;
  }
  if (*piVar4 < iVar3) {
    iVar3 = iVar3 - *piVar4;
    param_1[0xb] = iVar3;
    *(longlong *)(param_1 + 2) = *(longlong *)(param_1 + 2) - (longlong)iVar3;
    return local_res10[0];
  }
  param_1[0xb] = 0;
  return local_res10[0];
}

