
undefined8 FUN_18000ff90(int *param_1,int *param_2,int param_3)

{
  int iVar1;
  int iVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  uint *puVar5;
  longlong lVar6;
  int iVar7;
  uint uVar8;
  uint *puVar9;
  int iVar10;
  
  iVar2 = *param_2 * 2 + 1;
  if ((iVar2 < 0x200) && (*param_2 < 0x100)) {
    uVar3 = FUN_18000d2b8();
  }
  else if ((iVar2 <= param_1[1]) || (uVar3 = FUN_18000f0e4(param_1,iVar2), (int)uVar3 == 0)) {
    *param_1 = iVar2;
    iVar2 = *param_2;
    iVar7 = 0;
    if (0 < iVar2) {
      lVar6 = 0;
      do {
        puVar9 = *(uint **)(param_2 + 4);
        iVar1 = *(int *)(lVar6 + *(longlong *)(param_1 + 4));
        uVar4 = 0;
        iVar10 = 0;
        puVar5 = (uint *)(*(longlong *)(param_1 + 4) + (longlong)iVar7 * 4);
        if (0 < iVar2) {
          do {
            uVar8 = *puVar9;
            iVar10 = iVar10 + 1;
            puVar9 = puVar9 + 1;
            uVar4 = (ulonglong)uVar8 * (ulonglong)(iVar1 * param_3 & 0xfffffff) + (ulonglong)*puVar5
                    + (uVar4 & 0xffffffff);
            *puVar5 = (uint)uVar4 & 0xfffffff;
            puVar5 = puVar5 + 1;
            uVar4 = uVar4 >> 0x1c;
          } while (iVar10 < *param_2);
          for (uVar8 = (uint)uVar4; uVar8 != 0; uVar8 = uVar8 >> 0x1c) {
            *puVar5 = *puVar5 + (int)uVar4;
            uVar8 = *puVar5;
            *puVar5 = *puVar5 & 0xfffffff;
            puVar5 = puVar5 + 1;
            uVar4 = (ulonglong)(uVar8 >> 0x1c);
          }
        }
        iVar2 = *param_2;
        iVar7 = iVar7 + 1;
        lVar6 = lVar6 + 4;
      } while (iVar7 < iVar2);
    }
    func_0x00018000db28(param_1);
    func_0x000180010e14(param_1,*param_2);
    iVar2 = func_0x00018000dc30(param_1,param_2);
    if (iVar2 == -1) {
      uVar3 = 0;
    }
    else {
      uVar3 = FUN_180012a44(param_1,param_2,param_1);
    }
  }
  return uVar3;
}

