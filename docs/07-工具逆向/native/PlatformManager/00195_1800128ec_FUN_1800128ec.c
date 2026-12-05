
undefined8 FUN_1800128ec(int *param_1,undefined8 param_2)

{
  longlong lVar1;
  uint uVar2;
  int iVar3;
  undefined8 uVar4;
  int iVar5;
  ulonglong uVar6;
  longlong lVar7;
  longlong lVar8;
  longlong lVar9;
  ulonglong uVar10;
  longlong lVar11;
  ulonglong uVar12;
  ulonglong uVar13;
  uint *puVar14;
  ulonglong uVar15;
  int aiStack_48 [4];
  longlong lStack_38;
  
  iVar5 = *param_1;
  lVar7 = (longlong)iVar5;
  iVar3 = iVar5 * 2 + 1;
  uVar4 = FUN_18000f260(aiStack_48,iVar3);
  if ((int)uVar4 == 0) {
    if (0 < iVar5) {
      uVar10 = 1;
      lVar8 = 0;
      lVar11 = 0;
      lVar9 = lVar7;
      uVar15 = uVar10;
      do {
        uVar12 = (ulonglong)*(uint *)(lVar8 + *(longlong *)(param_1 + 4)) *
                 (ulonglong)*(uint *)(lVar8 + *(longlong *)(param_1 + 4)) +
                 (ulonglong)*(uint *)(lVar11 + lStack_38);
        uVar13 = uVar12 >> 0x1c;
        *(uint *)(lVar11 + lStack_38) = (uint)uVar12 & 0xfffffff;
        uVar2 = *(uint *)(lVar8 + *(longlong *)(param_1 + 4));
        puVar14 = (uint *)(lStack_38 + (longlong)(int)uVar10 * 4);
        if ((longlong)uVar15 < lVar7) {
          uVar12 = uVar15;
          do {
            lVar1 = uVar12 * 4;
            uVar12 = uVar12 + 1;
            uVar6 = (ulonglong)*puVar14 +
                    (ulonglong)*(uint *)(*(longlong *)(param_1 + 4) + lVar1) * (ulonglong)uVar2 * 2
                    + (uVar13 & 0xffffffff);
            uVar13 = uVar6 >> 0x1c & 0xffffffff;
            *puVar14 = (uint)uVar6 & 0xfffffff;
            puVar14 = puVar14 + 1;
          } while ((longlong)uVar12 < lVar7);
        }
        iVar5 = (int)uVar13;
        while (iVar5 != 0) {
          uVar12 = (ulonglong)*puVar14 + (uVar13 & 0xffffffff);
          uVar13 = uVar12 >> 0x1c;
          *puVar14 = (uint)uVar12 & 0xfffffff;
          puVar14 = puVar14 + 1;
          iVar5 = (int)uVar13;
        }
        uVar10 = (ulonglong)((int)uVar10 + 2);
        lVar11 = lVar11 + 8;
        lVar8 = lVar8 + 4;
        uVar15 = uVar15 + 1;
        lVar9 = lVar9 + -1;
      } while (lVar9 != 0);
    }
    aiStack_48[0] = iVar3;
    func_0x00018000db28(aiStack_48);
    func_0x00018000e82c(aiStack_48,param_2);
    FUN_18000db54(aiStack_48);
    uVar4 = 0;
  }
  return uVar4;
}

