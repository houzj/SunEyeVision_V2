
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806cbdb0(longlong *param_1,longlong param_2)

{
  char cVar1;
  longlong lVar2;
  longlong lVar3;
  char cVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  longlong lVar7;
  longlong lVar8;
  ulonglong uVar9;
  char *pcVar10;
  undefined8 *puVar11;
  ulonglong uVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  undefined8 **ppuVar15;
  longlong *plVar16;
  longlong *plVar17;
  ulonglong uVar18;
  int iVar19;
  ulonglong uVar20;
  char *pcVar21;
  uint uVar22;
  int iVar23;
  undefined4 uVar24;
  undefined1 auStack_178 [32];
  undefined *puStack_158;
  int aiStack_148 [2];
  undefined8 *puStack_140;
  longlong *plStack_138;
  longlong lStack_130;
  longlong *plStack_128;
  longlong lStack_120;
  ulonglong uStack_118;
  undefined8 *puStack_110;
  undefined8 uStack_108;
  undefined8 *puStack_100;
  undefined8 uStack_f8;
  longlong lStack_f0;
  undefined8 *puStack_e8;
  undefined8 *puStack_e0;
  undefined8 *puStack_d8;
  longlong lStack_d0;
  longlong lStack_c8;
  undefined8 *puStack_c0;
  undefined8 uStack_b8;
  undefined1 uStack_a8;
  undefined7 uStack_a7;
  undefined8 uStack_98;
  ulonglong auStack_90 [5];
  undefined1 uStack_68;
  undefined7 uStack_67;
  char cStack_60;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_b8 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_178;
  iVar23 = 0;
  uVar22 = 0;
  aiStack_148[0] = 0;
  lStack_130 = param_2;
  plStack_128 = param_1;
  FUN_1806c8610(param_1[1]);
  puVar5 = (undefined8 *)FUN_1806ca010(param_1[1],0xa8);
  param_1[0xb] = (longlong)puVar5;
  *(undefined1 *)(puVar5 + 0x10) = 0;
  puStack_140 = puVar5;
  if ((*(uint *)(param_2 + 0x10) >> 10 & 1) == 0) {
    uVar6 = FUN_180718b60();
    puVar5[0x14] = uVar6;
  }
  else {
    uVar6 = FUN_1806c0e10(param_1[1],0);
    lVar7 = *(longlong *)(param_2 + 200);
    if (lVar7 == 0) {
      lVar7 = *(longlong *)(lRam000000018085cf50 + 200);
    }
    FUN_18070aee0(uVar6,lVar7);
    puVar5[0x14] = uVar6;
  }
  lVar7 = FUN_1806ca0e0(param_1[1]);
  param_1[0xc] = lVar7;
  *(longlong *)(param_1[0xb] + 0x98) = lVar7;
  if ((*(byte *)(param_2 + 0x10) & 1) == 0) {
    uStack_50 = 0xf;
    uStack_58 = 0;
    uStack_68 = 0;
    FUN_180577de0(&uStack_68,&UNK_1807c90ad,0);
    auStack_90[0] = 0xf;
    uStack_98 = 0;
    uStack_a8 = 0;
    FUN_180577de0(&uStack_a8,&UNK_180765d30,0x28);
    puStack_158 = &uStack_a8;
    FUN_1806c8710(param_1,&uStack_68,param_2,9);
    if (0xf < auStack_90[0]) {
      func_0x000180745cac(CONCAT71(uStack_a7,uStack_a8));
    }
    if (0xf < uStack_50) {
      func_0x000180745cac(CONCAT71(uStack_67,uStack_68));
    }
  }
  plVar16 = *(longlong **)(param_2 + 0xd0);
  if (plVar16[2] == 0) {
code_r0x0001806cc047:
    *(undefined4 *)(param_1[0xb] + 0x7c) = 2;
  }
  else {
    uVar12 = plVar16[2];
    plVar17 = plVar16;
    if (0xf < (ulonglong)plVar16[3]) {
      plVar17 = (longlong *)*plVar16;
    }
    uVar18 = 6;
    if (uVar12 < 6) {
      uVar18 = uVar12;
    }
    if (uVar18 != 0) {
      uVar22 = func_0x00018074660a(plVar17,&UNK_1807655e0);
    }
    if (uVar22 == 0) {
      if (uVar12 < 6) {
        uVar22 = 0xffffffff;
      }
      else {
        uVar22 = (uint)(uVar12 != 6);
      }
    }
    if (uVar22 == 0) goto code_r0x0001806cc047;
    if (0xf < (ulonglong)plVar16[3]) {
      plVar16 = (longlong *)*plVar16;
    }
    uVar18 = 6;
    if (uVar12 < 6) {
      uVar18 = uVar12;
    }
    if (uVar18 == 0) {
      uVar22 = 0;
    }
    else {
      uVar22 = func_0x00018074660a(plVar16,&UNK_1807655e8,uVar18);
    }
    if (uVar22 == 0) {
      if (uVar12 < 6) {
        uVar22 = 0xffffffff;
      }
      else {
        uVar22 = (uint)(uVar12 != 6);
      }
    }
    if (uVar22 == 0) {
      *(undefined4 *)(param_1[0xb] + 0x7c) = 3;
    }
    else {
      *(undefined4 *)(param_1[0xb] + 0x7c) = 0;
      puStack_158 = (undefined *)
                    FUN_1805fb7b0(&uStack_a8,&UNK_180765d60,*(undefined8 *)(param_2 + 0xd0));
      FUN_1806c8710(param_1,*(undefined8 *)(param_2 + 0x18),param_2,9);
      if (0xf < auStack_90[0]) {
        func_0x000180745cac(CONCAT71(uStack_a7,uStack_a8));
      }
    }
  }
  uVar6 = FUN_1806ca240(param_1[1],*(undefined8 *)(param_2 + 0x18));
  puVar5 = puStack_140;
  *puStack_140 = uVar6;
  if ((*(uint *)(param_2 + 0x10) >> 1 & 1) == 0) {
    auStack_90[0] = 0xf;
    uStack_98 = 0;
    uStack_a8 = 0;
    FUN_180577de0(&uStack_a8,&UNK_1807c90ad,0);
    uVar6 = FUN_1806ca240(param_1[1],&uStack_a8);
    puVar5[1] = uVar6;
    if (0xf < auStack_90[0]) {
      func_0x000180745cac(CONCAT71(uStack_a7,uStack_a8));
    }
  }
  else {
    uVar6 = FUN_1806ca240(param_1[1],*(undefined8 *)(param_2 + 0x20));
    puVar5[1] = uVar6;
  }
  puVar5[2] = *param_1;
  cVar4 = FUN_1806c8ae0(param_1[1],puVar5);
  if (cVar4 == '\0') {
    puStack_158 = &UNK_180765d78;
    FUN_1806c8860(param_1,*(undefined8 *)(param_2 + 0x18),param_2,9);
    FUN_1806da4b0(param_1[1]);
    goto code_r0x0001806ccbf1;
  }
  if (*(longlong *)(puVar5[1] + 0x10) != 0) {
    FUN_1806c9170(param_1,puVar5[1],param_2,puVar5);
  }
  puStack_100 = (undefined8 *)0x0;
  uStack_f8 = 0;
  puStack_100 = (undefined8 *)FUN_1806de8e0(&puStack_100);
  *(undefined4 *)(puVar5 + 3) = *(undefined4 *)(param_2 + 0x30);
  uVar6 = FUN_1806ca010(param_1[1],*(int *)(param_2 + 0x30) * 8);
  puVar5[4] = uVar6;
  plStack_138 = param_1 + 0xf;
  FUN_180727ad0(plStack_138);
  puStack_110 = (undefined8 *)0x0;
  uStack_108 = 0;
  puStack_110 = (undefined8 *)FUN_180596d80(&puStack_110);
  lStack_f0 = 8;
  if (0 < *(int *)(param_2 + 0x50)) {
    lVar7 = 8;
    do {
      aiStack_148[0] = *(int *)(lVar7 + *(longlong *)(param_2 + 0x58));
      puStack_158 = (undefined *)CONCAT71(puStack_158._1_7_,uRam000000018085cdcc);
      FUN_1805b34b0(&puStack_110,&uStack_68,0,aiStack_148);
      iVar23 = iVar23 + 1;
      lVar7 = lVar7 + 4;
      puVar5 = puStack_140;
    } while (iVar23 < *(int *)(param_2 + 0x50));
  }
  aiStack_148[0] = 0;
  if (0 < *(int *)(param_2 + 0x30)) {
    lStack_120 = 0;
code_r0x0001806cc220:
    lVar7 = lStack_120;
    iVar23 = aiStack_148[0];
    uVar12 = 0;
    puStack_158 = (undefined *)CONCAT71(puStack_158._1_7_,uRam000000018085cdcc);
    FUN_1806c6050(&puStack_100,&uStack_68,0,
                  *(undefined8 *)(*(longlong *)(param_2 + 0x38) + 8 + lStack_120));
    if (cStack_60 == '\0') {
      FUN_1806c9c40(param_1,param_2,iVar23);
    }
    pcVar21 = *(char **)(*(longlong *)(param_2 + 0x38) + 8 + lVar7);
    lVar7 = param_1[1];
    if (0xf < *(ulonglong *)(pcVar21 + 0x18)) {
      pcVar21 = *(char **)pcVar21;
    }
    uVar18 = 0xcbf29ce484222325;
    lVar8 = -1;
    do {
      lVar8 = lVar8 + 1;
    } while (pcVar21[lVar8] != '\0');
    uVar20 = uVar12;
    if (lVar8 != 0) {
      do {
        uVar18 = (uVar18 ^ (byte)pcVar21[uVar20]) * 0x100000001b3;
        uVar20 = uVar20 + 1;
        uVar9 = 0xffffffffffffffff;
        do {
          uVar9 = uVar9 + 1;
        } while (pcVar21[uVar9] != '\0');
      } while (uVar20 < uVar9);
    }
    uStack_118 = ldiv(((uint)uVar18 ^ (uint)(uVar18 >> 0x20)) & 0x7fffffff,0x1f31d);
    lVar3 = lStack_120;
    lVar8 = lStack_130;
    iVar19 = (int)(uStack_118 >> 0x20) * 0x41a7 + (int)uStack_118 * -0xb14;
    if (iVar19 < 0) {
      iVar19 = iVar19 + 0x7fffffff;
    }
    uVar18 = (longlong)iVar19 & *(ulonglong *)(lVar7 + 0x1a0);
    if (*(ulonglong *)(lVar7 + 0x1a8) <= uVar18) {
      uVar18 = uVar18 + (-1 - (*(ulonglong *)(lVar7 + 0x1a0) >> 1));
    }
    lVar2 = *(longlong *)(lVar7 + 0x188);
    puVar5 = *(undefined8 **)(lVar2 + uVar18 * 0x10);
    puVar13 = *(undefined8 **)(lVar7 + 0x178);
    do {
      puVar14 = puVar13;
      if (*(undefined8 **)(lVar2 + uVar18 * 0x10) != puVar13) {
        puVar14 = (undefined8 *)**(undefined8 **)(lVar2 + uVar18 * 0x10 + 8);
      }
      puVar11 = puVar13;
      if (puVar5 == puVar14) goto code_r0x0001806cc3b4;
      pcVar10 = (char *)puVar5[2];
      lVar7 = (longlong)pcVar21 - (longlong)pcVar10;
      do {
        cVar4 = *pcVar10;
        cVar1 = pcVar10[lVar7];
        if (cVar4 != cVar1) break;
        pcVar10 = pcVar10 + 1;
      } while (cVar1 != '\0');
      if (cVar4 == cVar1) goto code_r0x0001806cc371;
      puVar5 = (undefined8 *)*puVar5;
    } while( true );
  }
code_r0x0001806cc5a4:
  uVar12 = 0;
  uVar24 = 0;
  uVar6 = FUN_1806ca010(param_1[1],*(int *)(param_2 + 0x40) * 4);
  puVar5[6] = uVar6;
  if (0 < *(int *)(param_2 + 0x40)) {
    lVar7 = 8;
    uVar18 = uVar12;
    uVar20 = uVar12;
    do {
      iVar23 = *(int *)(lVar7 + *(longlong *)(param_2 + 0x48));
      if ((iVar23 < 0) || (*(int *)(param_2 + 0x30) <= iVar23)) {
        uVar6 = *(undefined8 *)(param_2 + 0x18);
        auStack_90[0] = 0xf;
        uStack_98 = 0;
        uStack_a8 = 0;
        FUN_180577de0(&uStack_a8,&UNK_180765da8,0x20);
        puStack_158 = &uStack_a8;
        FUN_1806c8710(param_1,uVar6,param_2,9);
        puVar5 = puStack_140;
        if (0xf < auStack_90[0]) {
          func_0x000180745cac(CONCAT71(uStack_a7,uStack_a8));
          puVar5 = puStack_140;
        }
      }
      else {
        *(int *)(uVar18 + puVar5[6]) = iVar23;
        uVar20 = (ulonglong)((int)uVar20 + 1);
        uVar18 = uVar18 + 4;
        plStack_138 = *(longlong **)(puVar5[4] + (longlong)iVar23 * 8);
        FUN_1806e31f0(param_1 + 0xf,&plStack_138);
      }
      uVar24 = (undefined4)uVar20;
      uVar22 = (int)uVar12 + 1;
      uVar12 = (ulonglong)uVar22;
      lVar7 = lVar7 + 4;
    } while ((int)uVar22 < *(int *)(param_2 + 0x40));
  }
  puVar5 = puStack_140;
  uVar12 = 0;
  *(undefined4 *)(puStack_140 + 5) = uVar24;
  cVar4 = *(char *)((longlong)*(longlong **)(param_1[0xd] + 8) + 0x19);
  plVar16 = *(longlong **)(param_1[0xd] + 8);
  plVar17 = plStack_128;
  while (plStack_128 = plVar17, cVar4 == '\0') {
    FUN_1807275d0(param_1 + 0xd,plVar16[2]);
    plVar17 = (longlong *)*plVar16;
    func_0x000180745cac(plVar16);
    cVar4 = *(char *)((longlong)plVar17 + 0x19);
    plVar16 = plVar17;
    plVar17 = plStack_128;
  }
  *(longlong *)(param_1[0xd] + 8) = param_1[0xd];
  *(longlong *)param_1[0xd] = param_1[0xd];
  *(longlong *)(param_1[0xd] + 0x10) = param_1[0xd];
  param_1[0xe] = 0;
  uVar18 = uVar12;
  if (0 < *(int *)(puVar5 + 3)) {
    do {
      plVar16 = *(longlong **)(uVar12 + puVar5[4]);
      plStack_138 = plVar16;
      if (plVar16 != (longlong *)0x0) {
        puStack_158 = (undefined *)CONCAT71(puStack_158._1_7_,uRam000000018085cdcc);
        FUN_1806c5d50(param_1 + 0xd,&uStack_68,0,&plStack_138);
        if (cStack_60 != '\0') {
          lVar7 = 0;
          for (iVar23 = 0; puVar5 = puStack_140, iVar23 < (int)plVar16[5]; iVar23 = iVar23 + 1) {
            FUN_1806d9f00(plVar17,*(undefined8 *)
                                   (plVar16[4] + (longlong)*(int *)(plVar16[6] + lVar7) * 8));
            lVar7 = lVar7 + 4;
          }
        }
      }
      uVar22 = (int)uVar18 + 1;
      uVar12 = uVar12 + 8;
      param_2 = lStack_130;
      uVar18 = (ulonglong)uVar22;
    } while ((int)uVar22 < *(int *)(puVar5 + 3));
  }
  plVar16 = plStack_128;
  iVar23 = 0;
  iVar19 = 0;
  uVar6 = FUN_1806ca010(plStack_128[1],*(int *)(param_2 + 0x50) * 4);
  puVar13 = puStack_140;
  puVar5[8] = uVar6;
  uVar18 = 0;
  uVar12 = uVar18;
  if (0 < *(int *)(param_2 + 0x50)) {
    do {
      iVar19 = *(int *)(lStack_f0 + *(longlong *)(param_2 + 0x58));
      if ((iVar19 < 0) || (*(int *)(param_2 + 0x30) <= iVar19)) {
        uVar6 = *(undefined8 *)(param_2 + 0x18);
        auStack_90[0] = 0xf;
        uStack_98 = 0;
        uStack_a8 = 0;
        FUN_180577de0(&uStack_a8,&UNK_180765dd0,0x1e);
        puStack_158 = &uStack_a8;
        FUN_1806c8710(plVar16,uVar6,param_2,9);
        iVar19 = iVar23;
        if (0xf < auStack_90[0]) {
          func_0x000180745cac(CONCAT71(uStack_a7,uStack_a8));
        }
      }
      else {
        *(int *)(uVar18 + puVar13[8]) = iVar19;
        uVar18 = uVar18 + 4;
        iVar19 = iVar23 + 1;
      }
      uVar22 = (int)uVar12 + 1;
      lStack_f0 = lStack_f0 + 4;
      puVar5 = puStack_140;
      uVar12 = (ulonglong)uVar22;
      iVar23 = iVar19;
    } while ((int)uVar22 < *(int *)(param_2 + 0x50));
  }
  uVar20 = 0;
  *(int *)(puVar5 + 7) = iVar19;
  *(undefined4 *)(puVar5 + 9) = *(undefined4 *)(param_2 + 0x68);
  uVar6 = FUN_1806ca010(plVar16[1],*(int *)(param_2 + 0x68) * 0xa8);
  puVar5[10] = uVar6;
  uVar12 = uVar20;
  uVar18 = uVar20;
  if (0 < *(int *)(param_2 + 0x68)) {
    do {
      FUN_1806ccce0(plVar16,*(undefined8 *)(uVar18 + 8 + *(longlong *)(param_2 + 0x70)),0,
                    (longlong)(int)uVar12 * 0xa8 + puVar5[10]);
      uVar22 = (int)uVar12 + 1;
      uVar12 = (ulonglong)uVar22;
      uVar18 = uVar18 + 8;
    } while ((int)uVar22 < *(int *)(param_2 + 0x68));
  }
  *(undefined4 *)(puVar5 + 0xb) = *(undefined4 *)(param_2 + 0x80);
  uVar6 = FUN_1806ca010(plVar16[1],*(int *)(param_2 + 0x80) * 0x38);
  puVar5[0xc] = uVar6;
  uVar12 = uVar20;
  uVar18 = uVar20;
  if (0 < *(int *)(param_2 + 0x80)) {
    do {
      FUN_1806ca400(plVar16,*(undefined8 *)(uVar18 + 8 + *(longlong *)(param_2 + 0x88)),0,
                    (longlong)(int)uVar12 * 0x38 + puVar5[0xc]);
      uVar22 = (int)uVar12 + 1;
      uVar12 = (ulonglong)uVar22;
      uVar18 = uVar18 + 8;
    } while ((int)uVar22 < *(int *)(param_2 + 0x80));
  }
  *(undefined4 *)(puVar5 + 0xd) = *(undefined4 *)(param_2 + 0x98);
  uVar6 = FUN_1806ca010(plVar16[1],*(int *)(param_2 + 0x98) * 0x30);
  puVar5[0xe] = uVar6;
  uVar12 = uVar20;
  uVar18 = uVar20;
  if (0 < *(int *)(param_2 + 0x98)) {
    do {
      FUN_1806ce6a0(plVar16,*(undefined8 *)(uVar18 + 8 + *(longlong *)(param_2 + 0xa0)),0,
                    (longlong)(int)uVar12 * 0x30 + puVar5[0xe]);
      uVar22 = (int)uVar12 + 1;
      uVar12 = (ulonglong)uVar22;
      uVar18 = uVar18 + 8;
    } while ((int)uVar22 < *(int *)(param_2 + 0x98));
  }
  *(undefined4 *)(puVar5 + 0xf) = *(undefined4 *)(param_2 + 0xb0);
  uVar6 = FUN_1806ca010(plVar16[1],*(int *)(param_2 + 0xb0) * 0x90);
  puVar5[0x11] = uVar6;
  uVar12 = uVar20;
  uVar18 = uVar20;
  if (0 < *(int *)(param_2 + 0xb0)) {
    do {
      puStack_158 = (undefined *)CONCAT71(puStack_158._1_7_,1);
      FUN_1806caa30(plVar16,*(undefined8 *)(uVar18 + 8 + *(longlong *)(param_2 + 0xb8)),0,
                    (longlong)(int)uVar12 * 0x90 + puVar5[0x11]);
      uVar22 = (int)uVar12 + 1;
      uVar12 = (ulonglong)uVar22;
      uVar18 = uVar18 + 8;
    } while ((int)uVar22 < *(int *)(param_2 + 0xb0));
  }
  if ((*(uint *)(param_2 + 0x10) >> 9 & 1) == 0) {
    puVar5[0x12] = 0;
  }
  else {
    lVar7 = *(longlong *)(param_2 + 0xc0);
    if (lVar7 == 0) {
      lVar7 = *(longlong *)(lRam000000018085cf50 + 0xc0);
    }
    FUN_1806ca1c0(plVar16,lVar7,puVar5);
  }
  FUN_1806d0750(plVar16,puVar5,param_2);
  if ((char)plVar16[6] == '\0') {
    FUN_1806c73f0(&uStack_a8,plVar16);
    lVar7 = plVar16[3];
    if (lVar7 != plVar16[4]) {
      do {
        FUN_1806d77e0(&uStack_a8,lVar7);
        lVar7 = lVar7 + 0x50;
      } while (lVar7 != plVar16[4]);
    }
    __Orphan_all__Container_base0_std__QEAAXXZ(plVar16 + 3);
    FUN_1806df4a0(plVar16 + 3,plVar16[3],plVar16[4]);
    plVar16[4] = plVar16[3];
    FUN_18071ae40(auStack_90);
    if (((char)plVar16[6] != '\0') ||
       (FUN_1806dce70(plVar16,puVar5,param_2), (char)plVar16[6] != '\0')) goto code_r0x0001806ccad0;
  }
  else {
code_r0x0001806ccad0:
    uVar12 = uVar20;
    if (0 < *(int *)(param_2 + 0x68)) {
      do {
        FUN_1806d43e0(plVar16,(longlong)(int)uVar20 * 0xa8 + puVar5[10],
                      *(undefined8 *)(uVar12 + 8 + *(longlong *)(param_2 + 0x70)));
        uVar22 = (int)uVar20 + 1;
        uVar20 = (ulonglong)uVar22;
        uVar12 = uVar12 + 8;
      } while ((int)uVar22 < *(int *)(param_2 + 0x68));
    }
  }
  if (plVar16[0x10] != 0) {
    FUN_1806d8d50(plVar16,param_2,puVar5);
  }
  if ((char)plVar16[6] == '\0') {
    lVar7 = plVar16[1];
    *(longlong *)(lVar7 + 0x1d0) = *(longlong *)(lVar7 + 0x1d0) + -0x1c;
    if (*(longlong *)(lVar7 + 0x1c8) == *(longlong *)(lVar7 + 0x1d0)) {
      __Orphan_all__Container_base0_std__QEAAXXZ(lVar7 + 0x1e0);
      *(undefined8 *)(lVar7 + 0x1e8) = *(undefined8 *)(lVar7 + 0x1e0);
      __Orphan_all__Container_base0_std__QEAAXXZ(lVar7 + 0x1f8);
      *(undefined8 *)(lVar7 + 0x200) = *(undefined8 *)(lVar7 + 0x1f8);
      __Orphan_all__Container_base0_std__QEAAXXZ(lVar7 + 0x210);
      *(undefined8 *)(lVar7 + 0x218) = *(undefined8 *)(lVar7 + 0x210);
    }
  }
  else {
    FUN_1806da4b0(plVar16[1]);
  }
  FUN_180596730(&puStack_110,&plStack_138,*puStack_110,puStack_110);
  func_0x000180745cac(puStack_110);
  FUN_1806e30f0(&puStack_100,&plStack_138,*puStack_100,puStack_100);
  func_0x000180745cac(puStack_100);
code_r0x0001806ccbf1:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_178);
  return;
code_r0x0001806cc371:
  lVar7 = puVar5[2] - (longlong)pcVar21;
  do {
    cVar4 = *pcVar21;
    cVar1 = pcVar21[lVar7];
    if (cVar4 != cVar1) break;
    pcVar21 = pcVar21 + 1;
  } while (cVar1 != '\0');
  if (cVar4 == cVar1) {
    puStack_e0 = puVar5;
    ppuVar15 = &puStack_e0;
  }
  else {
    puStack_c0 = puVar13;
    ppuVar15 = &puStack_c0;
  }
  puVar11 = *ppuVar15;
code_r0x0001806cc3b4:
  if (((puVar11 == puVar13) || (uVar12 = puVar11[3], uStack_118 = uVar12, uVar12 == 0)) &&
     ((*(longlong *)(*param_1 + 0x18) == 0 ||
      (uVar12 = FUN_1806d5c30(*(longlong *)(*param_1 + 0x18),
                              *(undefined8 *)(*(longlong *)(lStack_130 + 0x38) + 8 + lStack_120)),
      uStack_118 = uVar12, uVar12 == 0)))) {
    if (*(char *)(*param_1 + 0x29) == '\0') {
      if (*(char *)(*param_1 + 0x2a) == '\0') {
        puVar13 = puStack_110;
        puVar5 = (undefined8 *)puStack_110[1];
        if (*(char *)((longlong)puStack_110[1] + 0x19) == '\0') {
          do {
            puVar14 = puVar5;
            if (*(int *)((longlong)puVar14 + 0x1c) < iVar23) {
              puVar5 = (undefined8 *)puVar14[2];
              puVar14 = puVar13;
            }
            else {
              puVar5 = (undefined8 *)*puVar14;
            }
            puVar13 = puVar14;
          } while (*(char *)((longlong)puVar5 + 0x19) == '\0');
          if ((puVar14 == puStack_110) || (iVar23 < *(int *)((longlong)puVar14 + 0x1c)))
          goto code_r0x0001806cc453;
          puStack_e8 = puVar14;
          ppuVar15 = &puStack_e8;
        }
        else {
code_r0x0001806cc453:
          puStack_d8 = puStack_110;
          ppuVar15 = &puStack_d8;
        }
        if (*ppuVar15 != puStack_110) goto code_r0x0001806cc473;
      }
      FUN_1806c8bf0(param_1,lVar8);
    }
    else {
code_r0x0001806cc473:
      uVar12 = FUN_1806d9dd0(param_1,*(undefined8 *)(*(longlong *)(lVar8 + 0x38) + 8 + lVar3));
    }
    goto code_r0x0001806cc56e;
  }
  lVar7 = *param_1;
  uStack_118 = uVar12;
  if (*(char *)(lVar7 + 0x28) == '\0') goto code_r0x0001806cc56e;
  lVar3 = *(longlong *)(lVar7 + 0x30);
  plVar16 = *(longlong **)(lVar8 + 0x18);
  lVar8 = FUN_1806e15a0(lVar7 + 0x30,plVar16);
  lVar7 = *(longlong *)(lVar7 + 0x30);
  if (lVar8 == lVar7) {
code_r0x0001806cc526:
    lStack_c8 = lVar7;
    plVar16 = &lStack_c8;
  }
  else {
    plVar17 = (longlong *)(lVar8 + 0x20);
    uVar18 = *(ulonglong *)(lVar8 + 0x30);
    if (0xf < *(ulonglong *)(lVar8 + 0x38)) {
      plVar17 = (longlong *)*plVar17;
    }
    uVar20 = plVar16[2];
    if (0xf < (ulonglong)plVar16[3]) {
      plVar16 = (longlong *)*plVar16;
    }
    uVar9 = uVar18;
    if (uVar20 < uVar18) {
      uVar9 = uVar20;
    }
    if (uVar9 == 0) {
      uVar22 = 0;
    }
    else {
      uVar22 = func_0x00018074660a(plVar16,plVar17);
    }
    if (uVar22 == 0) {
      if (uVar20 < uVar18) {
        uVar22 = 0xffffffff;
      }
      else {
        uVar22 = (uint)(uVar20 != uVar18);
      }
    }
    if ((int)uVar22 < 0) goto code_r0x0001806cc526;
    lStack_d0 = lVar8;
    plVar16 = &lStack_d0;
  }
  param_1 = plStack_128;
  iVar23 = aiStack_148[0];
  if ((*plVar16 != lVar3) && (*(int *)(uVar12 + 0x28) == 0)) {
    puStack_158 = (undefined *)CONCAT71(puStack_158._1_7_,uRam000000018085cdcc);
    FUN_1806c5d50(plStack_138,&uStack_a8,0,&uStack_118);
    param_1 = plStack_128;
    iVar23 = aiStack_148[0];
  }
code_r0x0001806cc56e:
  *(ulonglong *)(lStack_120 + puStack_140[4]) = uVar12;
  aiStack_148[0] = iVar23 + 1;
  lStack_120 = lStack_120 + 8;
  puVar5 = puStack_140;
  param_2 = lStack_130;
  if (*(int *)(lStack_130 + 0x30) <= aiStack_148[0]) goto code_r0x0001806cc5a4;
  goto code_r0x0001806cc220;
}

