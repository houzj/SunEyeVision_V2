
undefined8 FUN_18000e738(int *param_1,uint *param_2,ulonglong param_3)

{
  uint uVar1;
  int iVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  uint *puVar5;
  uint uVar6;
  ulonglong uVar7;
  uint *puVar8;
  ulonglong uVar9;
  
  uVar1 = *param_2;
  if (((int)(uVar1 * 2) <= param_1[1]) || (uVar3 = FUN_18000f0e4(), (int)uVar3 == 0)) {
    while( true ) {
      puVar5 = *(uint **)(param_1 + 4);
      uVar7 = 0;
      uVar6 = 0;
      puVar8 = puVar5 + (int)uVar1;
      uVar9 = (ulonglong)uVar1;
      if (0 < (int)uVar1) {
        do {
          uVar6 = *puVar8;
          puVar8 = puVar8 + 1;
          uVar4 = (ulonglong)uVar6 * (param_3 & 0xffffffff) + (ulonglong)*puVar5 +
                  (uVar7 & 0xffffffff);
          uVar7 = uVar4 >> 0x1c;
          uVar6 = (uint)uVar7;
          *puVar5 = (uint)uVar4 & 0xfffffff;
          puVar5 = puVar5 + 1;
          uVar9 = uVar9 - 1;
        } while (uVar9 != 0);
      }
      *puVar5 = uVar6;
      iVar2 = uVar1 + 1;
      if ((int)(uVar1 + 1) < *param_1) {
        do {
          puVar5 = puVar5 + 1;
          *puVar5 = 0;
          iVar2 = iVar2 + 1;
        } while (iVar2 < *param_1);
      }
      func_0x00018000db28(param_1);
      iVar2 = func_0x00018000dc30(param_1,param_2);
      if (iVar2 == -1) break;
      FUN_180012a44(param_1,param_2);
    }
    uVar3 = 0;
  }
  return uVar3;
}

