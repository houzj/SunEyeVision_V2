
void FUN_180030500(longlong *param_1)

{
  longlong *plVar1;
  undefined8 *puVar2;
  longlong lVar3;
  uint uVar4;
  longlong lVar5;
  longlong lVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  double dVar9;
  short sVar10;
  double dVar11;
  ulonglong uVar12;
  int iVar13;
  longlong lVar14;
  longlong lVar15;
  undefined4 *puVar16;
  undefined8 *puVar17;
  longlong lVar18;
  longlong lVar19;
  longlong lVar20;
  longlong lVar21;
  longlong lVar22;
  ulonglong uVar23;
  longlong lVar24;
  void *local_c8;
  longlong lStack_c0;
  undefined8 local_b8;
  void *local_b0;
  longlong lStack_a8;
  undefined8 local_a0;
  longlong local_98;
  longlong local_90;
  ulonglong local_88;
  undefined8 *local_80;
  undefined8 *local_78;
  undefined8 local_68;
  
  local_68 = 0xfffffffffffffffe;
  lVar15 = param_1[1] * 0x220;
  lVar14 = *(longlong *)(*param_1 + 0x670);
  local_c8 = (void *)0x0;
  lStack_c0 = 0;
  lVar24 = 0;
  local_b8 = 0;
  local_b0 = (void *)0x0;
  lStack_a8 = 0;
  local_a0 = 0;
  param_1[2] = *(longlong *)(lVar15 + 0x140 + lVar14);
  param_1[3] = (longlong)*(short *)(lVar15 + 0x14a + lVar14);
  local_98 = lVar14;
  local_90 = lVar15;
  FUN_180034700(&local_80);
  plVar1 = param_1 + 4;
  FUN_1800345b0(plVar1,param_1[2],&local_80);
  dVar9 = DAT_18023a6c0;
  lVar19 = (*(longlong *)(lVar15 + 0x158 + lVar14) - *(longlong *)(lVar15 + 0x150 + lVar14)) / 0xa0;
  puVar7 = local_80;
  puVar8 = local_78;
  do {
    if (lVar19 == 0) {
      if (puVar7 != (undefined8 *)0x0) {
        if (puVar7 != puVar8) {
          puVar17 = puVar7 + 7;
          do {
            if ((void *)puVar17[-2] != (void *)0x0) {
              operator_delete((void *)puVar17[-2]);
              puVar17[-2] = 0;
              puVar17[-1] = 0;
              *puVar17 = 0;
            }
            if ((void *)puVar17[-5] != (void *)0x0) {
              operator_delete((void *)puVar17[-5]);
              puVar17[-5] = 0;
              puVar17[-4] = 0;
              puVar17[-3] = 0;
            }
            puVar2 = puVar17 + 1;
            puVar17 = puVar17 + 8;
          } while (puVar2 != puVar8);
        }
        operator_delete(puVar7);
      }
      if (local_b0 != (void *)0x0) {
        operator_delete(local_b0);
      }
      if (local_c8 != (void *)0x0) {
        operator_delete(local_c8);
      }
      return;
    }
    lVar18 = 0;
    lVar5 = *(longlong *)(lVar15 + 0x150 + lVar14);
    local_80 = puVar7;
    local_78 = puVar8;
    for (lVar3 = (*(longlong *)(lVar5 + 0x20 + lVar24) - *(longlong *)(lVar5 + 0x18 + lVar24)) /
                 0x578; lVar3 != 0; lVar3 = lVar3 + -1) {
      sVar10 = FUN_18002cb30(*(longlong *)(lVar5 + 0x18 + lVar24) + lVar18);
      lVar22 = (longlong)sVar10;
      sVar10 = FUN_18002cbd0(*(longlong *)(lVar5 + 0x18 + lVar24) + lVar18);
      lVar15 = (longlong)sVar10;
      lVar14 = *(longlong *)(lVar5 + 0x18 + lVar24);
      sVar10 = *(short *)(lVar18 + lVar14);
      if (sVar10 == 0xbd) {
        uVar23 = (ulonglong)
                 (((int)*(short *)(lVar18 + 0x200 + lVar14) -
                  (int)*(short *)(lVar18 + 0x1e2 + lVar14)) + 1);
        uVar12 = 0;
        if (3 < uVar23) {
          lVar14 = (lVar15 + 2) * 0x40;
          lVar20 = 0x10;
          lVar21 = (uVar23 - 4 >> 2) + 1;
          uVar12 = lVar21 * 4;
          lVar15 = lVar15 + uVar12;
          do {
            uVar4 = *(uint *)(*(longlong *)(lVar18 + 0x1e8 + *(longlong *)(lVar5 + 0x18 + lVar24)) +
                              -0xc + lVar20);
            iVar13 = (int)uVar4 >> 2;
            if ((uVar4 >> 1 & 1) == 0) {
              dVar11 = (double)((longlong)iVar13 << 0x22);
              if ((uVar4 & 1) != 0) {
                dVar11 = dVar11 * dVar9;
              }
              lVar6 = *(longlong *)(*plVar1 + lVar22 * 0x18);
              *(undefined4 *)(lVar6 + -0x80 + lVar14) = 2;
              *(double *)(lVar6 + -0x78 + lVar14) = dVar11;
            }
            else {
              if ((uVar4 & 1) != 0) {
                iVar13 = (int)((double)iVar13 * dVar9);
              }
              lVar6 = *(longlong *)(*plVar1 + lVar22 * 0x18);
              *(undefined4 *)(lVar6 + -0x80 + lVar14) = 1;
              *(int *)(lVar6 + -0x7c + lVar14) = iVar13;
            }
            uVar4 = *(uint *)(*(longlong *)(lVar18 + 0x1e8 + *(longlong *)(lVar5 + 0x18 + lVar24)) +
                              -4 + lVar20);
            iVar13 = (int)uVar4 >> 2;
            if ((uVar4 >> 1 & 1) == 0) {
              dVar11 = (double)((longlong)iVar13 << 0x22);
              if ((uVar4 & 1) != 0) {
                dVar11 = dVar11 * dVar9;
              }
              lVar6 = *(longlong *)(*plVar1 + lVar22 * 0x18);
              *(undefined4 *)(lVar6 + -0x40 + lVar14) = 2;
              *(double *)(lVar6 + -0x38 + lVar14) = dVar11;
            }
            else {
              if ((uVar4 & 1) != 0) {
                iVar13 = (int)((double)iVar13 * dVar9);
              }
              lVar6 = *(longlong *)(*plVar1 + lVar22 * 0x18);
              *(undefined4 *)(lVar6 + -0x40 + lVar14) = 1;
              *(int *)(lVar6 + -0x3c + lVar14) = iVar13;
            }
            uVar4 = *(uint *)(*(longlong *)(lVar18 + 0x1e8 + *(longlong *)(lVar5 + 0x18 + lVar24)) +
                              4 + lVar20);
            iVar13 = (int)uVar4 >> 2;
            if ((uVar4 >> 1 & 1) == 0) {
              dVar11 = (double)((longlong)iVar13 << 0x22);
              if ((uVar4 & 1) != 0) {
                dVar11 = dVar11 * dVar9;
              }
              lVar6 = *(longlong *)(*plVar1 + lVar22 * 0x18);
              *(undefined4 *)(lVar14 + lVar6) = 2;
              *(double *)(lVar14 + 8 + lVar6) = dVar11;
            }
            else {
              if ((uVar4 & 1) != 0) {
                iVar13 = (int)((double)iVar13 * dVar9);
              }
              lVar6 = *(longlong *)(*plVar1 + lVar22 * 0x18);
              *(undefined4 *)(lVar14 + lVar6) = 1;
              *(int *)(lVar14 + 4 + lVar6) = iVar13;
            }
            uVar4 = *(uint *)(*(longlong *)(lVar18 + 0x1e8 + *(longlong *)(lVar5 + 0x18 + lVar24)) +
                              0xc + lVar20);
            iVar13 = (int)uVar4 >> 2;
            if ((uVar4 >> 1 & 1) == 0) {
              dVar11 = (double)((longlong)iVar13 << 0x22);
              if ((uVar4 & 1) != 0) {
                dVar11 = dVar11 * dVar9;
              }
              lVar6 = *(longlong *)(*plVar1 + lVar22 * 0x18);
              *(undefined4 *)(lVar6 + 0x40 + lVar14) = 2;
              *(double *)(lVar6 + 0x48 + lVar14) = dVar11;
            }
            else {
              if ((uVar4 & 1) != 0) {
                iVar13 = (int)((double)iVar13 * dVar9);
              }
              lVar6 = *(longlong *)(*plVar1 + lVar22 * 0x18);
              *(undefined4 *)(lVar6 + 0x40 + lVar14) = 1;
              *(int *)(lVar6 + 0x44 + lVar14) = iVar13;
            }
            lVar14 = lVar14 + 0x100;
            lVar20 = lVar20 + 0x20;
            lVar21 = lVar21 + -1;
            local_88 = uVar12;
          } while (lVar21 != 0);
        }
        if (uVar12 < uVar23) {
          lVar15 = lVar15 << 6;
          lVar14 = uVar12 * 8;
          lVar20 = uVar23 - uVar12;
          do {
            uVar4 = *(uint *)(*(longlong *)(lVar18 + 0x1e8 + *(longlong *)(lVar5 + 0x18 + lVar24)) +
                              4 + lVar14);
            iVar13 = (int)uVar4 >> 2;
            if ((uVar4 >> 1 & 1) == 0) {
              dVar11 = (double)((longlong)iVar13 << 0x22);
              if ((uVar4 & 1) != 0) {
                dVar11 = dVar11 * dVar9;
              }
              lVar21 = *(longlong *)(*plVar1 + lVar22 * 0x18);
              *(undefined4 *)(lVar15 + lVar21) = 2;
              *(double *)(lVar15 + 8 + lVar21) = dVar11;
            }
            else {
              if ((uVar4 & 1) != 0) {
                iVar13 = (int)((double)iVar13 * dVar9);
              }
              lVar21 = *(longlong *)(*plVar1 + lVar22 * 0x18);
              *(undefined4 *)(lVar15 + lVar21) = 1;
              *(int *)(lVar15 + 4 + lVar21) = iVar13;
            }
            lVar14 = lVar14 + 8;
            lVar15 = lVar15 + 0x40;
            lVar20 = lVar20 + -1;
          } while (lVar20 != 0);
        }
      }
      else if (sVar10 == 0xfd) {
        lVar14 = *(longlong *)(lVar18 + 0x110 + lVar14) * 0x38 + *(longlong *)(*param_1 + 0x568);
        if ((*(byte *)(lVar14 + 0x30) & 1) == 0) {
          FUN_180030f00(&local_b0,lVar14 + 0x18);
          FUN_180031010(&local_b0,(lStack_a8 - (longlong)local_b0) + 1);
          *(undefined1 *)(lStack_a8 + -1) = 0;
          FUN_180030be0(lVar15 * 0x40 + *(longlong *)(*plVar1 + lVar22 * 0x18),local_b0);
        }
        else {
          FUN_180032600(&local_c8);
          FUN_180032740(&local_c8,(lStack_c0 - (longlong)local_c8 >> 1) + 1);
          *(undefined2 *)(lStack_c0 + -2) = 0;
          FUN_180030ce0(lVar15 * 0x40 + *(longlong *)(*plVar1 + lVar22 * 0x18),local_c8);
        }
      }
      else if (sVar10 == 0x203) {
        dVar11 = *(double *)(lVar18 + 0x260 + lVar14);
LAB_180030705:
        puVar16 = (undefined4 *)(lVar15 * 0x40 + *(longlong *)(*plVar1 + lVar22 * 0x18));
        *puVar16 = 2;
        *(double *)(puVar16 + 2) = dVar11;
      }
      else if (sVar10 == 0x205) {
        if (*(char *)(lVar18 + 0xb7 + lVar14) == '\0') {
          iVar13 = (int)*(char *)(lVar18 + 0xb6 + lVar14);
          goto LAB_1800306df;
        }
      }
      else if (sVar10 == 0x27e) {
        uVar4 = *(uint *)(lVar18 + 0x2c8 + lVar14);
        iVar13 = (int)uVar4 >> 2;
        if ((uVar4 >> 1 & 1) == 0) {
          dVar11 = (double)((longlong)iVar13 << 0x22);
          if ((uVar4 & 1) != 0) {
            dVar11 = dVar11 * dVar9;
          }
          goto LAB_180030705;
        }
        if ((uVar4 & 1) != 0) {
          iVar13 = (int)((double)iVar13 * dVar9);
        }
LAB_1800306df:
        puVar16 = (undefined4 *)(lVar15 * 0x40 + *(longlong *)(*plVar1 + lVar22 * 0x18));
        *puVar16 = 1;
        puVar16[1] = iVar13;
      }
      lVar18 = lVar18 + 0x578;
      lVar15 = local_90;
      lVar14 = local_98;
    }
    lVar24 = lVar24 + 0xa0;
    lVar19 = lVar19 + -1;
    puVar7 = local_80;
    puVar8 = local_78;
  } while( true );
}

