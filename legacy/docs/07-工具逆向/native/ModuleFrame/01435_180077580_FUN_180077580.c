
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180077580(longlong param_1,undefined8 *param_2,longlong param_3)

{
  longlong *plVar1;
  ulonglong *puVar2;
  bool bVar3;
  bool bVar4;
  bool bVar5;
  bool bVar6;
  double dVar7;
  double dVar8;
  char cVar9;
  undefined2 uVar10;
  int iVar11;
  longlong lVar12;
  int iVar13;
  uint uVar14;
  ulonglong uVar15;
  char *pcVar17;
  char *pcVar18;
  int iVar19;
  longlong lVar20;
  bool bVar21;
  double dVar22;
  longlong lVar23;
  ulonglong uVar16;
  
  dVar8 = DAT_18023a758;
  dVar7 = DAT_18023a710;
  pcVar17 = (char *)*param_2;
  lVar23 = param_2[1];
  lVar20 = (longlong)pcVar17 - lVar23;
  dVar22 = 0.0;
  bVar21 = *pcVar17 != '-';
  if (!bVar21) {
    pcVar17 = pcVar17 + 1;
  }
  iVar11 = 0;
  uVar14 = 0;
  uVar16 = 0;
  uVar15 = 0;
  bVar5 = false;
  bVar6 = false;
  iVar13 = 0;
  cVar9 = *pcVar17;
  if (cVar9 != '0') {
    if ((cVar9 < '1') || ('9' < cVar9)) {
      *(undefined4 *)(param_1 + 0x30) = 3;
      *(longlong *)(param_1 + 0x38) = (longlong)pcVar17 - lVar23;
      uVar16 = uVar15;
      pcVar18 = pcVar17;
      if (*(int *)(param_1 + 0x30) != 0) goto LAB_180077b79;
    }
    else {
      pcVar18 = pcVar17 + 1;
      uVar14 = (int)cVar9 - 0x30;
      cVar9 = *pcVar18;
      if (bVar21) {
        while ((uVar16 = uVar15, '/' < cVar9 && (cVar9 < ':'))) {
          if ((0x19999998 < uVar14) && ((uVar14 != 0x19999999 || ('5' < cVar9))))
          goto LAB_1800776bb;
          pcVar18 = pcVar18 + 1;
          uVar14 = (int)cVar9 + (uVar14 * 5 + -0x18) * 2;
          iVar13 = iVar13 + 1;
          cVar9 = *pcVar18;
        }
      }
      else {
        while (('/' < cVar9 && (cVar9 < ':'))) {
          if ((0xccccccb < uVar14) && ((uVar14 != 0xccccccc || ('8' < cVar9)))) goto LAB_1800776bb;
          pcVar18 = pcVar18 + 1;
          uVar14 = (int)cVar9 + (uVar14 * 5 + -0x18) * 2;
          iVar13 = iVar13 + 1;
          cVar9 = *pcVar18;
        }
      }
    }
    goto LAB_1800776e1;
  }
  pcVar18 = pcVar17 + 1;
  bVar3 = false;
  goto LAB_1800777cc;
LAB_1800776bb:
  bVar5 = true;
  bVar6 = true;
  uVar16 = (ulonglong)uVar14;
LAB_1800776e1:
  bVar3 = false;
  if (bVar5) {
    cVar9 = *pcVar18;
    if (bVar21) {
      while (('/' < cVar9 && (cVar9 < ':'))) {
        if ((0x1999999999999998 < uVar16) && ((uVar16 != 0x1999999999999999 || ('5' < cVar9))))
        goto LAB_180077782;
        pcVar18 = pcVar18 + 1;
        uVar16 = (ulonglong)((int)cVar9 - 0x30) + uVar16 * 10;
        iVar13 = iVar13 + 1;
        cVar9 = *pcVar18;
      }
    }
    else {
      while (('/' < cVar9 && (cVar9 < ':'))) {
        if ((0xccccccccccccccb < uVar16) && ((uVar16 != 0xccccccccccccccc || ('8' < cVar9))))
        goto LAB_180077782;
        pcVar18 = pcVar18 + 1;
        uVar16 = (ulonglong)((int)cVar9 - 0x30) + uVar16 * 10;
        iVar13 = iVar13 + 1;
        cVar9 = *pcVar18;
      }
    }
  }
  goto LAB_1800777cc;
LAB_180077782:
  dVar22 = (double)(longlong)uVar16;
  if ((longlong)uVar16 < 0) {
    dVar22 = dVar22 + dVar8;
  }
  bVar3 = true;
  cVar9 = *pcVar18;
  while (('/' < cVar9 && (cVar9 < ':'))) {
    pcVar18 = pcVar18 + 1;
    dVar22 = (double)(cVar9 + -0x30) + dVar22 * dVar7;
    cVar9 = *pcVar18;
  }
LAB_1800777cc:
  iVar19 = iVar11;
  if (*pcVar18 == '.') {
    pcVar17 = pcVar18 + 1;
    if ((*pcVar17 < '0') || ('9' < *pcVar17)) {
      *(undefined4 *)(param_1 + 0x30) = 0xe;
      *(longlong *)(param_1 + 0x38) = (longlong)pcVar17 - lVar23;
      if (*(int *)(param_1 + 0x30) != 0) goto LAB_180077b79;
    }
    if (!bVar3) {
      if (!bVar5) {
        uVar16 = (ulonglong)uVar14;
      }
      cVar9 = *pcVar17;
      while ((('/' < cVar9 && (cVar9 < ':')) && (uVar16 < 0x20000000000000))) {
        pcVar17 = pcVar17 + 1;
        uVar16 = (ulonglong)((int)cVar9 - 0x30) + uVar16 * 10;
        iVar19 = iVar19 + -1;
        if (uVar16 != 0) {
          iVar13 = iVar13 + 1;
        }
        cVar9 = *pcVar17;
      }
      dVar22 = (double)(longlong)uVar16;
      if ((longlong)uVar16 < 0) {
        dVar22 = dVar22 + dVar8;
      }
      bVar3 = true;
    }
    cVar9 = *pcVar17;
    pcVar18 = pcVar17;
    while (('/' < cVar9 && (cVar9 < ':'))) {
      pcVar18 = pcVar18 + 1;
      if (iVar13 < 0x11) {
        dVar22 = (double)(cVar9 + -0x30) + dVar22 * dVar7;
        iVar19 = iVar19 + -1;
        if (0.0 < dVar22) {
          iVar13 = iVar13 + 1;
        }
      }
      cVar9 = *pcVar18;
    }
  }
  if ((*pcVar18 == 'e') || (pcVar17 = pcVar18, *pcVar18 == 'E')) {
    pcVar17 = pcVar18 + 1;
    if (!bVar3) {
      uVar15 = uVar16;
      if (!bVar5) {
        uVar15 = (ulonglong)uVar14;
      }
      dVar22 = (double)(longlong)uVar15;
      if ((longlong)uVar15 < 0) {
        dVar22 = dVar22 + dVar8;
      }
      bVar3 = true;
    }
    bVar4 = false;
    if (*pcVar17 == '+') {
LAB_1800778fb:
      pcVar17 = pcVar18 + 2;
    }
    else if (*pcVar17 == '-') {
      bVar4 = true;
      goto LAB_1800778fb;
    }
    cVar9 = *pcVar17;
    bVar5 = bVar6;
    if ((cVar9 < '0') || ('9' < cVar9)) {
      *(undefined4 *)(param_1 + 0x30) = 0xf;
      *(longlong *)(param_1 + 0x38) = (longlong)pcVar17 - lVar23;
      iVar11 = 0;
      if (*(int *)(param_1 + 0x30) != 0) goto LAB_180077b79;
    }
    else {
      pcVar17 = pcVar17 + 1;
      iVar11 = cVar9 + -0x30;
      if (!bVar4) {
        iVar13 = 0x134 - iVar19;
        cVar9 = *pcVar17;
        while (('/' < cVar9 && (cVar9 < ':'))) {
          pcVar17 = pcVar17 + 1;
          iVar11 = (int)cVar9 + (iVar11 * 5 + -0x18) * 2;
          if (iVar13 < iVar11) {
            *(undefined4 *)(param_1 + 0x30) = 0xd;
            *(longlong *)(param_1 + 0x38) = lVar20;
            if (*(int *)(param_1 + 0x30) != 0) goto LAB_180077b79;
          }
          cVar9 = *pcVar17;
        }
        goto LAB_180077a05;
      }
      iVar13 = (iVar19 + 0x7ffffff7) / 10;
      cVar9 = *pcVar17;
      while (('/' < cVar9 && (cVar9 < ':'))) {
        pcVar17 = pcVar17 + 1;
        iVar11 = (int)cVar9 + (iVar11 * 5 + -0x18) * 2;
        if (iVar13 < iVar11) {
          cVar9 = *pcVar17;
          while (('/' < cVar9 && (cVar9 < ':'))) {
            pcVar17 = pcVar17 + 1;
            cVar9 = *pcVar17;
          }
        }
        cVar9 = *pcVar17;
      }
    }
    if (bVar4) {
      iVar11 = -iVar11;
    }
  }
LAB_180077a05:
  if (bVar3) {
    iVar11 = iVar11 + iVar19;
    if (iVar11 < -0x134) {
      dVar22 = dVar22 / _DAT_18023a768;
      iVar11 = iVar11 + 0x134;
      if (-0x135 < iVar11) {
        lVar12 = (longlong)iVar11;
        if (iVar11 < 0) goto LAB_180077a61;
        dVar22 = dVar22 * *(double *)(&DAT_18021e050 + lVar12 * 8);
        goto LAB_180077a6c;
      }
    }
    else {
      lVar12 = (longlong)iVar11;
      if (iVar11 < 0) {
LAB_180077a61:
        dVar22 = dVar22 / *(double *)(&DAT_18021e050 + lVar12 * -8);
      }
      else {
        dVar22 = *(double *)(&DAT_18021e050 + lVar12 * 8) * dVar22;
      }
LAB_180077a6c:
      if (_DAT_18023a770 < dVar22) {
        *(undefined4 *)(param_1 + 0x30) = 0xd;
        *(longlong *)(param_1 + 0x38) = lVar20;
        if (*(int *)(param_1 + 0x30) != 0) goto LAB_180077b79;
      }
    }
    cVar9 = FUN_180077e20(param_3);
  }
  else {
    if (!bVar5) {
      lVar20 = *(longlong *)(param_3 + 0x40) - *(longlong *)(param_3 + 0x38);
      if (bVar21) {
        if (lVar20 < 0x10) {
          FUN_180078920(param_3 + 0x20,iVar13,dVar7,dVar8,0xfffffffffffffffe,pcVar17,lVar23,param_2)
          ;
        }
        puVar2 = *(ulonglong **)(param_3 + 0x38);
        *(ulonglong **)(param_3 + 0x38) = puVar2 + 2;
        if (puVar2 != (ulonglong *)0x0) {
          puVar2[1] = 0;
          *puVar2 = (ulonglong)uVar14;
          *(ushort *)((longlong)puVar2 + 0xe) = ~(ushort)(uVar14 >> 0x1a) & 0x20 | 0x1d6;
        }
      }
      else {
        if (lVar20 < 0x10) {
          FUN_180078920(param_3 + 0x20,iVar13,dVar7,dVar8,0xfffffffffffffffe,pcVar17,lVar23,param_2)
          ;
        }
        plVar1 = *(longlong **)(param_3 + 0x38);
        *(longlong **)(param_3 + 0x38) = plVar1 + 2;
        if (plVar1 != (longlong *)0x0) {
          plVar1[1] = 0;
          *plVar1 = (longlong)(int)(~uVar14 + 1);
          uVar10 = 0xb6;
          if (-1 < (int)(~uVar14 + 1)) {
            uVar10 = 0x1f6;
          }
          *(undefined2 *)((longlong)plVar1 + 0xe) = uVar10;
        }
      }
      goto LAB_180077b79;
    }
    if (bVar21) {
      cVar9 = FUN_180077d80(param_3,uVar16);
    }
    else {
      cVar9 = FUN_180077cd0(param_3,~uVar16 + 1);
    }
  }
  if (cVar9 == '\0') {
    *(undefined4 *)(param_1 + 0x30) = 0x10;
    *(longlong *)(param_1 + 0x38) = lVar20;
  }
LAB_180077b79:
  *param_2 = pcVar17;
  param_2[1] = lVar23;
  return;
}

