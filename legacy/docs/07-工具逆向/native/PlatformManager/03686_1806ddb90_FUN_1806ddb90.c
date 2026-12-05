
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806ddb90(undefined8 param_1,longlong param_2,longlong param_3)

{
  char cVar1;
  longlong lVar2;
  ulonglong uVar3;
  longlong *plVar4;
  uint uVar5;
  undefined8 **ppuVar6;
  undefined8 uVar7;
  undefined1 *puVar8;
  undefined1 *puVar9;
  longlong *plVar10;
  undefined8 *puVar11;
  int iVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  undefined8 *puVar15;
  longlong lVar16;
  longlong lVar17;
  ulonglong uVar18;
  ulonglong uVar19;
  ulonglong uVar20;
  undefined1 *puVar21;
  undefined1 auStack_198 [32];
  undefined1 *puStack_178;
  undefined1 auStack_168 [8];
  longlong lStack_160;
  int iStack_158;
  undefined8 *puStack_150;
  undefined8 uStack_148;
  undefined8 *puStack_140;
  undefined1 *puStack_138;
  longlong lStack_130;
  undefined8 uStack_128;
  longlong lStack_120;
  undefined8 *puStack_118;
  undefined8 *puStack_110;
  undefined8 *puStack_108;
  undefined8 *puStack_100;
  undefined8 *puStack_f8;
  undefined8 uStack_f0;
  undefined1 uStack_e8;
  undefined7 uStack_e7;
  ulonglong uStack_d8;
  ulonglong uStack_d0;
  undefined1 uStack_c8;
  undefined7 uStack_c7;
  undefined8 uStack_b8;
  ulonglong uStack_b0;
  undefined1 uStack_a8;
  undefined7 uStack_a7;
  undefined8 uStack_98;
  ulonglong uStack_90;
  undefined1 uStack_88;
  undefined7 uStack_87;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  undefined8 auStack_48 [3];
  ulonglong uStack_30;
  ulonglong uStack_28;
  
  uStack_f0 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_198;
  iStack_158 = 0;
  iVar12 = 0;
  lStack_160 = param_3;
  lStack_130 = param_2;
  uStack_128 = param_1;
  if (0 < *(int *)(param_2 + 0x48)) {
    lVar17 = 0;
    do {
      FUN_1806ddb90(uStack_128,(longlong)iVar12 * 0xa8 + *(longlong *)(param_2 + 0x50),
                    *(undefined8 *)(*(longlong *)(lStack_160 + 0x60) + 8 + lVar17));
      iVar12 = iVar12 + 1;
      lVar17 = lVar17 + 8;
    } while (iVar12 < *(int *)(param_2 + 0x48));
  }
  iVar12 = 0;
  lVar17 = lStack_160;
  if (0 < *(int *)(param_2 + 0x58)) {
    lVar16 = 0;
    puStack_140 = (undefined8 *)0x0;
    do {
      lStack_120 = *(longlong *)((longlong)puStack_140 + *(longlong *)(lVar17 + 0x78) + 8);
      lVar2 = *(longlong *)(lStack_130 + 0x60);
      if ((0 < *(int *)(lVar2 + 0x2c + lVar16)) &&
         (*(int *)(*(longlong *)(lVar2 + 0x30 + lVar16) + 0x10) != 0)) {
        uVar7 = *(undefined8 *)(lVar2 + 8 + lVar16);
        uStack_d0 = 0xf;
        uStack_d8 = 0;
        uStack_e8 = 0;
        FUN_180577de0(&uStack_e8,&UNK_180766998,0x2c);
        puStack_178 = &uStack_e8;
        FUN_1806c8710(uStack_128,uVar7,lStack_120,9);
        lVar17 = lStack_160;
        if (0xf < uStack_d0) {
          func_0x000180745cac(CONCAT71(uStack_e7,uStack_e8));
          lVar17 = lStack_160;
        }
      }
      iVar12 = iVar12 + 1;
      puStack_140 = puStack_140 + 1;
      lVar16 = lVar16 + 0x38;
      param_2 = lStack_130;
    } while (iVar12 < *(int *)(lStack_130 + 0x58));
  }
  iVar12 = 0;
  if (0 < *(int *)(param_2 + 0x2c)) {
    lVar16 = 0;
    do {
      FUN_1806dd950(uStack_128,(longlong)iVar12 * 0x90 + *(longlong *)(param_2 + 0x30),
                    *(undefined8 *)(*(longlong *)(lVar17 + 0x30) + 8 + lVar16));
      iVar12 = iVar12 + 1;
      lVar16 = lVar16 + 8;
      lVar17 = lStack_160;
    } while (iVar12 < *(int *)(param_2 + 0x2c));
  }
  iVar12 = 0;
  if (0 < *(int *)(param_2 + 0x78)) {
    lVar17 = 0;
    do {
      FUN_1806dd950(uStack_128,(longlong)iVar12 * 0x90 + *(longlong *)(param_2 + 0x80),
                    *(undefined8 *)(lVar17 + 8 + *(longlong *)(lStack_160 + 0x48)));
      iVar12 = iVar12 + 1;
      lVar17 = lVar17 + 8;
    } while (iVar12 < *(int *)(param_2 + 0x78));
  }
  lVar17 = lStack_160;
  if (0 < *(int *)(param_2 + 0x68)) {
    uVar7 = *(undefined8 *)(param_2 + 8);
    uStack_d0 = 0xf;
    uStack_d8 = 0;
    uStack_e8 = 0;
    FUN_180577de0(&uStack_e8,&UNK_1807667a0,0x2b);
    lVar17 = lStack_160;
    puStack_178 = &uStack_e8;
    FUN_1806c8710(uStack_128,uVar7,lStack_160,9);
    if (0xf < uStack_d0) {
      func_0x000180745cac(CONCAT71(uStack_e7,uStack_e8));
    }
  }
  if (*(char *)(*(longlong *)(param_2 + 0x20) + 0x48) != '\0') {
    uVar7 = *(undefined8 *)(param_2 + 8);
    uStack_d0 = 0xf;
    uStack_d8 = 0;
    uStack_e8 = 0;
    FUN_180577de0(&uStack_e8,&UNK_1807667d0,0x26);
    puStack_178 = &uStack_e8;
    FUN_1806c8710(uStack_128,uVar7,lVar17,9);
    if (0xf < uStack_d0) {
      func_0x000180745cac(CONCAT71(uStack_e7,uStack_e8));
    }
  }
  puStack_150 = (undefined8 *)0x0;
  uStack_148 = 0;
  puStack_150 = (undefined8 *)FUN_1806de890(&puStack_150);
  iStack_158 = 0;
  if (0 < *(int *)(param_2 + 0x2c)) {
    lStack_120 = 0;
    do {
      puStack_138 = (undefined1 *)(lStack_120 * 0x90);
      FUN_1806dc430(&uStack_e8,*(undefined8 *)(puStack_138 + *(longlong *)(param_2 + 0x30)));
      uVar3 = uStack_d8;
      puVar13 = (undefined8 *)puStack_150[1];
      puStack_140 = puStack_150;
      puVar21 = (undefined1 *)CONCAT71(uStack_e7,uStack_e8);
      puVar15 = puStack_150;
      puVar11 = puStack_150;
      uVar20 = uStack_d0;
      puStack_118 = puVar13;
      if (*(char *)((longlong)puVar13 + 0x19) == '\0') {
        do {
          plVar10 = puVar13 + 4;
          puVar8 = &uStack_e8;
          if (0xf < uVar20) {
            puVar8 = puVar21;
          }
          uVar19 = puVar13[6];
          if (0xf < (ulonglong)puVar13[7]) {
            plVar10 = (longlong *)*plVar10;
          }
          uVar18 = uVar3;
          if (uVar19 < uVar3) {
            uVar18 = uVar19;
          }
          if (uVar18 == 0) {
            uVar5 = 0;
          }
          else {
            uVar5 = func_0x00018074660a(plVar10,puVar8);
            puVar21 = (undefined1 *)CONCAT71(uStack_e7,uStack_e8);
            puVar11 = puStack_140;
            uVar20 = uStack_d0;
          }
          puVar15 = puStack_150;
          if (uVar5 == 0) {
            if (uVar19 < uVar3) {
              uVar5 = 0xffffffff;
            }
            else {
              uVar5 = (uint)(uVar19 != uVar3);
            }
          }
          if ((int)uVar5 < 0) {
            puVar14 = (undefined8 *)puVar13[2];
          }
          else {
            puVar14 = (undefined8 *)*puVar13;
            puVar11 = puVar13;
            puStack_140 = puVar13;
          }
          puVar13 = puVar14;
        } while (*(char *)((longlong)puVar14 + 0x19) == '\0');
        if (puVar11 == puStack_150) goto code_r0x0001806ddfb5;
        plVar10 = puVar11 + 4;
        uVar19 = puVar11[6];
        if (0xf < (ulonglong)puVar11[7]) {
          plVar10 = (longlong *)*plVar10;
        }
        puVar8 = &uStack_e8;
        if (0xf < uVar20) {
          puVar8 = puVar21;
        }
        uVar18 = uVar19;
        if (uVar3 < uVar19) {
          uVar18 = uVar3;
        }
        if (uVar18 == 0) {
          uVar5 = 0;
        }
        else {
          uVar5 = func_0x00018074660a(puVar8,plVar10);
          puVar21 = (undefined1 *)CONCAT71(uStack_e7,uStack_e8);
          puVar11 = puStack_140;
          uVar20 = uStack_d0;
        }
        if (uVar5 == 0) {
          if (uVar3 < uVar19) {
            uVar5 = 0xffffffff;
          }
          else {
            uVar5 = (uint)(uVar3 != uVar19);
          }
        }
        if ((int)uVar5 < 0) goto code_r0x0001806ddfb5;
        puStack_f8 = puVar11;
        ppuVar6 = &puStack_f8;
      }
      else {
code_r0x0001806ddfb5:
        puStack_110 = puVar15;
        ppuVar6 = &puStack_110;
      }
      if (*ppuVar6 == puVar15) {
        puStack_140 = (undefined8 *)((longlong)iStack_158 * 0x90 + *(longlong *)(lStack_130 + 0x30))
        ;
        cVar1 = *(char *)((longlong)puStack_118 + 0x19);
        puVar13 = puVar15;
        while (cVar1 == '\0') {
          plVar10 = puStack_118 + 4;
          puVar8 = &uStack_e8;
          if (0xf < uVar20) {
            puVar8 = puVar21;
          }
          uVar19 = puStack_118[6];
          if (0xf < (ulonglong)puStack_118[7]) {
            plVar10 = (longlong *)*plVar10;
          }
          uVar18 = uVar3;
          if (uVar19 < uVar3) {
            uVar18 = uVar19;
          }
          if (uVar18 == 0) {
            uVar5 = 0;
          }
          else {
            uVar5 = func_0x00018074660a(plVar10,puVar8);
            puVar21 = (undefined1 *)CONCAT71(uStack_e7,uStack_e8);
            uVar20 = uStack_d0;
          }
          if (uVar5 == 0) {
            if (uVar19 < uVar3) {
              uVar5 = 0xffffffff;
            }
            else {
              uVar5 = (uint)(uVar19 != uVar3);
            }
          }
          if ((int)uVar5 < 0) {
            puVar11 = (undefined8 *)puStack_118[2];
            puStack_118 = puVar15;
          }
          else {
            puVar11 = (undefined8 *)*puStack_118;
          }
          puVar15 = puStack_118;
          puVar13 = puStack_150;
          puStack_118 = puVar11;
          cVar1 = *(char *)((longlong)puVar11 + 0x19);
        }
        if (puVar15 == puVar13) {
code_r0x0001806de35f:
          puStack_138 = &uStack_e8;
          puStack_178 = (undefined1 *)
                        FUN_1806c2630(&puStack_150,0x18085cdcb,&puStack_138,auStack_168);
          FUN_1806c5550(&puStack_150,&puStack_108,puVar15,puStack_178 + 0x20);
          puVar15 = puStack_108;
        }
        else {
          plVar10 = puVar15 + 4;
          uVar19 = puVar15[6];
          if (0xf < (ulonglong)puVar15[7]) {
            plVar10 = (longlong *)*plVar10;
          }
          puVar8 = &uStack_e8;
          if (0xf < uVar20) {
            puVar8 = puVar21;
          }
          uVar20 = uVar19;
          if (uVar3 < uVar19) {
            uVar20 = uVar3;
          }
          if (uVar20 == 0) {
            uVar5 = 0;
          }
          else {
            uVar5 = func_0x00018074660a(puVar8,plVar10);
          }
          if (uVar5 == 0) {
            if (uVar3 < uVar19) {
              uVar5 = 0xffffffff;
            }
            else {
              uVar5 = (uint)(uVar3 != uVar19);
            }
          }
          if ((int)uVar5 < 0) goto code_r0x0001806de35f;
        }
        puVar15[8] = puStack_140;
        param_2 = lStack_130;
      }
      else {
        uVar7 = FUN_1805fb7b0(auStack_48,&UNK_180766840,
                              *(undefined8 *)(puStack_138 + *(longlong *)(lStack_130 + 0x30)));
        puVar8 = (undefined1 *)FUN_180583260(&uStack_88,uVar7,&UNK_180766820);
        puVar21 = (undefined1 *)CONCAT71(uStack_e7,uStack_e8);
        cVar1 = *(char *)((longlong)puStack_150[1] + 0x19);
        puVar13 = (undefined8 *)puStack_150[1];
        puVar15 = puStack_150;
        uVar20 = uStack_d8;
        while (puVar11 = puVar13, puStack_138 = puVar8, cVar1 == '\0') {
          plVar10 = puVar11 + 4;
          puVar8 = &uStack_e8;
          if (0xf < uStack_d0) {
            puVar8 = puVar21;
          }
          uVar3 = puVar11[6];
          if (0xf < (ulonglong)puVar11[7]) {
            plVar10 = (longlong *)*plVar10;
          }
          uVar19 = uVar20;
          if (uVar3 < uVar20) {
            uVar19 = uVar3;
          }
          if (uVar19 == 0) {
            uVar5 = 0;
          }
          else {
            uVar5 = func_0x00018074660a(plVar10,puVar8);
            uVar20 = uStack_d8;
          }
          if (uVar5 == 0) {
            if (uVar3 < uVar20) {
              uVar5 = 0xffffffff;
            }
            else {
              uVar5 = (uint)(uVar3 != uVar20);
            }
          }
          if ((int)uVar5 < 0) {
            puVar13 = (undefined8 *)puVar11[2];
            puVar11 = puVar15;
          }
          else {
            puVar13 = (undefined8 *)*puVar11;
          }
          puVar21 = (undefined1 *)CONCAT71(uStack_e7,uStack_e8);
          cVar1 = *(char *)((longlong)puVar13 + 0x19);
          puVar8 = puStack_138;
          puVar15 = puVar11;
        }
        if (puVar15 == puStack_150) {
code_r0x0001806de10e:
          puStack_138 = &uStack_e8;
          puStack_178 = (undefined1 *)
                        FUN_1806c2630(&puStack_150,0x18085cdcb,&puStack_138,auStack_168);
          FUN_1806c5550(&puStack_150,&puStack_100,puVar15,puStack_178 + 0x20);
          puVar15 = puStack_100;
        }
        else {
          plVar10 = puVar15 + 4;
          uVar3 = puVar15[6];
          if (0xf < (ulonglong)puVar15[7]) {
            plVar10 = (longlong *)*plVar10;
          }
          puVar9 = &uStack_e8;
          if (0xf < uStack_d0) {
            puVar9 = puVar21;
          }
          uVar19 = uVar3;
          if (uVar20 < uVar3) {
            uVar19 = uVar20;
          }
          if (uVar19 == 0) {
            uVar5 = 0;
          }
          else {
            uVar5 = func_0x00018074660a(puVar9,plVar10);
            uVar20 = uStack_d8;
          }
          if (uVar5 == 0) {
            if (uVar20 < uVar3) {
              uVar5 = 0xffffffff;
            }
            else {
              uVar5 = (uint)(uVar20 != uVar3);
            }
          }
          if ((int)uVar5 < 0) goto code_r0x0001806de10e;
        }
        uVar7 = FUN_1806c0350(&uStack_a8,puVar8,*(undefined8 *)puVar15[8]);
        uVar7 = FUN_180583260(&uStack_c8,uVar7,&UNK_180766810);
        puStack_178 = (undefined1 *)FUN_180583260(&uStack_68,uVar7,&UNK_1807667f8);
        param_2 = lStack_130;
        FUN_1806c8710(uStack_128,*(undefined8 *)(lStack_130 + 8),lStack_160,9);
        if (0xf < uStack_50) {
          func_0x000180745cac(CONCAT71(uStack_67,uStack_68));
        }
        uStack_50 = 0xf;
        uStack_58 = 0;
        uStack_68 = 0;
        if (0xf < uStack_b0) {
          func_0x000180745cac(CONCAT71(uStack_c7,uStack_c8));
        }
        uStack_b0 = 0xf;
        uStack_b8 = 0;
        uStack_c8 = 0;
        if (0xf < uStack_90) {
          func_0x000180745cac(CONCAT71(uStack_a7,uStack_a8));
        }
        uStack_90 = 0xf;
        uStack_98 = 0;
        uStack_a8 = 0;
        if (0xf < uStack_70) {
          func_0x000180745cac(CONCAT71(uStack_87,uStack_88));
        }
        uStack_70 = 0xf;
        uStack_78 = 0;
        uStack_88 = 0;
        if (0xf < uStack_30) {
          func_0x000180745cac(auStack_48[0]);
        }
      }
      if (0xf < uStack_d0) {
        func_0x000180745cac(CONCAT71(uStack_e7,uStack_e8));
      }
      iStack_158 = iStack_158 + 1;
      lStack_120 = lStack_120 + 1;
    } while (iStack_158 < *(int *)(param_2 + 0x2c));
  }
  cVar1 = *(char *)((longlong)puStack_150[1] + 0x19);
  plVar10 = (longlong *)puStack_150[1];
  while (cVar1 == '\0') {
    FUN_1806df680(&puStack_150,plVar10[2]);
    plVar4 = (longlong *)*plVar10;
    if (0xf < (ulonglong)plVar10[7]) {
      func_0x000180745cac(plVar10[4]);
    }
    plVar10[7] = 0xf;
    plVar10[6] = 0;
    *(undefined1 *)(plVar10 + 4) = 0;
    func_0x000180745cac(plVar10);
    plVar10 = plVar4;
    cVar1 = *(char *)((longlong)plVar4 + 0x19);
  }
  puStack_150[1] = puStack_150;
  *puStack_150 = puStack_150;
  puStack_150[2] = puStack_150;
  uStack_148 = 0;
  func_0x000180745cac(puStack_150);
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_198);
  return;
}

