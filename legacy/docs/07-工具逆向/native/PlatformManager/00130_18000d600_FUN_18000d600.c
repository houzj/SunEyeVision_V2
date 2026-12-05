
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18000d600(int *param_1,int *param_2,int *param_3,int param_4)

{
  int iVar1;
  int iVar2;
  longlong lVar3;
  int iVar4;
  uint uVar5;
  uint uVar6;
  int iVar7;
  ulonglong uVar8;
  longlong lVar9;
  longlong lVar10;
  uint *puVar11;
  longlong lVar12;
  ulonglong uVar13;
  int iVar14;
  uint *puVar15;
  longlong lVar16;
  undefined1 auStack_888 [32];
  int *piStack_868;
  uint uStack_85c;
  undefined1 auStack_858 [2048];
  ulonglong uStack_58;
  
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_888;
  lVar10 = (longlong)param_4;
  piStack_868 = param_3;
  if ((*param_2 + *param_1 <= param_3[1]) || (iVar4 = FUN_18000f0e4(param_3), iVar4 == 0)) {
    iVar2 = *param_1;
    uVar13 = 0;
    iVar4 = iVar2 + *param_2;
    lVar9 = (longlong)iVar4;
    if (lVar10 < lVar9) {
      lVar16 = *(longlong *)(param_1 + 4);
      lVar3 = *(longlong *)(param_2 + 4);
      iVar1 = *param_2 + -1;
      lVar12 = lVar10;
      iVar14 = param_4;
      do {
        iVar7 = iVar14;
        if (iVar1 < iVar14) {
          iVar7 = iVar1;
        }
        puVar11 = (uint *)(lVar16 + (longlong)(iVar14 - iVar7) * 4);
        puVar15 = (uint *)(lVar3 + (longlong)iVar7 * 4);
        uVar5 = iVar2 - (iVar14 - iVar7);
        uVar6 = iVar7 + 1U;
        if ((int)uVar5 < (int)(iVar7 + 1U)) {
          uVar6 = uVar5;
        }
        uVar8 = (ulonglong)uVar6;
        if (0 < (int)uVar6) {
          do {
            uVar6 = *puVar15;
            uVar5 = *puVar11;
            puVar15 = puVar15 + -1;
            puVar11 = puVar11 + 1;
            uVar13 = uVar13 + (ulonglong)uVar6 * (ulonglong)uVar5;
            uVar8 = uVar8 - 1;
          } while (uVar8 != 0);
        }
        lVar12 = lVar12 + 1;
        iVar14 = iVar14 + 1;
        uVar6 = (uint)uVar13;
        uVar13 = uVar13 >> 0x1c;
        (&uStack_85c)[lVar12] = uVar6 & 0xfffffff;
        param_3 = piStack_868;
      } while (lVar12 < lVar9);
    }
    iVar2 = *param_3;
    *param_3 = iVar4;
    lVar16 = *(longlong *)(param_3 + 4) + lVar10 * 4;
    if (lVar10 < lVar9) {
      lVar9 = lVar9 - lVar10;
      func_0x000180746604(lVar16,auStack_858 + lVar10 * 4,lVar9 * 4);
      param_4 = param_4 + (int)lVar9;
      lVar16 = lVar16 + lVar9 * 4;
    }
    if (param_4 < iVar2) {
      func_0x000180746610(lVar16,0,(ulonglong)(uint)(iVar2 - param_4) << 2);
    }
    func_0x00018000db28(param_3);
  }
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_888);
  return;
}

