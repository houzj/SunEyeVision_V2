
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805fcef0(longlong param_1,undefined8 *param_2,undefined8 param_3)

{
  longlong *plVar1;
  char *pcVar2;
  undefined8 *puVar3;
  longlong lVar4;
  bool bVar5;
  bool bVar6;
  bool bVar7;
  bool bVar8;
  double dVar9;
  double dVar10;
  char cVar11;
  ulonglong uVar12;
  int iVar13;
  uint uVar14;
  int iVar15;
  ulonglong uVar16;
  int iVar17;
  longlong lVar18;
  double dVar19;
  
  plVar1 = (longlong *)*param_2;
  pcVar2 = (char *)*plVar1;
  dVar19 = 0.0;
  lVar18 = *plVar1 - plVar1[1];
  if ((pcVar2 == (char *)plVar1[2]) || (*pcVar2 != '-')) {
    bVar7 = false;
  }
  else {
    if (pcVar2 != (char *)plVar1[2]) {
      *plVar1 = (longlong)(pcVar2 + 1);
    }
    bVar7 = true;
  }
  dVar10 = _UNK_1807ee858;
  dVar9 = _UNK_1807ee840;
  puVar3 = (undefined8 *)*param_2;
  iVar13 = 0;
  bVar5 = false;
  bVar6 = false;
  pcVar2 = (char *)*puVar3;
  uVar14 = 0;
  uVar12 = 0;
  uVar16 = 0;
  iVar15 = 0;
  if (pcVar2 == (char *)puVar3[2]) {
code_r0x0001805fd190:
    lVar4 = puVar3[1];
    *(undefined4 *)(param_1 + 0x30) = 3;
    *(longlong *)(param_1 + 0x38) = (longlong)pcVar2 - lVar4;
    if (*(int *)(param_1 + 0x30) != 0) {
      return;
    }
    goto code_r0x0001805fd1aa;
  }
  if (*pcVar2 == '0') {
    if (pcVar2 != (char *)puVar3[2]) {
      *puVar3 = pcVar2 + 1;
    }
  }
  else {
    if ((pcVar2 == (char *)puVar3[2]) || (*pcVar2 < '1')) goto code_r0x0001805fd190;
    if (pcVar2 == (char *)puVar3[2]) {
code_r0x0001805fd07a:
      cVar11 = '\0';
    }
    else {
      if ('9' < *pcVar2) goto code_r0x0001805fd190;
      if (pcVar2 == (char *)puVar3[2]) goto code_r0x0001805fd07a;
      cVar11 = *pcVar2;
      *puVar3 = pcVar2 + 1;
    }
    uVar14 = (int)cVar11 - 0x30;
    if (bVar7) {
      while( true ) {
        puVar3 = (undefined8 *)*param_2;
        pcVar2 = (char *)*puVar3;
        if (pcVar2 == (char *)puVar3[2]) break;
        uVar16 = uVar12;
        if ((*pcVar2 < '0') || ((pcVar2 != (char *)puVar3[2] && ('9' < *pcVar2))))
        goto code_r0x0001805fd1aa;
        if (uVar14 < 0xccccccc) {
code_r0x0001805fd0e5:
          if (pcVar2 == (char *)puVar3[2]) goto code_r0x0001805fd0eb;
          cVar11 = *pcVar2;
          *puVar3 = pcVar2 + 1;
          uVar14 = (int)cVar11 + (uVar14 * 5 + -0x18) * 2;
          iVar15 = iVar15 + 1;
        }
        else {
          if (uVar14 != 0xccccccc) goto code_r0x0001805fd188;
          if (pcVar2 != (char *)puVar3[2]) {
            if (*pcVar2 < '9') goto code_r0x0001805fd0e5;
            goto code_r0x0001805fd188;
          }
code_r0x0001805fd0eb:
          iVar15 = iVar15 + 1;
          uVar14 = (uVar14 * 5 + -0x18) * 2;
        }
      }
    }
    else {
      while( true ) {
        puVar3 = (undefined8 *)*param_2;
        pcVar2 = (char *)*puVar3;
        if (pcVar2 == (char *)puVar3[2]) break;
        if ((*pcVar2 < '0') || ((pcVar2 != (char *)puVar3[2] && ('9' < *pcVar2))))
        goto code_r0x0001805fd1aa;
        if (uVar14 < 0x19999999) {
code_r0x0001805fd155:
          if (pcVar2 == (char *)puVar3[2]) goto code_r0x0001805fd15b;
          cVar11 = *pcVar2;
          *puVar3 = pcVar2 + 1;
          uVar14 = (int)cVar11 + (uVar14 * 5 + -0x18) * 2;
          iVar15 = iVar15 + 1;
        }
        else {
          if (uVar14 != 0x19999999) goto code_r0x0001805fd188;
          if (pcVar2 != (char *)puVar3[2]) {
            if (*pcVar2 < '6') goto code_r0x0001805fd155;
            goto code_r0x0001805fd188;
          }
code_r0x0001805fd15b:
          iVar15 = iVar15 + 1;
          uVar14 = (uVar14 * 5 + -0x18) * 2;
        }
      }
    }
  }
  bVar5 = false;
  uVar16 = uVar12;
code_r0x0001805fcf8e:
  puVar3 = (undefined8 *)*param_2;
  pcVar2 = (char *)*puVar3;
  iVar17 = iVar13;
  if ((pcVar2 != (char *)puVar3[2]) && (iVar17 = 0, *pcVar2 == '.')) {
    if (pcVar2 != (char *)puVar3[2]) {
      *puVar3 = pcVar2 + 1;
    }
    puVar3 = (undefined8 *)*param_2;
    pcVar2 = (char *)*puVar3;
    if (((pcVar2 == (char *)puVar3[2]) || (*pcVar2 < '0')) ||
       ((pcVar2 != (char *)puVar3[2] && ('9' < *pcVar2)))) {
      lVar4 = puVar3[1];
      *(undefined4 *)(param_1 + 0x30) = 0xe;
      *(longlong *)(param_1 + 0x38) = (longlong)pcVar2 - lVar4;
      if (*(int *)(param_1 + 0x30) != 0) {
        return;
      }
    }
    iVar17 = iVar13;
    if (!bVar5) {
      if (!bVar6) {
        uVar16 = (ulonglong)uVar14;
      }
      while( true ) {
        puVar3 = (undefined8 *)*param_2;
        pcVar2 = (char *)*puVar3;
        if (((pcVar2 == (char *)puVar3[2]) || (*pcVar2 < '0')) ||
           (((pcVar2 != (char *)puVar3[2] && ('9' < *pcVar2)) || (0x1fffffffffffff < uVar16))))
        break;
        if (pcVar2 == (char *)puVar3[2]) {
          cVar11 = '\0';
        }
        else {
          cVar11 = *pcVar2;
          *puVar3 = pcVar2 + 1;
        }
        iVar17 = iVar17 + -1;
        uVar16 = (ulonglong)((int)cVar11 - 0x30) + uVar16 * 10;
        if (uVar16 != 0) {
          iVar15 = iVar15 + 1;
        }
      }
      dVar19 = (double)(longlong)uVar16;
      if ((longlong)uVar16 < 0) {
        dVar19 = dVar19 + dVar10;
      }
      bVar5 = true;
    }
    while( true ) {
      puVar3 = (undefined8 *)*param_2;
      pcVar2 = (char *)*puVar3;
      if (((pcVar2 == (char *)puVar3[2]) || (*pcVar2 < '0')) ||
         ((pcVar2 != (char *)puVar3[2] && ('9' < *pcVar2)))) break;
      if (iVar15 < 0x11) {
        if (pcVar2 == (char *)puVar3[2]) {
          cVar11 = '\0';
        }
        else {
          cVar11 = *pcVar2;
          *puVar3 = pcVar2 + 1;
        }
        iVar17 = iVar17 + -1;
        dVar19 = (double)(cVar11 + -0x30) + dVar19 * dVar9;
        if (0.0 < dVar19) {
          iVar15 = iVar15 + 1;
        }
      }
      else if (pcVar2 != (char *)puVar3[2]) {
        *puVar3 = pcVar2 + 1;
      }
    }
  }
  puVar3 = (undefined8 *)*param_2;
  pcVar2 = (char *)*puVar3;
  iVar15 = iVar13;
  if ((pcVar2 != (char *)puVar3[2]) &&
     ((*pcVar2 == 'e' || ((iVar15 = 0, pcVar2 != (char *)puVar3[2] && (*pcVar2 == 'E')))))) {
    if (pcVar2 != (char *)puVar3[2]) {
      *puVar3 = pcVar2 + 1;
    }
    if (!bVar5) {
      uVar12 = uVar16;
      if (!bVar6) {
        uVar12 = (ulonglong)uVar14;
      }
      dVar19 = (double)(longlong)uVar12;
      if ((longlong)uVar12 < 0) {
        dVar19 = dVar19 + dVar10;
      }
      bVar5 = true;
    }
    puVar3 = (undefined8 *)*param_2;
    bVar8 = false;
    pcVar2 = (char *)*puVar3;
    if (pcVar2 != (char *)puVar3[2]) {
      if (*pcVar2 == '+') {
        if (pcVar2 != (char *)puVar3[2]) {
          *puVar3 = pcVar2 + 1;
        }
      }
      else if ((pcVar2 != (char *)puVar3[2]) && (*pcVar2 == '-')) {
        if (pcVar2 != (char *)puVar3[2]) {
          *puVar3 = pcVar2 + 1;
        }
        bVar8 = true;
      }
    }
    puVar3 = (undefined8 *)*param_2;
    pcVar2 = (char *)*puVar3;
    if ((pcVar2 != (char *)puVar3[2]) && ('/' < *pcVar2)) {
      if (pcVar2 != (char *)puVar3[2]) {
        if ('9' < *pcVar2) goto code_r0x0001805fd5bc;
        if (pcVar2 != (char *)puVar3[2]) {
          cVar11 = *pcVar2;
          *puVar3 = pcVar2 + 1;
          goto code_r0x0001805fd4a8;
        }
      }
      cVar11 = '\0';
code_r0x0001805fd4a8:
      iVar15 = cVar11 + -0x30;
      if (bVar8) {
code_r0x0001805fd4e0:
        do {
          puVar3 = (undefined8 *)*param_2;
          pcVar2 = (char *)*puVar3;
          if ((pcVar2 == (char *)puVar3[2]) || (*pcVar2 < '0')) goto code_r0x0001805fd5d6;
          if (pcVar2 == (char *)puVar3[2]) {
code_r0x0001805fd50e:
            cVar11 = '\0';
          }
          else {
            if ('9' < *pcVar2) goto code_r0x0001805fd5d6;
            if (pcVar2 == (char *)puVar3[2]) goto code_r0x0001805fd50e;
            cVar11 = *pcVar2;
            *puVar3 = pcVar2 + 1;
          }
          iVar15 = (int)cVar11 + (iVar15 * 5 + -0x18) * 2;
          if ((iVar17 + 0x7ffffff7) / 10 < iVar15) {
            while( true ) {
              do {
                puVar3 = (undefined8 *)*param_2;
                pcVar2 = (char *)*puVar3;
                if ((pcVar2 == (char *)puVar3[2]) || (*pcVar2 < '0')) goto code_r0x0001805fd4e0;
              } while (pcVar2 == (char *)puVar3[2]);
              if ('9' < *pcVar2) break;
              if (pcVar2 != (char *)puVar3[2]) {
                *puVar3 = pcVar2 + 1;
              }
            }
          }
        } while( true );
      }
      do {
        puVar3 = (undefined8 *)*param_2;
        pcVar2 = (char *)*puVar3;
        if ((pcVar2 == (char *)puVar3[2]) || (*pcVar2 < '0')) goto code_r0x0001805fd5dd;
        if (pcVar2 == (char *)puVar3[2]) {
code_r0x0001805fd585:
          cVar11 = '\0';
        }
        else {
          if ('9' < *pcVar2) goto code_r0x0001805fd5dd;
          if (pcVar2 == (char *)puVar3[2]) goto code_r0x0001805fd585;
          cVar11 = *pcVar2;
          *puVar3 = pcVar2 + 1;
        }
        iVar15 = (int)cVar11 + (iVar15 * 5 + -0x18) * 2;
        if (0x134 - iVar17 < iVar15) {
          *(undefined4 *)(param_1 + 0x30) = 0xd;
          *(longlong *)(param_1 + 0x38) = lVar18;
          if (*(int *)(param_1 + 0x30) != 0) {
            return;
          }
        }
      } while( true );
    }
code_r0x0001805fd5bc:
    lVar4 = puVar3[1];
    *(undefined4 *)(param_1 + 0x30) = 0xf;
    *(longlong *)(param_1 + 0x38) = (longlong)pcVar2 - lVar4;
    iVar15 = iVar13;
    if (*(int *)(param_1 + 0x30) != 0) {
      return;
    }
code_r0x0001805fd5d6:
    if (bVar8) {
      iVar15 = -iVar15;
    }
  }
code_r0x0001805fd5dd:
  if (!bVar5) {
    if (bVar6) {
      if (bVar7) {
        cVar11 = FUN_1805fd800(param_3,~uVar16 + 1);
      }
      else {
        cVar11 = FUN_1805fd8b0(param_3,uVar16);
      }
    }
    else if (bVar7) {
      cVar11 = FUN_1805fd720(param_3,~uVar14 + 1);
    }
    else {
      cVar11 = FUN_1805fd790(param_3,uVar14);
    }
    goto code_r0x0001805fd699;
  }
  iVar17 = iVar17 + iVar15;
  if (iVar17 < -0x134) {
    dVar19 = dVar19 / _UNK_1807ee860;
    iVar17 = iVar17 + 0x134;
    if (-0x135 < iVar17) goto code_r0x0001805fd606;
    dVar19 = 0.0;
  }
  else {
code_r0x0001805fd606:
    if (iVar17 < 0) {
      dVar19 = dVar19 / *(double *)(&UNK_1807d48b0 + (longlong)iVar17 * -8);
    }
    else {
      dVar19 = dVar19 * *(double *)(&UNK_1807d48b0 + (longlong)iVar17 * 8);
    }
    if (_UNK_1807ee868 < dVar19) {
      *(undefined4 *)(param_1 + 0x30) = 0xd;
      *(longlong *)(param_1 + 0x38) = lVar18;
      if (*(int *)(param_1 + 0x30) != 0) {
        return;
      }
    }
  }
  if (bVar7) {
    dVar19 = (double)CONCAT44((uint)((ulonglong)dVar19 >> 0x20) ^ _UNK_1807ee894,
                              SUB84(dVar19,0) ^ _UNK_1807ee890);
  }
  cVar11 = FUN_1805fd950(param_3,dVar19);
code_r0x0001805fd699:
  if (cVar11 == '\0') {
    *(undefined4 *)(param_1 + 0x30) = 0x10;
    *(longlong *)(param_1 + 0x38) = lVar18;
  }
  return;
code_r0x0001805fd188:
  uVar16 = (ulonglong)uVar14;
  bVar5 = true;
code_r0x0001805fd1aa:
  bVar6 = bVar5;
  bVar5 = false;
  if (bVar6) {
    if (bVar7) {
code_r0x0001805fd1d0:
      puVar3 = (undefined8 *)*param_2;
      pcVar2 = (char *)*puVar3;
      if (((pcVar2 == (char *)puVar3[2]) || (*pcVar2 < '0')) ||
         ((pcVar2 != (char *)puVar3[2] && ('9' < *pcVar2)))) goto code_r0x0001805fcf8e;
      if (uVar16 < 0xccccccccccccccc) {
code_r0x0001805fd212:
        if (pcVar2 == (char *)puVar3[2]) goto code_r0x0001805fd218;
        cVar11 = *pcVar2;
        *puVar3 = pcVar2 + 1;
      }
      else {
        if (uVar16 != 0xccccccccccccccc) goto code_r0x0001805fd2b0;
        if (pcVar2 != (char *)puVar3[2]) {
          if (*pcVar2 < '9') goto code_r0x0001805fd212;
code_r0x0001805fd2b0:
          dVar19 = (double)(longlong)uVar16;
          if ((longlong)uVar16 < 0) {
            dVar19 = dVar19 + dVar10;
          }
          bVar5 = true;
          do {
            puVar3 = (undefined8 *)*param_2;
            pcVar2 = (char *)*puVar3;
            if ((pcVar2 == (char *)puVar3[2]) || (*pcVar2 < '0')) goto code_r0x0001805fcf8e;
            if (pcVar2 == (char *)puVar3[2]) {
code_r0x0001805fd2fe:
              cVar11 = '\0';
            }
            else {
              if ('9' < *pcVar2) goto code_r0x0001805fcf8e;
              if (pcVar2 == (char *)puVar3[2]) goto code_r0x0001805fd2fe;
              cVar11 = *pcVar2;
              *puVar3 = pcVar2 + 1;
            }
            dVar19 = (double)(cVar11 + -0x30) + dVar19 * dVar9;
          } while( true );
        }
code_r0x0001805fd218:
        cVar11 = '\0';
      }
      iVar15 = iVar15 + 1;
      uVar16 = (ulonglong)((int)cVar11 - 0x30) + uVar16 * 10;
      goto code_r0x0001805fd1d0;
    }
    while( true ) {
      puVar3 = (undefined8 *)*param_2;
      pcVar2 = (char *)*puVar3;
      if (((pcVar2 == (char *)puVar3[2]) || (*pcVar2 < '0')) ||
         ((pcVar2 != (char *)puVar3[2] && ('9' < *pcVar2)))) break;
      if (uVar16 < 0x1999999999999999) {
code_r0x0001805fd28a:
        if (pcVar2 == (char *)puVar3[2]) goto code_r0x0001805fd290;
        cVar11 = *pcVar2;
        *puVar3 = pcVar2 + 1;
      }
      else {
        if (uVar16 != 0x1999999999999999) goto code_r0x0001805fd2b0;
        if (pcVar2 != (char *)puVar3[2]) {
          if (*pcVar2 < '6') goto code_r0x0001805fd28a;
          goto code_r0x0001805fd2b0;
        }
code_r0x0001805fd290:
        cVar11 = '\0';
      }
      iVar15 = iVar15 + 1;
      uVar16 = (ulonglong)((int)cVar11 - 0x30) + uVar16 * 10;
    }
  }
  goto code_r0x0001805fcf8e;
}

