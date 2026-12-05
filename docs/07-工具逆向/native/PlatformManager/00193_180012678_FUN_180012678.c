
undefined8 FUN_180012678(uint *param_1,uint *param_2,undefined8 param_3,uint param_4)

{
  uint uVar1;
  uint uVar2;
  uint uVar3;
  undefined8 uVar4;
  ulonglong uVar5;
  longlong lVar6;
  uint *puVar7;
  int iVar8;
  uint uVar9;
  ulonglong uVar10;
  uint uVar11;
  uint *puVar12;
  uint uVar13;
  ulonglong uVar14;
  uint auStack_48 [4];
  longlong lStack_38;
  
  if ((int)param_4 < 0x200) {
    uVar3 = *param_2;
    if ((int)*param_1 < (int)*param_2) {
      uVar3 = *param_1;
    }
    if ((int)uVar3 < 0x100) {
      uVar4 = FUN_18000d49c();
      return uVar4;
    }
  }
  uVar4 = FUN_18000f260(auStack_48);
  if ((int)uVar4 == 0) {
    uVar3 = *param_1;
    iVar8 = 0;
    lVar6 = 0;
    uVar9 = param_4;
    if (0 < (longlong)(int)uVar3) {
      do {
        puVar7 = *(uint **)(param_2 + 4);
        uVar14 = 0;
        uVar13 = 0;
        uVar1 = *(uint *)(*(longlong *)(param_1 + 4) + lVar6 * 4);
        uVar2 = uVar9;
        if ((int)*param_2 < (int)uVar9) {
          uVar2 = *param_2;
        }
        uVar10 = (ulonglong)uVar2;
        puVar12 = (uint *)(lStack_38 + (longlong)iVar8 * 4);
        uVar11 = 0;
        if (0 < (int)uVar2) {
          do {
            uVar13 = *puVar7;
            puVar7 = puVar7 + 1;
            uVar5 = (ulonglong)uVar13 * (ulonglong)uVar1 + (ulonglong)*puVar12 +
                    (uVar14 & 0xffffffff);
            uVar14 = uVar5 >> 0x1c;
            uVar13 = (uint)uVar14;
            *puVar12 = (uint)uVar5 & 0xfffffff;
            puVar12 = puVar12 + 1;
            uVar10 = uVar10 - 1;
            uVar11 = uVar2;
          } while (uVar10 != 0);
        }
        if ((int)(uVar11 + iVar8) < (int)param_4) {
          *puVar12 = uVar13;
        }
        lVar6 = lVar6 + 1;
        iVar8 = iVar8 + 1;
        uVar9 = uVar9 - 1;
      } while (lVar6 < (int)uVar3);
    }
    auStack_48[0] = param_4;
    func_0x00018000db28(auStack_48);
    func_0x00018000e82c(auStack_48,param_3);
    FUN_18000db54(auStack_48);
    uVar4 = 0;
  }
  return uVar4;
}

