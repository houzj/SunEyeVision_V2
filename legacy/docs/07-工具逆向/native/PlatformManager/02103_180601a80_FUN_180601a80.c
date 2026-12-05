
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180601a80(longlong param_1,undefined8 *param_2,undefined8 param_3)

{
  bool bVar1;
  bool bVar2;
  bool bVar3;
  double dVar4;
  double dVar5;
  bool bVar6;
  char cVar7;
  int iVar8;
  longlong lVar9;
  int iVar10;
  int iVar11;
  ulonglong uVar12;
  char *pcVar14;
  char *pcVar15;
  uint uVar16;
  longlong lVar17;
  bool bVar18;
  double dVar19;
  longlong lVar20;
  ulonglong uVar13;
  
  dVar5 = _UNK_1807ee858;
  dVar4 = _UNK_1807ee840;
  pcVar14 = (char *)*param_2;
  lVar20 = param_2[1];
  lVar17 = (longlong)pcVar14 - lVar20;
  dVar19 = 0.0;
  bVar18 = *pcVar14 != '-';
  if (!bVar18) {
    pcVar14 = pcVar14 + 1;
  }
  iVar8 = 0;
  uVar16 = 0;
  uVar13 = 0;
  uVar12 = 0;
  bVar1 = false;
  iVar10 = 0;
  cVar7 = *pcVar14;
  if (cVar7 != '0') {
    if ((cVar7 < '1') || ('9' < cVar7)) {
      *(undefined4 *)(param_1 + 0x30) = 3;
      *(longlong *)(param_1 + 0x38) = (longlong)pcVar14 - lVar20;
      uVar13 = uVar12;
      pcVar15 = pcVar14;
      if (*(int *)(param_1 + 0x30) != 0) goto code_r0x000180602006;
    }
    else {
      pcVar15 = pcVar14 + 1;
      uVar16 = (int)cVar7 - 0x30;
      cVar7 = *pcVar15;
      if (bVar18) {
        while ((uVar13 = uVar12, '/' < cVar7 && (cVar7 < ':'))) {
          if ((0x19999998 < uVar16) && ((uVar16 != 0x19999999 || ('5' < cVar7))))
          goto code_r0x000180601bc6;
          pcVar15 = pcVar15 + 1;
          uVar16 = (int)cVar7 + (uVar16 * 5 + -0x18) * 2;
          iVar10 = iVar10 + 1;
          cVar7 = *pcVar15;
        }
      }
      else {
        while (('/' < cVar7 && (cVar7 < ':'))) {
          if ((0xccccccb < uVar16) && ((uVar16 != 0xccccccc || ('8' < cVar7))))
          goto code_r0x000180601bc6;
          pcVar15 = pcVar15 + 1;
          uVar16 = (int)cVar7 + (uVar16 * 5 + -0x18) * 2;
          iVar10 = iVar10 + 1;
          cVar7 = *pcVar15;
        }
      }
    }
    goto code_r0x000180601be8;
  }
  pcVar15 = pcVar14 + 1;
  bVar2 = false;
  goto code_r0x000180601cdc;
code_r0x000180601bc6:
  bVar1 = true;
  uVar13 = (ulonglong)uVar16;
code_r0x000180601be8:
  bVar2 = false;
  if (bVar1) {
    cVar7 = *pcVar15;
    if (bVar18) {
      while (('/' < cVar7 && (cVar7 < ':'))) {
        if ((0x1999999999999998 < uVar13) && ((uVar13 != 0x1999999999999999 || ('5' < cVar7))))
        goto code_r0x000180601c90;
        pcVar15 = pcVar15 + 1;
        uVar13 = (ulonglong)((int)cVar7 - 0x30) + uVar13 * 10;
        iVar10 = iVar10 + 1;
        cVar7 = *pcVar15;
      }
    }
    else {
      while (('/' < cVar7 && (cVar7 < ':'))) {
        if ((0xccccccccccccccb < uVar13) && ((uVar13 != 0xccccccccccccccc || ('8' < cVar7))))
        goto code_r0x000180601c90;
        pcVar15 = pcVar15 + 1;
        uVar13 = (ulonglong)((int)cVar7 - 0x30) + uVar13 * 10;
        iVar10 = iVar10 + 1;
        cVar7 = *pcVar15;
      }
    }
  }
  goto code_r0x000180601cdc;
code_r0x000180601c90:
  dVar19 = (double)(longlong)uVar13;
  if ((longlong)uVar13 < 0) {
    dVar19 = dVar19 + dVar5;
  }
  bVar2 = true;
  cVar7 = *pcVar15;
  while (('/' < cVar7 && (cVar7 < ':'))) {
    pcVar15 = pcVar15 + 1;
    dVar19 = (double)(cVar7 + -0x30) + dVar19 * dVar4;
    cVar7 = *pcVar15;
  }
code_r0x000180601cdc:
  iVar11 = iVar8;
  if (*pcVar15 == '.') {
    pcVar14 = pcVar15 + 1;
    if ((*pcVar14 < '0') || ('9' < *pcVar14)) {
      *(undefined4 *)(param_1 + 0x30) = 0xe;
      *(longlong *)(param_1 + 0x38) = (longlong)pcVar14 - lVar20;
      if (*(int *)(param_1 + 0x30) != 0) goto code_r0x000180602006;
    }
    if (!bVar2) {
      if (!bVar1) {
        uVar13 = (ulonglong)uVar16;
      }
      cVar7 = *pcVar14;
      while ((('/' < cVar7 && (cVar7 < ':')) && (uVar13 < 0x20000000000000))) {
        pcVar14 = pcVar14 + 1;
        uVar13 = (ulonglong)((int)cVar7 - 0x30) + uVar13 * 10;
        iVar11 = iVar11 + -1;
        if (uVar13 != 0) {
          iVar10 = iVar10 + 1;
        }
        cVar7 = *pcVar14;
      }
      dVar19 = (double)(longlong)uVar13;
      if ((longlong)uVar13 < 0) {
        dVar19 = dVar19 + dVar5;
      }
      bVar2 = true;
    }
    cVar7 = *pcVar14;
    pcVar15 = pcVar14;
    while (('/' < cVar7 && (cVar7 < ':'))) {
      pcVar15 = pcVar15 + 1;
      if (iVar10 < 0x11) {
        dVar19 = (double)(cVar7 + -0x30) + dVar19 * dVar4;
        iVar11 = iVar11 + -1;
        if (0.0 < dVar19) {
          iVar10 = iVar10 + 1;
        }
      }
      cVar7 = *pcVar15;
    }
  }
  if ((*pcVar15 == 'e') || (pcVar14 = pcVar15, *pcVar15 == 'E')) {
    pcVar14 = pcVar15 + 1;
    if (!bVar2) {
      uVar12 = uVar13;
      if (!bVar1) {
        uVar12 = (ulonglong)uVar16;
      }
      dVar19 = (double)(longlong)uVar12;
      if ((longlong)uVar12 < 0) {
        dVar19 = dVar19 + dVar5;
      }
      bVar2 = true;
    }
    bVar3 = false;
    bVar6 = false;
    if (*pcVar14 == '+') {
code_r0x000180601e09:
      bVar3 = bVar6;
      pcVar14 = pcVar15 + 2;
    }
    else if (*pcVar14 == '-') {
      bVar6 = true;
      goto code_r0x000180601e09;
    }
    cVar7 = *pcVar14;
    if ((cVar7 < '0') || ('9' < cVar7)) {
      *(undefined4 *)(param_1 + 0x30) = 0xf;
      *(longlong *)(param_1 + 0x38) = (longlong)pcVar14 - lVar20;
      iVar8 = 0;
      if (*(int *)(param_1 + 0x30) != 0) goto code_r0x000180602006;
    }
    else {
      pcVar14 = pcVar14 + 1;
      iVar8 = cVar7 + -0x30;
      if (!bVar3) {
        cVar7 = *pcVar14;
        while (('/' < cVar7 && (cVar7 < ':'))) {
          pcVar14 = pcVar14 + 1;
          iVar8 = (int)cVar7 + (iVar8 * 5 + -0x18) * 2;
          if (0x134 - iVar11 < iVar8) {
            *(undefined4 *)(param_1 + 0x30) = 0xd;
            *(longlong *)(param_1 + 0x38) = lVar17;
            if (*(int *)(param_1 + 0x30) != 0) goto code_r0x000180602006;
          }
          cVar7 = *pcVar14;
        }
        goto code_r0x000180601f17;
      }
      cVar7 = *pcVar14;
      while (('/' < cVar7 && (cVar7 < ':'))) {
        pcVar14 = pcVar14 + 1;
        iVar8 = (int)cVar7 + (iVar8 * 5 + -0x18) * 2;
        if ((iVar11 + 0x7ffffff7) / 10 < iVar8) {
          cVar7 = *pcVar14;
          while (('/' < cVar7 && (cVar7 < ':'))) {
            pcVar14 = pcVar14 + 1;
            cVar7 = *pcVar14;
          }
        }
        cVar7 = *pcVar14;
      }
    }
    if (bVar3) {
      iVar8 = -iVar8;
    }
  }
code_r0x000180601f17:
  if (bVar2) {
    iVar8 = iVar8 + iVar11;
    if (iVar8 < -0x134) {
      dVar19 = dVar19 / _UNK_1807ee860;
      iVar8 = iVar8 + 0x134;
      if (-0x135 < iVar8) {
        lVar9 = (longlong)iVar8;
        if (iVar8 < 0) goto code_r0x000180601f72;
        dVar19 = dVar19 * *(double *)(&UNK_1807d48b0 + lVar9 * 8);
        goto code_r0x000180601f7d;
      }
    }
    else {
      lVar9 = (longlong)iVar8;
      if (iVar8 < 0) {
code_r0x000180601f72:
        dVar19 = dVar19 / *(double *)(&UNK_1807d48b0 + lVar9 * -8);
      }
      else {
        dVar19 = *(double *)(&UNK_1807d48b0 + lVar9 * 8) * dVar19;
      }
code_r0x000180601f7d:
      if (_UNK_1807ee868 < dVar19) {
        *(undefined4 *)(param_1 + 0x30) = 0xd;
        *(longlong *)(param_1 + 0x38) = lVar17;
        if (*(int *)(param_1 + 0x30) != 0) goto code_r0x000180602006;
      }
    }
    cVar7 = FUN_1805fd950(param_3);
  }
  else if (bVar1) {
    if (bVar18) {
      cVar7 = FUN_1805fd8b0(param_3,uVar13);
    }
    else {
      cVar7 = FUN_1805fd800(param_3,~uVar13 + 1);
    }
  }
  else if (bVar18) {
    cVar7 = FUN_1805fd790(param_3,uVar16,dVar4,dVar5,0xfffffffffffffffe,pcVar14,lVar20,param_2);
  }
  else {
    cVar7 = FUN_1805fd720(param_3,~uVar16 + 1);
  }
  if (cVar7 == '\0') {
    *(undefined4 *)(param_1 + 0x30) = 0x10;
    *(longlong *)(param_1 + 0x38) = lVar17;
  }
code_r0x000180602006:
  *param_2 = pcVar14;
  param_2[1] = lVar20;
  return;
}

