
undefined8 FUN_180010380(int *param_1,uint param_2,int *param_3)

{
  int iVar1;
  undefined8 uVar2;
  ulonglong uVar3;
  uint uVar4;
  uint uVar6;
  uint *puVar8;
  uint *puVar9;
  ulonglong uVar5;
  ulonglong uVar7;
  
  uVar5 = 0;
  uVar4 = 0;
  if ((*param_1 + 1 <= param_3[1]) || (uVar2 = FUN_18000f0e4(param_3), (int)uVar2 == 0)) {
    iVar1 = *param_3;
    puVar8 = *(uint **)(param_3 + 4);
    param_3[2] = param_1[2];
    puVar9 = *(uint **)(param_1 + 4);
    uVar7 = uVar5;
    uVar6 = uVar4;
    if (0 < *param_1) {
      do {
        uVar6 = *puVar9;
        uVar4 = (int)uVar5 + 1;
        uVar5 = (ulonglong)uVar4;
        puVar9 = puVar9 + 1;
        uVar3 = (ulonglong)uVar6 * (ulonglong)param_2 + (uVar7 & 0xffffffff);
        uVar7 = uVar3 >> 0x1c;
        uVar6 = (uint)uVar7;
        *puVar8 = (uint)uVar3 & 0xfffffff;
        puVar8 = puVar8 + 1;
      } while ((int)uVar4 < *param_1);
    }
    *puVar8 = uVar6;
    if ((int)(uVar4 + 1) < iVar1) {
      func_0x000180746610(puVar8 + 1,0,(ulonglong)(iVar1 - (uVar4 + 1)) << 2);
    }
    *param_3 = *param_1 + 1;
    func_0x00018000db28(param_3);
    uVar2 = 0;
  }
  return uVar2;
}

