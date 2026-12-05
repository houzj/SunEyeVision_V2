
void FUN_1806f8770(int *param_1,int param_2,int param_3)

{
  int *piVar1;
  int iVar2;
  int *piVar3;
  int iVar4;
  int aiStackX_10 [2];
  int aiStackX_18 [2];
  
  iVar4 = param_1[6];
  piVar1 = param_1 + 0xc;
  aiStackX_10[0] = param_2;
  aiStackX_18[0] = ((iVar4 - param_1[2]) - param_1[0xb]) + *param_1;
  piVar3 = aiStackX_10;
  if (param_2 <= aiStackX_18[0]) {
    piVar3 = aiStackX_18;
  }
  *piVar1 = *piVar3;
  iVar2 = -1;
  if (-1 < param_3) {
    iVar2 = param_3;
  }
  *(longlong *)(param_1 + 2) = *(longlong *)(param_1 + 2) + (longlong)param_1[0xb];
  param_1[0xd] = iVar2;
  piVar3 = param_1 + 10;
  if (*piVar1 < param_1[10]) {
    piVar3 = piVar1;
  }
  if (*piVar3 < iVar4) {
    iVar4 = iVar4 - *piVar3;
    param_1[0xb] = iVar4;
    *(longlong *)(param_1 + 2) = *(longlong *)(param_1 + 2) - (longlong)iVar4;
    return;
  }
  param_1[0xb] = 0;
  return;
}

