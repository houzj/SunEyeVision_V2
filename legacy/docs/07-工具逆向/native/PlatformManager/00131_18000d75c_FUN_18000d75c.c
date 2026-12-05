
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18000d75c(int *param_1,int *param_2)

{
  uint uVar1;
  longlong lVar2;
  int iVar3;
  int iVar4;
  uint uVar5;
  uint *puVar6;
  int iVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  ulonglong uVar11;
  longlong lVar12;
  int iVar13;
  ulonglong uVar14;
  ulonglong uVar15;
  uint *puVar16;
  int iVar17;
  undefined1 auStack_878 [32];
  int *piStack_858;
  uint auStack_84c [513];
  ulonglong uStack_48;
  
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_878;
  uVar11 = 0;
  iVar3 = *param_1 * 2;
  piStack_858 = param_2;
  if ((iVar3 <= param_2[1]) || (iVar4 = FUN_18000f0e4(param_2,iVar3), iVar4 == 0)) {
    lVar12 = (longlong)iVar3;
    if (0 < iVar3) {
      iVar4 = *param_1;
      lVar2 = *(longlong *)(param_1 + 4);
      uVar10 = uVar11;
      uVar14 = uVar11;
      uVar15 = uVar11;
      do {
        iVar7 = iVar4 + -1;
        iVar13 = (int)uVar14;
        iVar17 = iVar13;
        if (iVar7 < iVar13) {
          iVar17 = iVar7;
        }
        iVar7 = iVar13 - iVar17;
        puVar6 = (uint *)(lVar2 + (longlong)iVar7 * 4);
        puVar16 = (uint *)(lVar2 + (longlong)iVar17 * 4);
        uVar5 = iVar4 - iVar7;
        uVar1 = iVar17 + 1U;
        if ((int)uVar5 < (int)(iVar17 + 1U)) {
          uVar1 = uVar5;
        }
        uVar5 = (iVar17 - iVar7) + 1 >> 1;
        if ((int)uVar1 < (int)uVar5) {
          uVar5 = uVar1;
        }
        uVar9 = uVar11;
        if (0 < (int)uVar5) {
          uVar8 = (ulonglong)uVar5;
          do {
            uVar1 = *puVar16;
            uVar5 = *puVar6;
            puVar16 = puVar16 + -1;
            puVar6 = puVar6 + 1;
            uVar9 = uVar9 + (ulonglong)uVar1 * (ulonglong)uVar5;
            uVar8 = uVar8 - 1;
          } while (uVar8 != 0);
        }
        uVar9 = uVar10 + uVar9 * 2;
        if ((uVar14 & 1) == 0) {
          uVar10 = (ulonglong)*(uint *)(lVar2 + ((longlong)iVar13 >> 1) * 4);
          uVar9 = uVar9 + uVar10 * uVar10;
        }
        uVar15 = uVar15 + 1;
        uVar14 = (ulonglong)(iVar13 + 1);
        uVar10 = uVar9 >> 0x1c;
        auStack_84c[uVar15] = (uint)uVar9 & 0xfffffff;
        param_2 = piStack_858;
      } while ((longlong)uVar15 < lVar12);
    }
    iVar4 = *param_2;
    puVar6 = *(uint **)(param_2 + 4);
    *param_2 = *param_1 * 2;
    iVar7 = 0;
    if (0 < lVar12) {
      do {
        lVar2 = uVar11 + 1;
        uVar11 = uVar11 + 1;
        *puVar6 = auStack_84c[lVar2] & 0xfffffff;
        puVar6 = puVar6 + 1;
        iVar7 = iVar3;
      } while ((longlong)uVar11 < lVar12);
    }
    if (iVar7 < iVar4) {
      func_0x000180746610(puVar6,0,(ulonglong)(uint)(iVar4 - iVar7) << 2);
    }
    func_0x00018000db28(param_2);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_878);
  return;
}

