
/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18000d49c(int *param_1,int *param_2,int *param_3,int param_4)

{
  int iVar1;
  int iVar2;
  longlong lVar3;
  int iVar4;
  uint uVar5;
  uint uVar6;
  int iVar7;
  ulonglong uVar8;
  uint *puVar9;
  uint *puVar10;
  ulonglong uVar11;
  ulonglong uVar12;
  int iVar13;
  longlong lVar14;
  undefined1 auStack_878 [32];
  int *piStack_858;
  uint auStack_84c [513];
  ulonglong uStack_48;
  
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_878;
  uVar11 = 0;
  piStack_858 = param_3;
  if ((param_4 <= param_3[1]) || (iVar4 = FUN_18000f0e4(param_3,param_4), iVar4 == 0)) {
    iVar2 = *param_1;
    iVar4 = *param_2 + iVar2;
    if (param_4 < iVar4) {
      iVar4 = param_4;
    }
    if (0 < iVar4) {
      lVar14 = *(longlong *)(param_1 + 4);
      lVar3 = *(longlong *)(param_2 + 4);
      iVar1 = *param_2 + -1;
      uVar12 = uVar11;
      uVar8 = uVar11;
      do {
        iVar13 = (int)uVar8;
        iVar7 = iVar13;
        if (iVar1 < iVar13) {
          iVar7 = iVar1;
        }
        puVar9 = (uint *)(lVar14 + (longlong)(iVar13 - iVar7) * 4);
        puVar10 = (uint *)(lVar3 + (longlong)iVar7 * 4);
        uVar5 = iVar2 - (iVar13 - iVar7);
        uVar6 = iVar7 + 1U;
        if ((int)uVar5 < (int)(iVar7 + 1U)) {
          uVar6 = uVar5;
        }
        uVar8 = (ulonglong)uVar6;
        if (0 < (int)uVar6) {
          do {
            uVar6 = *puVar10;
            uVar5 = *puVar9;
            puVar10 = puVar10 + -1;
            puVar9 = puVar9 + 1;
            uVar11 = uVar11 + (ulonglong)uVar6 * (ulonglong)uVar5;
            uVar8 = uVar8 - 1;
          } while (uVar8 != 0);
        }
        uVar12 = uVar12 + 1;
        uVar8 = (ulonglong)(iVar13 + 1);
        uVar6 = (uint)uVar11;
        uVar11 = uVar11 >> 0x1c;
        auStack_84c[uVar12] = uVar6 & 0xfffffff;
        param_3 = piStack_858;
      } while ((longlong)uVar12 < (longlong)iVar4);
    }
    iVar2 = *param_3;
    lVar14 = *(longlong *)(param_3 + 4);
    *param_3 = iVar4;
    uVar5 = iVar4 + 1;
    uVar6 = 0;
    if (0 < (int)uVar5) {
      func_0x000180746604(lVar14,auStack_84c + 1,(ulonglong)uVar5 << 2);
      lVar14 = lVar14 + (ulonglong)uVar5 * 4;
      uVar6 = uVar5;
    }
    if ((int)uVar6 < iVar2) {
      func_0x000180746610(lVar14,0,(ulonglong)(iVar2 - uVar6) << 2);
    }
    func_0x00018000db28(param_3);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_878);
  return;
}

