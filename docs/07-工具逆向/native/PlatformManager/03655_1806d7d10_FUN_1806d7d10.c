
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d7d10(longlong *param_1,longlong *param_2)

{
  ulonglong *puVar1;
  undefined4 uVar2;
  code *pcVar3;
  longlong *plVar4;
  char cVar5;
  uint uVar6;
  longlong *plVar7;
  undefined8 *puVar8;
  undefined8 uVar9;
  longlong lVar10;
  uint *puVar11;
  ulonglong uVar12;
  undefined8 uVar13;
  longlong *plVar14;
  longlong *plVar15;
  longlong lVar16;
  ulonglong uVar17;
  ulonglong *puVar18;
  ulonglong uVar19;
  longlong *plVar20;
  uint uVar21;
  ulonglong uVar22;
  bool bVar23;
  undefined1 auStack_1d8 [32];
  undefined1 *puStack_1b8;
  undefined8 uStack_1b0;
  undefined1 uStack_1a8;
  undefined1 auStack_1a7 [7];
  undefined8 uStack_1a0;
  longlong *plStack_198;
  ulonglong *puStack_190;
  ulonglong *puStack_188;
  ulonglong *puStack_180;
  undefined8 uStack_178;
  undefined1 uStack_170;
  undefined7 uStack_16f;
  undefined8 uStack_160;
  ulonglong uStack_158;
  undefined1 uStack_150;
  undefined7 uStack_14f;
  undefined8 uStack_140;
  ulonglong uStack_138;
  uint uStack_130;
  uint uStack_12c;
  uint uStack_128;
  uint uStack_124;
  undefined8 uStack_120;
  ulonglong uStack_118;
  undefined1 uStack_110;
  undefined7 uStack_10f;
  longlong lStack_100;
  ulonglong uStack_f8;
  undefined1 uStack_f0;
  undefined7 uStack_ef;
  undefined8 uStack_e0;
  ulonglong uStack_d8;
  longlong *aplStack_b8 [2];
  undefined8 uStack_a8;
  ulonglong uStack_a0;
  undefined1 uStack_98;
  undefined7 uStack_97;
  undefined8 uStack_88;
  ulonglong uStack_80;
  longlong *aplStack_78 [3];
  ulonglong uStack_60;
  ulonglong uStack_40;
  
  uStack_178 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_1d8;
  uVar22 = 0;
  uStack_1a0 = uStack_1a0 & 0xffffffff00000000;
  plStack_198 = param_2;
  if (*(int *)(param_1[2] + 0x20) == 0) {
    uStack_138 = 0xf;
    uStack_140 = 0;
    uStack_150 = 0;
    FUN_180577de0(&uStack_150,&UNK_1807670e8,0x18);
    puStack_1b8 = &uStack_150;
    FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],7);
  }
  else {
    plVar7 = *(longlong **)(*(longlong *)(*(longlong *)(param_1[2] + 0x28) + 8) + 0x18);
    uVar12 = plVar7[2];
    if (0xf < (ulonglong)plVar7[3]) {
      plVar7 = (longlong *)*plVar7;
    }
    uVar19 = 0x14;
    if (uVar12 < 0x14) {
      uVar19 = uVar12;
    }
    if (uVar19 == 0) {
      uVar6 = 0;
    }
    else {
      uVar6 = func_0x00018074660a(plVar7,&UNK_180766ec0);
    }
    if (uVar6 == 0) {
      if (uVar12 < 0x14) {
        uVar6 = 0xffffffff;
      }
      else {
        uVar6 = (uint)(uVar12 != 0x14);
      }
    }
    if (uVar6 != 0) {
      plVar7 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,aplStack_b8);
      FUN_1806d6070((undefined8 *)*param_1,&uStack_130,*(undefined8 *)*param_1,
                    *(undefined8 *)(*plVar7 + 8));
      if (uStack_130 == 1) {
        puVar8 = (undefined8 *)CONCAT44(uStack_124,uStack_128);
      }
      else {
        puVar8 = (undefined8 *)(**(code **)(*param_2 + 0xb0))(param_2,&uStack_98);
        puVar8 = (undefined8 *)*puVar8;
      }
      bVar23 = puVar8 == (undefined8 *)0x0;
      if (bVar23) {
        uStack_1a8 = 0;
        uVar9 = func_0x0001806e5510(aplStack_78,3,&UNK_1807655f8,0x160b);
        uStack_1a0 = CONCAT44(uStack_1a0._4_4_,1);
        uVar9 = FUN_1806e5700(uVar9,&UNK_180767148);
        func_0x0001806e5630(&uStack_1a8,uVar9);
      }
      uVar6 = (uint)bVar23;
      if (bVar23) {
        uVar6 = 0;
        FUN_1806e55d0(aplStack_78);
      }
      uStack_1a0 = 0;
      puStack_190 = (ulonglong *)0x0;
      puStack_188 = (ulonglong *)0x0;
      puStack_180 = (ulonglong *)0x0;
      uStack_f8 = 0xf;
      lStack_100 = 0;
      uStack_110 = 0;
      FUN_180577de0(&uStack_110,&UNK_1807c90ad,0);
      lVar10 = param_1[2];
      uVar12 = uVar22;
      if (0 < *(int *)(lVar10 + 0x20)) {
        aplStack_b8[0] = (longlong *)0x0;
        do {
          plVar7 = aplStack_b8[0];
          uVar9 = *(undefined8 *)
                   (*(longlong *)(*(longlong *)(lVar10 + 0x28) + 8 + (longlong)aplStack_b8[0]) +
                   0x18);
          if (lStack_100 != 0) {
            FUN_180581e20(&uStack_110,&UNK_1807cfcb0,1);
          }
          if (*(char *)(*(longlong *)(*(longlong *)(param_1[2] + 0x28) + 8 + (longlong)plVar7) +
                       0x20) == '\0') {
            FUN_180581d00(&uStack_110,uVar9,0,0xffffffffffffffff);
            uVar12 = FUN_1806d5a70(puVar8,uVar9);
            uStack_1a0 = uVar12;
          }
          else {
            uVar9 = FUN_1805fb7b0(&uStack_170,&UNK_18076716c,uVar9);
            uVar9 = FUN_180583260(&uStack_f0,uVar9,&UNK_180765800);
            FUN_180581d00(&uStack_110,uVar9,0,0xffffffffffffffff);
            if (0xf < uStack_d8) {
              func_0x000180745cac(CONCAT71(uStack_ef,uStack_f0));
            }
            uStack_d8 = 0xf;
            uStack_e0 = 0;
            uStack_f0 = 0;
            if (0xf < uStack_158) {
              func_0x000180745cac(CONCAT71(uStack_16f,uStack_170));
            }
            plVar20 = (longlong *)*param_1;
            puStack_1b8 = (undefined1 *)((ulonglong)puStack_1b8 & 0xffffffff00000000);
            FUN_1806d9440(plVar20,&uStack_130);
            if (uStack_130 == 0) {
              plVar7 = aplStack_b8[0];
              if (*(char *)(*plVar20 + 0x29) != '\0') {
                puVar11 = (uint *)FUN_1806d9a10(plVar20,&uStack_150);
                uStack_130 = *puVar11;
                uStack_12c = puVar11[1];
                uStack_128 = puVar11[2];
                uStack_124 = puVar11[3];
                plVar7 = aplStack_b8[0];
                if (uStack_130 != 0) goto code_r0x0001806d8075;
              }
            }
            else {
code_r0x0001806d8075:
              plVar7 = aplStack_b8[0];
              if (uStack_130 == 2) {
                uVar12 = CONCAT44(uStack_124,uStack_128);
                uStack_1a0 = uVar12;
              }
            }
          }
          if (uVar12 == 0) {
            if (*(char *)(*(longlong *)*param_1 + 0x29) != '\0') {
code_r0x0001806d831f:
              FUN_1806c9e50(param_1,param_1[2],plStack_198);
              goto code_r0x0001806d88f3;
            }
            if (((longlong *)*param_1)[0x18] == 0) {
              uVar9 = FUN_1805fb7b0(aplStack_78,&UNK_180767208,&uStack_110);
              puStack_1b8 = (undefined1 *)FUN_180583260(&uStack_170,uVar9,&UNK_180767218);
              FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],7);
              if (0xf < uStack_158) {
                func_0x000180745cac(CONCAT71(uStack_16f,uStack_170));
              }
            }
            else {
              uVar9 = FUN_1805815f0(&uStack_110,aplStack_78,1);
              uVar13 = FUN_1805fb7b0(&uStack_170,&UNK_180767208,&uStack_110);
              uVar13 = FUN_180583260(aplStack_b8,uVar13,&UNK_1807671f0);
              uVar13 = FUN_1806c0350(&uStack_130,uVar13,*param_1 + 0xb0);
              uVar13 = FUN_180583260(&uStack_98,uVar13,&UNK_180767170);
              uVar9 = FUN_1805a1e80(&uStack_150,uVar13,uVar9);
              puStack_1b8 = (undefined1 *)FUN_180583260(&uStack_f0,uVar9,&UNK_180765a38);
              FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],7);
              if (0xf < uStack_d8) {
                func_0x000180745cac(CONCAT71(uStack_ef,uStack_f0));
              }
              uStack_d8 = 0xf;
              uStack_e0 = 0;
              uStack_f0 = 0;
              if (0xf < uStack_138) {
                func_0x000180745cac(CONCAT71(uStack_14f,uStack_150));
              }
              uStack_138 = 0xf;
              uStack_140 = 0;
              uStack_150 = 0;
              if (0xf < uStack_80) {
                func_0x000180745cac(CONCAT71(uStack_97,uStack_98));
              }
              uStack_80 = 0xf;
              uStack_88 = 0;
              uStack_98 = 0;
              if (0xf < uStack_118) {
                func_0x000180745cac(CONCAT44(uStack_12c,uStack_130));
              }
              uStack_118 = 0xf;
              uStack_120 = 0;
              uStack_130 = uStack_130 & 0xffffff00;
              if (0xf < uStack_a0) {
                func_0x000180745cac(aplStack_b8[0]);
              }
              uStack_a0 = 0xf;
              uStack_a8 = 0;
              aplStack_b8[0] = (longlong *)((ulonglong)aplStack_b8[0] & 0xffffffffffffff00);
              if (0xf < uStack_158) {
                func_0x000180745cac(CONCAT71(uStack_16f,uStack_170));
              }
            }
            uStack_158 = 0xf;
            uStack_160 = 0;
            uStack_170 = 0;
            plVar7 = aplStack_78[0];
            if (0xf < uStack_60) goto code_r0x0001806d88ed;
            goto code_r0x0001806d88f3;
          }
          if (*(undefined8 **)(uVar12 + 0x50) != puVar8) {
            if (*(char *)(*(longlong *)(uVar12 + 0x50) + 0x28) == '\0') {
              uVar9 = FUN_1805fb7b0(&uStack_170,&UNK_180767258,&uStack_110);
              uVar9 = FUN_180583260(&uStack_130,uVar9,&UNK_180767228);
              uVar9 = FUN_1806c0350(&uStack_150,uVar9,*puVar8);
              puStack_1b8 = (undefined1 *)FUN_180583260(&uStack_f0,uVar9,&UNK_180765bd0);
              FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],7);
              if (0xf < uStack_d8) {
                func_0x000180745cac(CONCAT71(uStack_ef,uStack_f0));
              }
              uStack_d8 = 0xf;
              uStack_e0 = 0;
              uStack_f0 = 0;
              if (0xf < uStack_138) {
                func_0x000180745cac(CONCAT71(uStack_14f,uStack_150));
              }
              uStack_138 = 0xf;
              uStack_140 = 0;
              uStack_150 = 0;
              if (0xf < uStack_118) {
                func_0x000180745cac(CONCAT44(uStack_12c,uStack_130));
              }
              uStack_118 = 0xf;
              uStack_120 = 0;
              uStack_130 = uStack_130 & 0xffffff00;
              goto code_r0x0001806d8281;
            }
            goto code_r0x0001806d831f;
          }
          if ((int)uVar22 < *(int *)(param_1[2] + 0x20) + -1) {
            if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(uVar12 + 0x3c) * 4) == 10) {
              if (*(int *)(uVar12 + 0x40) != 3) {
                if ((&uStack_1a0 < puStack_188) && (puStack_190 <= &uStack_1a0)) {
                  lVar10 = (longlong)&uStack_1a0 - (longlong)puStack_190;
                  if ((puStack_188 == puStack_180) &&
                     ((longlong)puStack_180 - (longlong)puStack_188 >> 3 == 0)) {
                    lVar16 = (longlong)puStack_188 - (longlong)puStack_190 >> 3;
                    if (lVar16 == 0x1fffffffffffffff) {
                      __Xlength_error_std__YAXPEBD_Z(&UNK_1807c9fb0);
                      pcVar3 = (code *)swi(3);
                      (*pcVar3)();
                      return;
                    }
                    uVar19 = lVar16 + 1;
                    uVar17 = (longlong)puStack_180 - (longlong)puStack_190 >> 3;
                    if (0x1fffffffffffffff - (uVar17 >> 1) < uVar17) {
                      uVar17 = 0;
                    }
                    else {
                      uVar17 = uVar17 + (uVar17 >> 1);
                    }
                    if (uVar17 < uVar19) {
                      uVar17 = uVar19;
                    }
                    FUN_1806e1b90(&puStack_190,uVar17);
                  }
                  if (puStack_188 != (ulonglong *)0x0) {
                    *puStack_188 = puStack_190[lVar10 >> 3];
                  }
                }
                else {
                  if (puStack_188 == puStack_180) {
                    FUN_1806e2490(&puStack_190,1);
                  }
                  if (puStack_188 != (ulonglong *)0x0) {
                    *puStack_188 = uVar12;
                  }
                }
                puStack_188 = puStack_188 + 1;
                puVar8 = *(undefined8 **)(uVar12 + 0x68);
                goto code_r0x0001806d81e8;
              }
              uVar9 = FUN_1805fb7b0(&uStack_170,&UNK_180767258,&uStack_110);
              puStack_1b8 = (undefined1 *)FUN_180583260(&uStack_f0,uVar9,&UNK_180767290);
              FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],7);
              if (0xf < uStack_d8) {
                func_0x000180745cac(CONCAT71(uStack_ef,uStack_f0));
              }
              uStack_d8 = 0xf;
              uStack_e0 = 0;
              uStack_f0 = 0;
            }
            else {
              uVar9 = FUN_1805fb7b0(&uStack_170,&UNK_180767208,&uStack_110);
              puStack_1b8 = (undefined1 *)FUN_180583260(&uStack_f0,uVar9,&UNK_180767268);
              FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],7);
              if (0xf < uStack_d8) {
                func_0x000180745cac(CONCAT71(uStack_ef,uStack_f0));
              }
              uStack_d8 = 0xf;
              uStack_e0 = 0;
              uStack_f0 = 0;
            }
code_r0x0001806d8281:
            if (uStack_158 < 0x10) goto code_r0x0001806d88f3;
            plVar7 = (longlong *)CONCAT71(uStack_16f,uStack_170);
            goto code_r0x0001806d88ed;
          }
code_r0x0001806d81e8:
          uVar21 = (int)uVar22 + 1;
          uVar22 = (ulonglong)uVar21;
          aplStack_b8[0] = plVar7 + 1;
          lVar10 = param_1[2];
          param_2 = plStack_198;
        } while ((int)uVar21 < *(int *)(lVar10 + 0x20));
      }
      plVar20 = plStack_198;
      if (*(int *)(uVar12 + 0x40) == 3) {
code_r0x0001806d868f:
        plVar14 = (longlong *)func_0x000180745d1e(8);
        plVar7 = (longlong *)0x0;
        if (plVar14 != (longlong *)0x0) {
          *plVar14 = 0;
          plVar7 = plVar14;
        }
        aplStack_b8[0] = plVar7;
        cVar5 = FUN_1806daec0(param_1,uVar12,plVar7);
        if (cVar5 != '\0') {
          bVar23 = puStack_188 == puStack_190;
          puVar18 = puStack_188;
          while (!bVar23) {
            plVar15 = (longlong *)func_0x000180745d1e(8);
            plVar14 = (longlong *)0x0;
            if (plVar15 != (longlong *)0x0) {
              *plVar15 = 0;
              plVar14 = plVar15;
            }
            puVar1 = puVar18 + -1;
            uVar22 = *puVar1;
            plStack_198 = plVar14;
            if (*(int *)(uVar22 + 0x3c) == 10) {
              uVar9 = FUN_1806f66c0(plVar14,*(undefined4 *)(uVar22 + 0x38));
              FUN_1806f6d10(uVar9,plVar7);
            }
            else {
              if (*(int *)(uVar22 + 0x3c) != 0xb) {
                auStack_1a7[0] = 0;
                uVar9 = func_0x0001806e5510(&uStack_f0,3,&UNK_1807655f8,0x1699);
                uVar2 = *(undefined4 *)(puVar18[-1] + 0x3c);
                uVar9 = FUN_1806e5700(uVar9,&UNK_180767348);
                uVar9 = FUN_1806e5670(uVar9,uVar2);
                func_0x0001806e5630(auStack_1a7,uVar9);
                FUN_1806e55d0(&uStack_f0);
                if (plVar14 != (longlong *)0x0) {
                  if (*plVar14 != 0) {
                    FUN_1806f69a0(plVar14);
                  }
                  func_0x000180745cac(plVar14);
                }
                goto code_r0x0001806d88d7;
              }
              uVar9 = FUN_1806f67c0(plVar14,*(undefined4 *)(uVar22 + 0x38));
              func_0x00018072ac10(&uStack_130,uVar9);
              FUN_1806f7400(&uStack_170,&uStack_130);
              FUN_1806f3910(plVar7,&uStack_170);
              uVar21 = uVar6;
              if ((char)uStack_158 != '\0') {
                uStack_1a8 = 0;
                uVar9 = func_0x0001806e5510(aplStack_78,3,&UNK_1807655f8,0x168c);
                uVar21 = uVar6 | 2;
                uStack_1a0 = CONCAT44(uStack_1a0._4_4_,uVar6) | 2;
                uVar9 = FUN_1806e5700(uVar9,&UNK_1807672f0);
                uVar9 = FUN_1806e5700(uVar9,&UNK_180767310);
                uVar9 = FUN_1806e5640(uVar9,&uStack_110);
                uVar9 = FUN_1806e5700(uVar9,&UNK_180765bd0);
                func_0x0001806e5630(&uStack_1a8,uVar9);
              }
              if ((uVar21 & 2) != 0) {
                uVar21 = uVar21 & 0xfffffffd;
                FUN_1806e55d0(aplStack_78);
              }
              FUN_1806f7550(&uStack_170);
              func_0x00018072ac50(&uStack_130);
              uVar6 = uVar21;
            }
            plStack_198 = (longlong *)0x0;
            plVar15 = plVar7;
            plVar4 = aplStack_b8[0];
            if ((plVar14 != plVar7) &&
               (plVar15 = plVar14, plVar4 = plVar14, plVar7 != (longlong *)0x0)) {
              if (*plVar7 != 0) {
                FUN_1806f69a0(plVar7);
              }
              func_0x000180745cac(plVar7);
            }
            aplStack_b8[0] = plVar4;
            plVar7 = plVar15;
            puVar18 = puVar1;
            bVar23 = puVar1 == puStack_190;
          }
          plVar14 = (longlong *)(**(code **)(*plVar20 + 0xa8))(plVar20);
          uVar9 = (**(code **)(*plVar14 + 0x10))(plVar14,plVar20);
          FUN_1806f6d10(uVar9,plVar7);
        }
code_r0x0001806d88d7:
        if (plVar7 != (longlong *)0x0) {
          if (*plVar7 != 0) {
            FUN_1806f69a0(plVar7);
          }
code_r0x0001806d88ed:
          func_0x000180745cac(plVar7);
        }
      }
      else {
        plVar7 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
        puVar1 = puStack_188;
        puVar18 = puStack_190;
        plVar20 = plStack_198;
        uStack_1b0 = (**(code **)(*plVar7 + 8))(plVar7,plStack_198);
        puStack_1b8 = &uStack_110;
        cVar5 = FUN_1806d4c60(param_1,puVar18,puVar1,uVar12);
        if (cVar5 != '\0') goto code_r0x0001806d868f;
      }
code_r0x0001806d88f3:
      if (0xf < uStack_f8) {
        func_0x000180745cac(CONCAT71(uStack_10f,uStack_110));
      }
      uStack_f8 = 0xf;
      lStack_100 = 0;
      uStack_110 = 0;
      if (puStack_190 != (ulonglong *)0x0) {
        __Orphan_all__Container_base0_std__QEAAXXZ(&puStack_190);
        func_0x000180745cac(puStack_190);
      }
      goto code_r0x0001806d8938;
    }
    uStack_138 = 0xf;
    uStack_140 = 0;
    uStack_150 = 0;
    FUN_180577de0(&uStack_150,&UNK_180767108,0x39);
    puStack_1b8 = &uStack_150;
    FUN_1806c8710(*param_1,param_1[1] + 0x20,param_1[2],7);
  }
  if (0xf < uStack_138) {
    func_0x000180745cac(CONCAT71(uStack_14f,uStack_150));
  }
code_r0x0001806d8938:
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_1d8);
  return;
}

