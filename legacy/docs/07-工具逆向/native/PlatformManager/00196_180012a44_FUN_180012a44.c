
undefined8 FUN_180012a44(int *param_1,uint *param_2,int *param_3)

{
  int iVar1;
  uint uVar2;
  int iVar3;
  int iVar4;
  int iVar5;
  uint uVar6;
  undefined8 uVar7;
  uint *puVar8;
  uint uVar9;
  int *piVar10;
  longlong lVar11;
  ulonglong uVar12;
  int *piVar13;
  
  iVar1 = *param_1;
  uVar2 = *param_2;
  uVar12 = (ulonglong)uVar2;
  uVar6 = 0;
  if ((iVar1 <= param_3[1]) || (uVar7 = FUN_18000f0e4(param_3,iVar1), (int)uVar7 == 0)) {
    iVar3 = *param_3;
    puVar8 = *(uint **)(param_3 + 4);
    *param_3 = iVar1;
    piVar13 = *(int **)(param_2 + 4);
    piVar10 = *(int **)(param_1 + 4);
    uVar9 = 0;
    if (0 < (int)uVar2) {
      do {
        iVar4 = *piVar10;
        piVar10 = piVar10 + 1;
        iVar5 = *piVar13;
        piVar13 = piVar13 + 1;
        uVar6 = (iVar4 - iVar5) - uVar6;
        *puVar8 = uVar6 & 0xfffffff;
        puVar8 = puVar8 + 1;
        uVar6 = uVar6 >> 0x1f;
        uVar12 = uVar12 - 1;
        uVar9 = uVar2;
      } while (uVar12 != 0);
    }
    if ((int)uVar9 < iVar1) {
      lVar11 = (longlong)piVar10 - (longlong)puVar8;
      uVar12 = (ulonglong)(iVar1 - uVar9);
      do {
        uVar6 = *(int *)(lVar11 + (longlong)puVar8) - uVar6;
        *puVar8 = uVar6;
        *puVar8 = *puVar8 & 0xfffffff;
        uVar6 = uVar6 >> 0x1f;
        puVar8 = puVar8 + 1;
        uVar12 = uVar12 - 1;
      } while (uVar12 != 0);
    }
    if (*param_3 < iVar3) {
      func_0x000180746610(puVar8,0,(ulonglong)(uint)(iVar3 - *param_3) << 2);
    }
    func_0x00018000db28(param_3);
    uVar7 = 0;
  }
  return uVar7;
}

