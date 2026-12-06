
undefined8 FUN_180012064(uint *param_1,uint *param_2,int *param_3)

{
  int iVar1;
  int iVar2;
  int iVar3;
  uint uVar4;
  undefined8 uVar5;
  uint uVar6;
  uint uVar7;
  ulonglong uVar8;
  longlong lVar9;
  uint *puVar10;
  int *piVar11;
  int *piVar12;
  uint uVar13;
  uint *puVar14;
  
  uVar13 = *param_1;
  if ((int)*param_2 < (int)uVar13) {
    puVar14 = param_1;
    uVar7 = uVar13;
    uVar13 = *param_2;
  }
  else {
    uVar7 = *param_2;
    puVar14 = param_2;
  }
  iVar2 = uVar7 + 1;
  uVar4 = 0;
  if ((param_3[1] < iVar2) && (uVar5 = FUN_18000f0e4(param_3,iVar2), (int)uVar5 != 0)) {
    return uVar5;
  }
  iVar1 = *param_3;
  puVar10 = *(uint **)(param_3 + 4);
  *param_3 = iVar2;
  piVar12 = *(int **)(param_2 + 4);
  piVar11 = *(int **)(param_1 + 4);
  uVar6 = 0;
  if (0 < (int)uVar13) {
    uVar8 = (ulonglong)uVar13;
    do {
      iVar2 = *piVar12;
      piVar12 = piVar12 + 1;
      iVar3 = *piVar11;
      piVar11 = piVar11 + 1;
      uVar4 = iVar2 + iVar3 + uVar4;
      *puVar10 = uVar4 & 0xfffffff;
      puVar10 = puVar10 + 1;
      uVar4 = uVar4 >> 0x1c;
      uVar8 = uVar8 - 1;
      uVar6 = uVar13;
    } while (uVar8 != 0);
  }
  if (uVar13 != uVar7) {
    for (lVar9 = (longlong)(int)uVar6; lVar9 < (int)uVar7; lVar9 = lVar9 + 1) {
      uVar4 = uVar4 + *(int *)(*(longlong *)(puVar14 + 4) + lVar9 * 4);
      *puVar10 = uVar4;
      *puVar10 = *puVar10 & 0xfffffff;
      puVar10 = puVar10 + 1;
      uVar4 = uVar4 >> 0x1c;
    }
  }
  *puVar10 = uVar4;
  if (*param_3 < iVar1) {
    func_0x000180746610(puVar10 + 1,0,(ulonglong)(uint)(iVar1 - *param_3) << 2);
  }
  func_0x00018000db28(param_3);
  return 0;
}

