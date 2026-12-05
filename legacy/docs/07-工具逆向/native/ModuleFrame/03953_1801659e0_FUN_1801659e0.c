
uint FUN_1801659e0(uint param_1,byte *param_2,uint param_3)

{
  byte bVar1;
  undefined1 auVar2 [16];
  uint uVar3;
  int iVar4;
  int iVar5;
  int iVar6;
  int iVar7;
  int iVar8;
  int iVar9;
  int iVar10;
  int iVar11;
  int iVar12;
  int iVar13;
  int iVar14;
  int iVar15;
  int iVar16;
  int iVar17;
  int iVar18;
  int iVar19;
  longlong lVar20;
  ulonglong uVar21;
  byte *pbVar22;
  ulonglong uVar23;
  
  uVar21 = CONCAT44(0,param_3);
  uVar3 = param_1 & 0xffff;
  param_1 = param_1 >> 0x10;
  if (uVar21 == 1) {
    uVar3 = uVar3 + *param_2;
    if (0xfff0 < uVar3) {
      uVar3 = uVar3 - 0xfff1;
    }
    param_1 = param_1 + uVar3;
    if (0xfff0 < param_1) {
      return (param_1 - 0xfff1) * 0x10000 | uVar3;
    }
  }
  else {
    if (param_2 == (byte *)0x0) {
      return 1;
    }
    if (uVar21 < 0x10) {
      for (; uVar21 != 0; uVar21 = uVar21 - 1) {
        bVar1 = *param_2;
        param_2 = param_2 + 1;
        uVar3 = uVar3 + bVar1;
        param_1 = param_1 + uVar3;
      }
      if (0xfff0 < uVar3) {
        uVar3 = uVar3 - 0xfff1;
      }
      return ((param_1 / 0xfff1) * 0xf + param_1) * 0x10000 | uVar3;
    }
    if (0x15af < uVar21) {
      auVar2._8_8_ = 0;
      auVar2._0_8_ = uVar21;
      lVar20 = SUB168(ZEXT816(0x79baa6bb6398b6f7) * auVar2,8);
      uVar23 = (uVar21 - lVar20 >> 1) + lVar20 >> 0xc;
      uVar21 = uVar21 + uVar23 * -0x15b0;
      do {
        iVar19 = 0x15b;
        pbVar22 = param_2;
        do {
          param_2 = pbVar22 + 0x10;
          iVar4 = uVar3 + *pbVar22;
          iVar5 = iVar4 + (uint)pbVar22[1];
          iVar6 = iVar5 + (uint)pbVar22[2];
          iVar7 = iVar6 + (uint)pbVar22[3];
          iVar8 = iVar7 + (uint)pbVar22[4];
          iVar9 = iVar8 + (uint)pbVar22[5];
          iVar10 = iVar9 + (uint)pbVar22[6];
          iVar11 = iVar10 + (uint)pbVar22[7];
          iVar12 = iVar11 + (uint)pbVar22[8];
          iVar13 = iVar12 + (uint)pbVar22[9];
          iVar14 = iVar13 + (uint)pbVar22[10];
          iVar15 = iVar14 + (uint)pbVar22[0xb];
          iVar16 = iVar15 + (uint)pbVar22[0xc];
          iVar17 = iVar16 + (uint)pbVar22[0xd];
          iVar18 = iVar17 + (uint)pbVar22[0xe];
          uVar3 = iVar18 + (uint)pbVar22[0xf];
          param_1 = param_1 + iVar4 + iVar5 + iVar6 + iVar7 + iVar8 + iVar9 + iVar10 + iVar11 +
                    iVar12 + iVar13 + iVar14 + iVar15 + iVar16 + iVar17 + iVar18 + uVar3;
          iVar19 = iVar19 + -1;
          pbVar22 = param_2;
        } while (iVar19 != 0);
        uVar3 = uVar3 % 0xfff1;
        param_1 = param_1 % 0xfff1;
        uVar23 = uVar23 - 1;
      } while (uVar23 != 0);
    }
    if (uVar21 != 0) {
      if (0xf < uVar21) {
        uVar23 = uVar21 >> 4;
        uVar21 = uVar21 + uVar23 * -0x10;
        pbVar22 = param_2;
        do {
          param_2 = pbVar22 + 0x10;
          iVar19 = uVar3 + *pbVar22;
          iVar4 = iVar19 + (uint)pbVar22[1];
          iVar5 = iVar4 + (uint)pbVar22[2];
          iVar6 = iVar5 + (uint)pbVar22[3];
          iVar7 = iVar6 + (uint)pbVar22[4];
          iVar8 = iVar7 + (uint)pbVar22[5];
          iVar9 = iVar8 + (uint)pbVar22[6];
          iVar10 = iVar9 + (uint)pbVar22[7];
          iVar11 = iVar10 + (uint)pbVar22[8];
          iVar12 = iVar11 + (uint)pbVar22[9];
          iVar13 = iVar12 + (uint)pbVar22[10];
          iVar14 = iVar13 + (uint)pbVar22[0xb];
          iVar15 = iVar14 + (uint)pbVar22[0xc];
          iVar16 = iVar15 + (uint)pbVar22[0xd];
          iVar17 = iVar16 + (uint)pbVar22[0xe];
          uVar3 = iVar17 + (uint)pbVar22[0xf];
          param_1 = param_1 + iVar19 + iVar4 + iVar5 + iVar6 + iVar7 + iVar8 + iVar9 + iVar10 +
                    iVar11 + iVar12 + iVar13 + iVar14 + iVar15 + iVar16 + iVar17 + uVar3;
          uVar23 = uVar23 - 1;
          pbVar22 = param_2;
        } while (uVar23 != 0);
      }
      for (; uVar21 != 0; uVar21 = uVar21 - 1) {
        bVar1 = *param_2;
        param_2 = param_2 + 1;
        uVar3 = uVar3 + bVar1;
        param_1 = param_1 + uVar3;
      }
      uVar3 = uVar3 % 0xfff1;
      param_1 = param_1 % 0xfff1;
    }
  }
  return param_1 << 0x10 | uVar3;
}

