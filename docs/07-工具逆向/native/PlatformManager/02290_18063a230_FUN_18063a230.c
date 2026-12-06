
char * FUN_18063a230(ulonglong param_1,char *param_2)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  uint uVar3;
  uint uVar4;
  uint uVar5;
  uint uVar6;
  int iVar7;
  uint uVar8;
  char *pcVar9;
  char *pcVar10;
  uint uVar11;
  ulonglong uVar12;
  int iVar13;
  uint uVar14;
  uint uVar15;
  
  uVar15 = (uint)param_1;
  if (99999999 < param_1) {
    if (param_1 < 10000000000000000) {
      iVar7 = (int)(param_1 / 100000000);
      uVar15 = uVar15 + iVar7 * -100000000;
      uVar12 = (param_1 / 100000000 & 0xffffffff) / 10000;
      iVar13 = (int)uVar12;
      uVar14 = iVar7 + iVar13 * -10000;
      iVar7 = (int)(uVar12 / 100);
      uVar3 = iVar7 * 2;
      uVar11 = (iVar13 + iVar7 * -100) * 2;
      uVar4 = (uVar14 / 100) * 2;
      uVar14 = (uVar14 % 100) * 2;
      uVar8 = uVar15 / 10000;
      uVar15 = uVar15 % 10000;
      uVar5 = (uVar8 / 100) * 2;
      uVar8 = (uVar8 % 100) * 2;
      uVar6 = (uVar15 / 100) * 2;
      uVar15 = (uVar15 % 100) * 2;
      pcVar9 = param_2;
      if (999999999999999 < param_1) {
        pcVar9 = param_2 + 1;
        *param_2 = (&UNK_1807e38a0)[uVar3];
      }
      pcVar10 = pcVar9;
      if (99999999999999 < param_1) {
        pcVar10 = pcVar9 + 1;
        *pcVar9 = (&UNK_1807e38a0)[uVar3 + 1];
      }
      pcVar9 = pcVar10;
      if (9999999999999 < param_1) {
        pcVar9 = pcVar10 + 1;
        *pcVar10 = (&UNK_1807e38a0)[uVar11];
      }
      pcVar10 = pcVar9;
      if (999999999999 < param_1) {
        pcVar10 = pcVar9 + 1;
        *pcVar9 = (&UNK_1807e38a0)[uVar11 + 1];
      }
      pcVar9 = pcVar10;
      if (99999999999 < param_1) {
        pcVar9 = pcVar10 + 1;
        *pcVar10 = (&UNK_1807e38a0)[uVar4];
      }
      pcVar10 = pcVar9;
      if (9999999999 < param_1) {
        pcVar10 = pcVar9 + 1;
        *pcVar9 = (&UNK_1807e38a0)[uVar4 + 1];
      }
      pcVar9 = pcVar10;
      if (999999999 < param_1) {
        pcVar9 = pcVar10 + 1;
        *pcVar10 = (&UNK_1807e38a0)[uVar14];
      }
      *pcVar9 = (&UNK_1807e38a0)[uVar14 + 1];
      pcVar9[1] = (&UNK_1807e38a0)[uVar5];
      pcVar9[2] = (&UNK_1807e38a0)[uVar5 + 1];
      pcVar9[3] = (&UNK_1807e38a0)[uVar8];
      pcVar9[4] = (&UNK_1807e38a0)[uVar8 + 1];
      pcVar9[5] = (&UNK_1807e38a0)[uVar6];
      pcVar9[6] = (&UNK_1807e38a0)[uVar6 + 1];
      pcVar9[7] = (&UNK_1807e38a0)[uVar15];
      pcVar9[8] = (&UNK_1807e38a0)[uVar15 + 1];
      return pcVar9 + 9;
    }
    auVar1._8_8_ = 0;
    auVar1._0_8_ = param_1;
    auVar2 = auVar1 / ZEXT816(10000000000000000);
    auVar1 = auVar1 % ZEXT816(10000000000000000);
    uVar15 = auVar2._0_4_;
    if (uVar15 < 10) {
      pcVar9 = param_2 + 1;
      *param_2 = auVar2[0] + '0';
    }
    else if (uVar15 < 100) {
      pcVar9 = param_2 + 2;
      *param_2 = (&UNK_1807e38a0)[uVar15 * 2];
      param_2[1] = (&UNK_1807e38a0)[uVar15 * 2 + 1];
    }
    else if (uVar15 < 1000) {
      uVar12 = (auVar2._0_8_ & 0xffffffff) / 100;
      *param_2 = (char)uVar12 + '0';
      uVar15 = (uVar15 + (int)uVar12 * -100) * 2;
      pcVar9 = param_2 + 3;
      param_2[1] = (&UNK_1807e38a0)[uVar15];
      param_2[2] = (&UNK_1807e38a0)[uVar15 + 1];
    }
    else {
      iVar7 = (int)((auVar2._0_8_ & 0xffffffff) / 100);
      uVar11 = iVar7 * 2;
      uVar15 = (uVar15 + iVar7 * -100) * 2;
      pcVar9 = param_2 + 4;
      *param_2 = (&UNK_1807e38a0)[uVar11];
      param_2[1] = (&UNK_1807e38a0)[uVar11 + 1];
      param_2[2] = (&UNK_1807e38a0)[uVar15];
      param_2[3] = (&UNK_1807e38a0)[uVar15 + 1];
    }
    uVar12 = auVar1._0_8_ / 100000000;
    iVar7 = (int)uVar12;
    uVar8 = auVar1._0_4_ + iVar7 * -100000000;
    uVar12 = uVar12 / 10000;
    iVar13 = (int)uVar12;
    uVar11 = iVar7 + iVar13 * -10000;
    iVar7 = (int)(uVar12 / 100);
    uVar3 = iVar7 * 2;
    uVar15 = (iVar13 + iVar7 * -100) * 2;
    uVar4 = (uVar11 / 100) * 2;
    uVar11 = (uVar11 % 100) * 2;
    uVar14 = uVar8 / 10000;
    uVar8 = uVar8 % 10000;
    uVar5 = (uVar14 / 100) * 2;
    uVar14 = (uVar14 % 100) * 2;
    uVar6 = (uVar8 / 100) * 2;
    *pcVar9 = (&UNK_1807e38a0)[uVar3];
    uVar8 = (uVar8 % 100) * 2;
    pcVar9[1] = (&UNK_1807e38a0)[uVar3 + 1];
    pcVar9[2] = (&UNK_1807e38a0)[uVar15];
    pcVar9[3] = (&UNK_1807e38a0)[uVar15 + 1];
    pcVar9[4] = (&UNK_1807e38a0)[uVar4];
    pcVar9[5] = (&UNK_1807e38a0)[uVar4 + 1];
    pcVar9[6] = (&UNK_1807e38a0)[uVar11];
    pcVar9[7] = (&UNK_1807e38a0)[uVar11 + 1];
    pcVar9[8] = (&UNK_1807e38a0)[uVar5];
    pcVar9[9] = (&UNK_1807e38a0)[uVar5 + 1];
    pcVar9[10] = (&UNK_1807e38a0)[uVar14];
    pcVar9[0xb] = (&UNK_1807e38a0)[uVar14 + 1];
    pcVar9[0xc] = (&UNK_1807e38a0)[uVar6];
    pcVar9[0xd] = (&UNK_1807e38a0)[uVar6 + 1];
    pcVar9[0xe] = (&UNK_1807e38a0)[uVar8];
    pcVar9[0xf] = (&UNK_1807e38a0)[uVar8 + 1];
    return pcVar9 + 0x10;
  }
  if (uVar15 < 10000) {
    iVar7 = (int)((param_1 & 0xffffffff) / 100);
    uVar14 = iVar7 * 2;
    uVar11 = (uVar15 + iVar7 * -100) * 2;
    pcVar9 = param_2;
    if (999 < uVar15) {
      pcVar9 = param_2 + 1;
      *param_2 = (&UNK_1807e38a0)[uVar14];
    }
    pcVar10 = pcVar9;
    if (99 < uVar15) {
      pcVar10 = pcVar9 + 1;
      *pcVar9 = (&UNK_1807e38a0)[uVar14 + 1];
    }
    pcVar9 = pcVar10;
    if (9 < uVar15) {
      pcVar9 = pcVar10 + 1;
      *pcVar10 = (&UNK_1807e38a0)[uVar11];
    }
    *pcVar9 = (&UNK_1807e38a0)[uVar11 + 1];
    return pcVar9 + 1;
  }
  uVar12 = (param_1 & 0xffffffff) / 10000;
  iVar13 = (int)uVar12;
  uVar15 = uVar15 + iVar13 * -10000;
  iVar7 = (int)(uVar12 / 100);
  uVar14 = iVar7 * 2;
  uVar11 = (iVar13 + iVar7 * -100) * 2;
  uVar8 = (uVar15 / 100) * 2;
  uVar15 = (uVar15 % 100) * 2;
  pcVar9 = param_2;
  if (9999999 < param_1) {
    pcVar9 = param_2 + 1;
    *param_2 = (&UNK_1807e38a0)[uVar14];
  }
  pcVar10 = pcVar9;
  if (999999 < param_1) {
    pcVar10 = pcVar9 + 1;
    *pcVar9 = (&UNK_1807e38a0)[uVar14 + 1];
  }
  pcVar9 = pcVar10;
  if (99999 < param_1) {
    pcVar9 = pcVar10 + 1;
    *pcVar10 = (&UNK_1807e38a0)[uVar11];
  }
  *pcVar9 = (&UNK_1807e38a0)[uVar11 + 1];
  pcVar9[1] = (&UNK_1807e38a0)[uVar8];
  pcVar9[2] = (&UNK_1807e38a0)[uVar8 + 1];
  pcVar9[3] = (&UNK_1807e38a0)[uVar15];
  pcVar9[4] = (&UNK_1807e38a0)[uVar15 + 1];
  return pcVar9 + 5;
}

