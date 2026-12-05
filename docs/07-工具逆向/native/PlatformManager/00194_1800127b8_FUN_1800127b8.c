
undefined8 FUN_1800127b8(int *param_1,int *param_2,undefined8 param_3,int param_4)

{
  int iVar1;
  uint uVar2;
  int iVar3;
  undefined8 uVar4;
  ulonglong uVar5;
  longlong lVar6;
  int iVar7;
  uint *puVar8;
  ulonglong uVar9;
  uint uVar10;
  ulonglong uVar11;
  uint *puVar12;
  int aiStack_48 [4];
  longlong lStack_38;
  
  iVar3 = *param_2;
  iVar1 = *param_1;
  if (iVar3 + 1 + iVar1 < 0x200) {
    if (iVar1 < iVar3) {
      iVar3 = iVar1;
    }
    if (iVar3 < 0x100) {
      uVar4 = FUN_18000d600(param_1,param_2,param_3,param_4);
      return uVar4;
    }
  }
  uVar4 = FUN_18000f260(aiStack_48);
  if ((int)uVar4 == 0) {
    iVar3 = *param_1;
    iVar1 = *param_2;
    lVar6 = 0;
    aiStack_48[0] = iVar1 + 1 + iVar3;
    uVar11 = (longlong)param_4;
    if (0 < iVar3) {
      do {
        iVar7 = (int)uVar11;
        uVar11 = 0;
        uVar10 = 0;
        uVar2 = *(uint *)(*(longlong *)(param_1 + 4) + lVar6 * 4);
        puVar8 = (uint *)(lStack_38 + (longlong)param_4 * 4);
        puVar12 = (uint *)(*(longlong *)(param_2 + 4) + (longlong)iVar7 * 4);
        if (iVar7 < iVar1) {
          uVar9 = (ulonglong)(uint)(iVar1 - iVar7);
          do {
            uVar10 = *puVar12;
            puVar12 = puVar12 + 1;
            uVar5 = (ulonglong)uVar10 * (ulonglong)uVar2 + (ulonglong)*puVar8 +
                    (uVar11 & 0xffffffff);
            uVar11 = uVar5 >> 0x1c;
            uVar10 = (uint)uVar11;
            *puVar8 = (uint)uVar5 & 0xfffffff;
            puVar8 = puVar8 + 1;
            uVar9 = uVar9 - 1;
          } while (uVar9 != 0);
        }
        lVar6 = lVar6 + 1;
        *puVar8 = uVar10;
        uVar11 = (ulonglong)(iVar7 - 1);
      } while (lVar6 < iVar3);
    }
    func_0x00018000db28(aiStack_48);
    func_0x00018000e82c(aiStack_48,param_3);
    FUN_18000db54(aiStack_48);
    uVar4 = 0;
  }
  return uVar4;
}

