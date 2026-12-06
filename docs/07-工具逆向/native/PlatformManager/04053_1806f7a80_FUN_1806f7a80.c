
int FUN_1806f7a80(int *param_1)

{
  byte *pbVar1;
  int *piVar2;
  longlong lVar3;
  int iVar4;
  byte bVar5;
  uint uVar6;
  uint uVar7;
  int iVar8;
  int *piVar9;
  bool bVar10;
  int aiStackX_10 [6];
  
  pbVar1 = *(byte **)param_1;
  bVar5 = 0;
  if (pbVar1 < *(byte **)(param_1 + 2)) {
    bVar5 = *pbVar1;
    uVar6 = (uint)bVar5;
    if (bVar5 < 0x80) {
      *(byte **)param_1 = pbVar1 + 1;
      bVar10 = true;
      goto code_r0x0001806f7abd;
    }
  }
  lVar3 = FUN_1806f7de0(param_1,bVar5);
  bVar10 = -1 < lVar3;
  uVar6 = (uint)lVar3;
code_r0x0001806f7abd:
  uVar7 = 0;
  if (bVar10) {
    uVar7 = uVar6;
  }
  iVar8 = param_1[6];
  aiStackX_10[0] = param_1[10];
  piVar9 = param_1 + 10;
  iVar4 = ((iVar8 - param_1[2]) - param_1[0xb]) + *param_1;
  if (((int)uVar7 < 0) || (0x7fffffff - iVar4 < (int)uVar7)) {
    *piVar9 = 0x7fffffff;
  }
  else {
    *piVar9 = iVar4 + uVar7;
  }
  piVar2 = aiStackX_10;
  if (*piVar9 <= aiStackX_10[0]) {
    piVar2 = piVar9;
  }
  *piVar9 = *piVar2;
  *(longlong *)(param_1 + 2) = *(longlong *)(param_1 + 2) + (longlong)param_1[0xb];
  if (param_1[0xc] < *piVar9) {
    piVar9 = param_1 + 0xc;
  }
  if (*piVar9 < iVar8) {
    iVar8 = iVar8 - *piVar9;
    param_1[0xb] = iVar8;
    *(longlong *)(param_1 + 2) = *(longlong *)(param_1 + 2) - (longlong)iVar8;
    return aiStackX_10[0];
  }
  param_1[0xb] = 0;
  return aiStackX_10[0];
}

