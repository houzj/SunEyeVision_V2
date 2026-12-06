
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806ccce0(longlong param_1,longlong param_2,longlong param_3,undefined8 *param_4)

{
  longlong lVar1;
  ulonglong *puVar2;
  longlong *plVar3;
  bool bVar4;
  longlong lVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  ulonglong uVar8;
  uint uVar9;
  int iVar10;
  ulonglong uVar11;
  ulonglong uVar12;
  longlong lVar13;
  longlong lVar14;
  ulonglong uVar15;
  int iVar16;
  undefined1 auStack_368 [32];
  longlong **pplStack_348;
  ulonglong *puStack_340;
  ulonglong *puStack_338;
  ulonglong *puStack_330;
  longlong *plStack_328;
  longlong *plStack_320;
  ulonglong *puStack_318;
  ulonglong *puStack_310;
  uint uStack_308;
  longlong lStack_300;
  int iStack_2f8;
  undefined8 *puStack_2f0;
  longlong lStack_2e8;
  ulonglong uStack_2e0;
  longlong lStack_2d8;
  ulonglong uStack_2d0;
  ulonglong auStack_2c8 [7];
  undefined4 uStack_290;
  undefined8 uStack_288;
  ulonglong uStack_278;
  undefined8 uStack_270;
  undefined8 uStack_268;
  ulonglong uStack_260;
  ulonglong uStack_248;
  undefined4 uStack_240;
  undefined1 auStack_23c [36];
  longlong *plStack_218;
  undefined4 uStack_210;
  undefined1 auStack_20c [36];
  longlong lStack_1e8;
  undefined4 uStack_1e0;
  undefined1 auStack_1dc [36];
  ulonglong uStack_1b8;
  undefined4 uStack_1b0;
  undefined1 auStack_1ac [12];
  ulonglong uStack_1a0;
  ulonglong uStack_188;
  undefined4 uStack_180;
  ulonglong uStack_158;
  undefined4 uStack_150;
  ulonglong uStack_128;
  undefined4 uStack_120;
  longlong lStack_f8;
  undefined4 uStack_f0;
  ulonglong uStack_c8;
  undefined4 uStack_c0;
  ulonglong uStack_98;
  undefined4 uStack_90;
  ulonglong uStack_68;
  undefined4 uStack_60;
  ulonglong uStack_38;
  
  uStack_288 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_368;
  uVar12 = 0;
  iStack_2f8 = 0;
  if (param_3 == 0) {
    uVar6 = *(undefined8 *)(*(longlong *)(param_1 + 0x58) + 8);
  }
  else {
    uVar6 = *(undefined8 *)(param_3 + 8);
  }
  lStack_300 = param_2;
  puStack_2f0 = param_4;
  lStack_2e8 = param_1;
  lStack_2d8 = param_3;
  lVar5 = FUN_1806ca240(*(undefined8 *)(param_1 + 8),uVar6);
  if (*(longlong *)(lVar5 + 0x10) != 0) {
    FUN_180581f70(lVar5,1,0x2e);
  }
  FUN_180581d00(lVar5,*(undefined8 *)(lStack_300 + 0x18),0,0xffffffffffffffff);
  FUN_1806de590(lStack_2e8,*(undefined8 *)(lStack_300 + 0x18),lVar5,lStack_300);
  uVar6 = FUN_1806ca240(*(undefined8 *)(lStack_2e8 + 8),*(undefined8 *)(lStack_300 + 0x18));
  *param_4 = uVar6;
  param_4[1] = lVar5;
  param_4[2] = *(undefined8 *)(lStack_2e8 + 0x58);
  param_4[3] = lStack_2d8;
  *(undefined2 *)(param_4 + 5) = 0;
  *(undefined4 *)(param_4 + 7) = *(undefined4 *)(lStack_300 + 0xa0);
  uVar6 = FUN_1806ca010(*(undefined8 *)(lStack_2e8 + 8),*(int *)(lStack_300 + 0xa0) * 0x30);
  puVar7 = puStack_2f0;
  param_4[8] = uVar6;
  uVar8 = uVar12;
  if (0 < *(int *)(lStack_300 + 0xa0)) {
    do {
      FUN_1806ce4f0(lStack_2e8,*(undefined8 *)(*(longlong *)(lStack_300 + 0xa8) + 8 + uVar8),puVar7,
                    (longlong)(int)uVar12 * 0x30 + puVar7[8]);
      uVar9 = (int)uVar12 + 1;
      uVar12 = (ulonglong)uVar9;
      param_4 = puStack_2f0;
      uVar8 = uVar8 + 8;
    } while ((int)uVar9 < *(int *)(lStack_300 + 0xa0));
  }
  uVar8 = 0;
  *(undefined4 *)((longlong)param_4 + 0x2c) = *(undefined4 *)(lStack_300 + 0x28);
  uVar6 = FUN_1806ca010(*(undefined8 *)(lStack_2e8 + 8),*(int *)(lStack_300 + 0x28) * 0x90);
  puVar7 = puStack_2f0;
  param_4[6] = uVar6;
  uVar12 = uVar8;
  if (0 < *(int *)(lStack_300 + 0x28)) {
    do {
      pplStack_348 = (longlong **)((ulonglong)pplStack_348 & 0xffffffffffffff00);
      FUN_1806caa30(lStack_2e8,*(undefined8 *)(uVar12 + 8 + *(longlong *)(lStack_300 + 0x30)),puVar7
                    ,(longlong)(int)uVar8 * 0x90 + puVar7[6]);
      uVar9 = (int)uVar8 + 1;
      uVar8 = (ulonglong)uVar9;
      param_4 = puStack_2f0;
      uVar12 = uVar12 + 8;
    } while ((int)uVar9 < *(int *)(lStack_300 + 0x28));
  }
  lVar5 = 0;
  *(undefined4 *)(param_4 + 9) = *(undefined4 *)(lStack_300 + 0x58);
  uVar6 = FUN_1806ca010(*(undefined8 *)(lStack_2e8 + 8),*(int *)(lStack_300 + 0x58) * 0xa8);
  puVar7 = puStack_2f0;
  param_4[10] = uVar6;
  iVar10 = 0;
  if (0 < *(int *)(lStack_300 + 0x58)) {
    do {
      FUN_1806ccce0(lStack_2e8,*(undefined8 *)(*(longlong *)(lStack_300 + 0x60) + 8 + lVar5),puVar7,
                    (longlong)iVar10 * 0xa8 + puVar7[10]);
      iVar10 = iVar10 + 1;
      lVar5 = lVar5 + 8;
      param_4 = puStack_2f0;
    } while (iVar10 < *(int *)(lStack_300 + 0x58));
  }
  uVar8 = 0;
  *(undefined4 *)(param_4 + 0xb) = *(undefined4 *)(lStack_300 + 0x70);
  uVar6 = FUN_1806ca010(*(undefined8 *)(lStack_2e8 + 8),*(int *)(lStack_300 + 0x70) * 0x38);
  puVar7 = puStack_2f0;
  param_4[0xc] = uVar6;
  uVar12 = uVar8;
  if (0 < *(int *)(lStack_300 + 0x70)) {
    do {
      FUN_1806ca400(lStack_2e8,*(undefined8 *)(*(longlong *)(lStack_300 + 0x78) + 8 + uVar12),puVar7
                    ,(longlong)(int)uVar8 * 0x38 + puVar7[0xc]);
      uVar9 = (int)uVar8 + 1;
      uVar8 = (ulonglong)uVar9;
      param_4 = puStack_2f0;
      uVar12 = uVar12 + 8;
    } while ((int)uVar9 < *(int *)(lStack_300 + 0x70));
  }
  lVar5 = lStack_300;
  uVar11 = 0;
  *(undefined4 *)(param_4 + 0xd) = *(undefined4 *)(lStack_300 + 0x88);
  uVar6 = FUN_1806ca010(*(undefined8 *)(lStack_2e8 + 8),*(int *)(lStack_300 + 0x88) * 8);
  param_4[0xe] = uVar6;
  uStack_308 = 0;
  uVar12 = uVar11;
  uVar8 = uVar11;
  if (0 < *(int *)(lVar5 + 0x88)) {
    do {
      uStack_2e0 = *(ulonglong *)(*(longlong *)(lVar5 + 0x90) + 8 + uVar12);
      uStack_2d0 = puStack_2f0[0xe];
      iVar10 = *(int *)(uStack_2e0 + 0x18);
      *(int *)(uVar12 + uStack_2d0) = iVar10;
      *(undefined4 *)(uVar12 + 4 + uStack_2d0) = *(undefined4 *)(uStack_2e0 + 0x1c);
      uVar9 = (uint)uVar8;
      if (iVar10 < 1) {
        uVar6 = puStack_2f0[1];
        uStack_260 = 0xf;
        uStack_268 = 0;
        uStack_278 = uStack_278 & 0xffffffffffffff00;
        FUN_180577de0(&uStack_278,&UNK_180766228,0x2c);
        pplStack_348 = (longlong **)&uStack_278;
        FUN_1806c8710(lStack_2e8,uVar6,uStack_2e0,1);
        lVar5 = lStack_300;
        uVar9 = uStack_308;
        if (0xf < uStack_260) {
          func_0x000180745cac(uStack_278);
          lVar5 = lStack_300;
          uVar9 = uStack_308;
        }
      }
      if (*(int *)(uVar12 + 4 + uStack_2d0) <= *(int *)(uVar12 + uStack_2d0)) {
        uVar6 = puStack_2f0[1];
        uStack_260 = 0xf;
        uStack_268 = 0;
        uStack_278 = uStack_278 & 0xffffffffffffff00;
        FUN_180577de0(&uStack_278,&UNK_180766258,0x3d);
        pplStack_348 = (longlong **)&uStack_278;
        FUN_1806c8710(lStack_2e8,uVar6,uStack_2e0,1);
        lVar5 = lStack_300;
        uVar9 = uStack_308;
        if (0xf < uStack_260) {
          func_0x000180745cac(uStack_278);
          lVar5 = lStack_300;
          uVar9 = uStack_308;
        }
      }
      uStack_308 = uVar9 + 1;
      param_4 = puStack_2f0;
      uVar12 = uVar12 + 8;
      uVar8 = (ulonglong)uStack_308;
    } while ((int)uStack_308 < *(int *)(lVar5 + 0x88));
  }
  *(undefined4 *)(param_4 + 0xf) = *(undefined4 *)(lVar5 + 0x40);
  uVar6 = FUN_1806ca010(*(undefined8 *)(lStack_2e8 + 8),*(int *)(lVar5 + 0x40) * 0x90);
  puVar7 = puStack_2f0;
  param_4[0x10] = uVar6;
  uVar12 = uVar11;
  if (0 < *(int *)(lStack_300 + 0x40)) {
    do {
      pplStack_348 = (longlong **)CONCAT71(pplStack_348._1_7_,1);
      FUN_1806caa30(lStack_2e8,*(undefined8 *)(*(longlong *)(lStack_300 + 0x48) + 8 + uVar12),puVar7
                    ,(longlong)(int)uVar11 * 0x90 + puVar7[0x10]);
      uVar9 = (int)uVar11 + 1;
      uVar11 = (ulonglong)uVar9;
      param_4 = puStack_2f0;
      uVar12 = uVar12 + 8;
    } while ((int)uVar9 < *(int *)(lStack_300 + 0x40));
  }
  lVar14 = 0;
  *(undefined4 *)(param_4 + 0x11) = *(undefined4 *)(lStack_300 + 0xc0);
  uVar6 = FUN_1806ca010(*(undefined8 *)(lStack_2e8 + 8),*(int *)(lStack_300 + 0xc0) * 8);
  param_4[0x12] = uVar6;
  uStack_308 = 0;
  lVar5 = lVar14;
  puVar7 = puStack_2f0;
  if (0 < *(int *)(lStack_300 + 0xc0)) {
    do {
      uStack_2d0 = *(ulonglong *)(*(longlong *)(lStack_300 + 200) + 8 + lVar5);
      lVar1 = puVar7[0x12];
      iVar10 = *(int *)(uStack_2d0 + 0x18);
      *(int *)(lVar5 + lVar1) = iVar10;
      *(undefined4 *)(lVar5 + 4 + lVar1) = *(undefined4 *)(uStack_2d0 + 0x1c);
      if (iVar10 < 1) {
        uVar6 = puVar7[1];
        uStack_260 = 0xf;
        uStack_268 = 0;
        uStack_278 = uStack_278 & 0xffffffffffffff00;
        FUN_180577de0(&uStack_278,&UNK_180766298,0x2b);
        pplStack_348 = (longlong **)&uStack_278;
        FUN_1806c8710(lStack_2e8,uVar6,uStack_2d0,1);
        puVar7 = puStack_2f0;
        if (0xf < uStack_260) {
          func_0x000180745cac(uStack_278);
          puVar7 = puStack_2f0;
        }
      }
      uStack_308 = uStack_308 + 1;
      param_4 = puStack_2f0;
      lVar5 = lVar5 + 8;
    } while ((int)uStack_308 < *(int *)(lStack_300 + 0xc0));
  }
  iVar10 = *(int *)(lStack_300 + 0xd8);
  uVar12 = (ulonglong)iVar10;
  *(int *)(param_4 + 0x13) = iVar10;
  uVar6 = FUN_1806ca010(*(undefined8 *)(lStack_2e8 + 8),iVar10 * 8);
  puVar7 = puStack_2f0;
  param_4[0x14] = uVar6;
  uStack_2d0 = uVar12;
  if (0 < iVar10) {
    do {
      uVar6 = FUN_1806ca240(*(undefined8 *)(lStack_2e8 + 8),
                            *(undefined8 *)(*(longlong *)(lStack_300 + 0xe0) + 8 + lVar14 * 8));
      *(undefined8 *)(puVar7[0x14] + lVar14 * 8) = uVar6;
      lVar14 = lVar14 + 1;
    } while (lVar14 < (longlong)uVar12);
  }
  puVar7 = puStack_2f0;
  lVar5 = lStack_300;
  uVar12 = 0;
  if ((*(uint *)(lStack_300 + 0x10) >> 7 & 1) == 0) {
    puStack_2f0[4] = 0;
  }
  else {
    lVar14 = *(longlong *)(lStack_300 + 0xb0);
    if (lVar14 == 0) {
      lVar14 = *(longlong *)(lRam000000018085cf18 + 0xb0);
    }
    pplStack_348 = (longlong **)puStack_2f0;
    FUN_1806c0ef0(lStack_2e8,puStack_2f0[1],puStack_2f0[1],lVar14);
  }
  uStack_278 = CONCAT44(uStack_278._4_4_,1);
  uStack_270 = puVar7;
  puStack_340 = &uStack_278;
  pplStack_348 = (longlong **)lVar5;
  FUN_1806c96c0(lStack_2e8,puVar7[1],lStack_2d8,*puVar7);
  iVar10 = *(int *)(lVar5 + 0xc0);
  if (0 < iVar10) {
    lStack_2d8 = 0;
    iStack_2f8 = 1;
    do {
      uVar8 = *(ulonglong *)(*(longlong *)(lVar5 + 200) + 8 + lStack_2d8);
      uStack_308 = iStack_2f8;
      uStack_2e0 = uVar8;
      if (iStack_2f8 < iVar10) {
        uStack_2d0 = lStack_2d8 + 8;
        do {
          lVar14 = *(longlong *)(*(longlong *)(lVar5 + 200) + 8 + uStack_2d0);
          lVar5 = lStack_300;
          if ((*(int *)(lVar14 + 0x18) < *(int *)(uVar8 + 0x1c)) &&
             (*(int *)(uVar8 + 0x18) < *(int *)(lVar14 + 0x1c))) {
            uStack_1b8 = func_0x000180700ef0(*(int *)(uVar8 + 0x1c) + -1,auStack_1ac);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)(uStack_1b8 + lVar5) != '\0');
            uStack_1b0 = (undefined4)lVar5;
            plStack_218 = (longlong *)
                          func_0x000180700ef0(*(undefined4 *)(uStack_2e0 + 0x18),auStack_20c);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)((longlong)plStack_218 + lVar5) != '\0');
            uStack_210 = (undefined4)lVar5;
            lStack_1e8 = func_0x000180700ef0(*(int *)(lVar14 + 0x1c) + -1,auStack_1dc);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)(lStack_1e8 + lVar5) != '\0');
            uStack_1e0 = (undefined4)lVar5;
            uStack_248 = func_0x000180700ef0(*(undefined4 *)(lVar14 + 0x18),auStack_23c);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)(uStack_248 + lVar5) != '\0');
            uStack_240 = (undefined4)lVar5;
            uStack_68 = 0;
            uStack_60 = 0xffffffff;
            uStack_158 = 0;
            uStack_150 = 0xffffffff;
            uStack_c8 = 0;
            uStack_c0 = 0xffffffff;
            lStack_f8 = 0;
            uStack_f0 = 0xffffffff;
            uStack_188 = 0;
            uStack_180 = 0xffffffff;
            uStack_128 = 0;
            uStack_120 = 0xffffffff;
            puStack_310 = &uStack_68;
            puStack_318 = &uStack_158;
            plStack_320 = (longlong *)&uStack_c8;
            plStack_328 = &lStack_f8;
            puStack_330 = &uStack_188;
            puStack_338 = &uStack_128;
            puStack_340 = &uStack_1b8;
            pplStack_348 = &plStack_218;
            pplStack_348 = (longlong **)
                           FUN_18072b750(&uStack_278,&UNK_180765df0,&uStack_248,&lStack_1e8);
            lVar5 = lStack_300;
            FUN_1806c8710(lStack_2e8,puVar7[1],
                          *(undefined8 *)(*(longlong *)(lStack_300 + 200) + 8 + lStack_2d8),1);
            uVar8 = uStack_2e0;
            if (0xf < uStack_260) {
              func_0x000180745cac(uStack_278);
              uVar8 = uStack_2e0;
            }
          }
          uStack_308 = uStack_308 + 1;
          uStack_2d0 = uStack_2d0 + 8;
        } while ((int)uStack_308 < *(int *)(lVar5 + 0xc0));
      }
      iVar16 = iStack_2f8 + 1;
      lStack_2d8 = lStack_2d8 + 8;
      iVar10 = *(int *)(lVar5 + 0xc0);
      bVar4 = iStack_2f8 < iVar10;
      iStack_2f8 = iVar16;
    } while (bVar4);
  }
  auStack_2c8[0] = 0;
  auStack_2c8[1] = 0;
  uStack_2d0 = FUN_1805a1950(auStack_2c8,0,0);
  auStack_2c8[2] = 0;
  auStack_2c8[4] = 0;
  uStack_290 = _UNK_180767a18;
  auStack_2c8[3] = 0;
  pplStack_348 = (longlong **)&uStack_2d0;
  auStack_2c8[0] = uStack_2d0;
  FUN_1806dfb20(auStack_2c8 + 2,&uStack_278,0,0x10);
  auStack_2c8[5] = 7;
  auStack_2c8[6] = 8;
  iStack_2f8 = 0;
  if (0 < *(int *)(lVar5 + 0xd8)) {
    uStack_2d0 = 0;
    do {
      uVar8 = auStack_2c8[0];
      puVar2 = *(ulonglong **)(*(longlong *)(lVar5 + 0xe0) + 8 + uStack_2d0);
      FUN_1806e3b20(auStack_2c8,&uStack_2e0,puVar2);
      if (uStack_2e0 == uVar8) {
        FUN_1806c4050(auStack_2c8,&uStack_278,puVar2,uRam000000018085cdcc);
        lVar5 = lStack_300;
      }
      else {
        uStack_98 = (ulonglong)puVar2;
        if (0xf < puVar2[3]) {
          uStack_98 = *puVar2;
        }
        uStack_90 = (undefined4)puVar2[2];
        uStack_128 = 0;
        uStack_120 = 0xffffffff;
        uStack_188 = 0;
        uStack_180 = 0xffffffff;
        lStack_f8 = 0;
        uStack_f0 = 0xffffffff;
        uStack_c8 = 0;
        uStack_c0 = 0xffffffff;
        uStack_158 = 0;
        uStack_150 = 0xffffffff;
        uStack_68 = 0;
        uStack_60 = 0xffffffff;
        uStack_248 = 0;
        uStack_240 = 0xffffffff;
        lStack_1e8 = 0;
        uStack_1e0 = 0xffffffff;
        plStack_218 = (longlong *)0x0;
        uStack_210 = 0xffffffff;
        puStack_310 = &uStack_128;
        puStack_318 = &uStack_188;
        plStack_320 = &lStack_f8;
        plStack_328 = (longlong *)&uStack_c8;
        puStack_330 = &uStack_158;
        puStack_338 = &uStack_68;
        puStack_340 = &uStack_248;
        pplStack_348 = (longlong **)&lStack_1e8;
        pplStack_348 = (longlong **)
                       FUN_18072b750(&uStack_1b8,&UNK_180765e38,&uStack_98,&plStack_218);
        lVar5 = lStack_300;
        FUN_1806c8710(lStack_2e8,puVar2,lStack_300,0);
        if (0xf < uStack_1a0) {
          func_0x000180745cac(uStack_1b8);
        }
      }
      iStack_2f8 = iStack_2f8 + 1;
      uStack_2d0 = uStack_2d0 + 8;
    } while (iStack_2f8 < *(int *)(lVar5 + 0xd8));
  }
  uStack_308 = 0;
  if (0 < *(int *)((longlong)puStack_2f0 + 0x2c)) {
    uStack_2d0 = 0;
    lStack_2d8 = 0;
    do {
      uVar8 = puStack_2f0[6];
      iStack_2f8 = 0;
      lVar5 = lStack_2d8;
      uVar11 = uVar12;
      uStack_2e0 = uVar8;
      if (0 < *(int *)(puStack_2f0 + 0xd)) {
        do {
          lVar14 = puStack_2f0[0xe];
          iVar10 = *(int *)(lVar5 + 0x38 + uVar8);
          if ((*(int *)(uVar11 + lVar14) <= iVar10) && (iVar10 < *(int *)(uVar11 + 4 + lVar14))) {
            uStack_248 = func_0x000180700ef0(iVar10,auStack_23c);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)(uStack_248 + lVar5) != '\0');
            uStack_240 = (undefined4)lVar5;
            puVar2 = *(ulonglong **)(lStack_2d8 + uStack_2e0);
            uStack_68 = (ulonglong)puVar2;
            if (0xf < puVar2[3]) {
              uStack_68 = *puVar2;
            }
            uStack_60 = (undefined4)puVar2[2];
            lStack_1e8 = func_0x000180700ef0(*(int *)(uVar11 + 4 + lVar14) + -1,auStack_1dc);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)(lStack_1e8 + lVar5) != '\0');
            uStack_1e0 = (undefined4)lVar5;
            plStack_218 = (longlong *)
                          func_0x000180700ef0(*(undefined4 *)(uVar11 + lVar14),auStack_20c);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)((longlong)plStack_218 + lVar5) != '\0');
            uStack_210 = (undefined4)lVar5;
            uStack_98 = 0;
            uStack_90 = 0xffffffff;
            uStack_128 = 0;
            uStack_120 = 0xffffffff;
            uStack_188 = 0;
            uStack_180 = 0xffffffff;
            lStack_f8 = 0;
            uStack_f0 = 0xffffffff;
            uStack_c8 = 0;
            uStack_c0 = 0xffffffff;
            uStack_158 = 0;
            uStack_150 = 0xffffffff;
            puStack_310 = &uStack_98;
            puStack_318 = &uStack_128;
            plStack_320 = (longlong *)&uStack_188;
            plStack_328 = &lStack_f8;
            puStack_330 = &uStack_c8;
            puStack_338 = &uStack_158;
            puStack_340 = &uStack_248;
            pplStack_348 = (longlong **)&uStack_68;
            pplStack_348 = (longlong **)
                           FUN_18072b750(&uStack_1b8,&UNK_180765e68,&plStack_218,&lStack_1e8);
            FUN_1806c8710(lStack_2e8,*(undefined8 *)(lStack_2d8 + 8 + uStack_2e0),
                          *(undefined8 *)(*(longlong *)(lStack_300 + 0x90) + 8 + uVar11),1);
            lVar5 = lStack_2d8;
            uVar8 = uStack_2e0;
            if (0xf < uStack_1a0) {
              func_0x000180745cac(uStack_1b8);
              lVar5 = lStack_2d8;
              uVar8 = uStack_2e0;
            }
          }
          iStack_2f8 = iStack_2f8 + 1;
          uVar11 = uVar11 + 8;
        } while (iStack_2f8 < *(int *)(puStack_2f0 + 0xd));
      }
      uVar11 = uVar12;
      uVar15 = uVar12;
      if (0 < *(int *)(puStack_2f0 + 0x11)) {
        do {
          iVar10 = *(int *)(lVar5 + 0x38 + uVar8);
          if ((*(int *)(uVar11 + puStack_2f0[0x12]) <= iVar10) &&
             (iVar10 < *(int *)(uVar11 + 4 + puStack_2f0[0x12]))) {
            uStack_248 = func_0x000180700ef0(iVar10,auStack_23c);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)(uStack_248 + lVar5) != '\0');
            uStack_240 = (undefined4)lVar5;
            plVar3 = *(longlong **)(lStack_2d8 + uStack_2e0);
            plStack_218 = plVar3;
            if (0xf < (ulonglong)plVar3[3]) {
              plStack_218 = (longlong *)*plVar3;
            }
            uStack_210 = (undefined4)plVar3[2];
            uStack_98 = 0;
            uStack_90 = 0xffffffff;
            uStack_128 = 0;
            uStack_120 = 0xffffffff;
            uStack_188 = 0;
            uStack_180 = 0xffffffff;
            lStack_f8 = 0;
            uStack_f0 = 0xffffffff;
            uStack_c8 = 0;
            uStack_c0 = 0xffffffff;
            uStack_158 = 0;
            uStack_150 = 0xffffffff;
            uStack_68 = 0;
            uStack_60 = 0xffffffff;
            lStack_1e8 = 0;
            uStack_1e0 = 0xffffffff;
            puStack_310 = &uStack_98;
            puStack_318 = &uStack_128;
            plStack_320 = (longlong *)&uStack_188;
            plStack_328 = &lStack_f8;
            puStack_330 = &uStack_c8;
            puStack_338 = &uStack_158;
            puStack_340 = &uStack_68;
            pplStack_348 = (longlong **)&lStack_1e8;
            pplStack_348 = (longlong **)
                           FUN_18072b750(&uStack_1b8,&UNK_180765ea0,&plStack_218,&uStack_248);
            FUN_1806c8710(lStack_2e8,*(undefined8 *)(lStack_2d8 + 8 + uStack_2e0),
                          *(undefined8 *)(*(longlong *)(lStack_300 + 200) + 8 + uVar11),1);
            lVar5 = lStack_2d8;
            uVar8 = uStack_2e0;
            if (0xf < uStack_1a0) {
              func_0x000180745cac(uStack_1b8);
              lVar5 = lStack_2d8;
              uVar8 = uStack_2e0;
            }
          }
          uVar9 = (int)uVar15 + 1;
          uVar11 = uVar11 + 8;
          uVar15 = (ulonglong)uVar9;
        } while ((int)uVar9 < *(int *)(puStack_2f0 + 0x11));
      }
      uVar11 = auStack_2c8[0];
      FUN_1806e3b20(auStack_2c8,&uStack_278,*(undefined8 *)(lVar5 + uVar8));
      lVar5 = lStack_2d8;
      uVar8 = uStack_2e0;
      if (uStack_278 != uVar11) {
        plVar3 = *(longlong **)(lStack_2d8 + uStack_2e0);
        plStack_218 = plVar3;
        if (0xf < (ulonglong)plVar3[3]) {
          plStack_218 = (longlong *)*plVar3;
        }
        uStack_210 = (undefined4)plVar3[2];
        uStack_98 = 0;
        uStack_90 = 0xffffffff;
        uStack_128 = 0;
        uStack_120 = 0xffffffff;
        uStack_188 = 0;
        uStack_180 = 0xffffffff;
        lStack_f8 = 0;
        uStack_f0 = 0xffffffff;
        uStack_c8 = 0;
        uStack_c0 = 0xffffffff;
        uStack_158 = 0;
        uStack_150 = 0xffffffff;
        uStack_68 = 0;
        uStack_60 = 0xffffffff;
        uStack_248 = 0;
        uStack_240 = 0xffffffff;
        lStack_1e8 = 0;
        uStack_1e0 = 0xffffffff;
        puStack_310 = &uStack_98;
        puStack_318 = &uStack_128;
        plStack_320 = (longlong *)&uStack_188;
        plStack_328 = &lStack_f8;
        puStack_330 = &uStack_c8;
        puStack_338 = &uStack_158;
        puStack_340 = &uStack_68;
        pplStack_348 = (longlong **)&uStack_248;
        pplStack_348 = (longlong **)
                       FUN_18072b750(&uStack_1b8,&UNK_180765ec8,&plStack_218,&lStack_1e8);
        FUN_1806c8710(lStack_2e8,*(undefined8 *)(lVar5 + 8 + uVar8),
                      *(undefined8 *)(*(longlong *)(lStack_300 + 0x30) + 8 + uStack_2d0),0);
        if (0xf < uStack_1a0) {
          func_0x000180745cac(uStack_1b8);
        }
      }
      uStack_308 = uStack_308 + 1;
      lStack_2d8 = lStack_2d8 + 0x90;
      uStack_2d0 = uStack_2d0 + 8;
    } while ((int)uStack_308 < *(int *)((longlong)puStack_2f0 + 0x2c));
  }
  if (0 < *(int *)(puStack_2f0 + 0xd)) {
    uStack_308 = 1;
    lStack_2d8 = 0;
    puVar7 = puStack_2f0;
    do {
      uVar8 = puVar7[0xe];
      iStack_2f8 = 0;
      lVar5 = lStack_2d8;
      uVar11 = uVar12;
      uStack_2e0 = uVar8;
      if (0 < *(int *)(puVar7 + 0x11)) {
        do {
          lVar14 = puVar7[0x12];
          if ((*(int *)(uVar11 + lVar14) < *(int *)(lVar5 + 4 + uVar8)) &&
             (iVar10 = *(int *)(uVar11 + 4 + lVar14), puVar7 = puStack_2f0,
             *(int *)(lVar5 + uVar8) < iVar10)) {
            uStack_248 = func_0x000180700ef0(iVar10 + -1,auStack_23c);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)(uStack_248 + lVar5) != '\0');
            uStack_240 = (undefined4)lVar5;
            lStack_1e8 = func_0x000180700ef0(*(undefined4 *)(uVar11 + lVar14),auStack_1dc);
            lVar5 = lStack_2d8;
            lVar14 = -1;
            do {
              lVar14 = lVar14 + 1;
            } while (*(char *)(lStack_1e8 + lVar14) != '\0');
            uStack_1e0 = (undefined4)lVar14;
            plStack_218 = (longlong *)
                          func_0x000180700ef0(*(int *)(lStack_2d8 + 4 + uStack_2e0) + -1,auStack_20c
                                             );
            lVar14 = -1;
            do {
              lVar14 = lVar14 + 1;
            } while (*(char *)((longlong)plStack_218 + lVar14) != '\0');
            uStack_210 = (undefined4)lVar14;
            uStack_278 = func_0x000180700ef0(*(undefined4 *)(lVar5 + uStack_2e0),
                                             (longlong)&uStack_270 + 4);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)(uStack_278 + lVar5) != '\0');
            uStack_270 = (undefined8 *)CONCAT44(uStack_270._4_4_,(int)lVar5);
            uStack_98 = 0;
            uStack_90 = 0xffffffff;
            uStack_128 = 0;
            uStack_120 = 0xffffffff;
            uStack_188 = 0;
            uStack_180 = 0xffffffff;
            lStack_f8 = 0;
            uStack_f0 = 0xffffffff;
            uStack_c8 = 0;
            uStack_c0 = 0xffffffff;
            uStack_158 = 0;
            uStack_150 = 0xffffffff;
            puStack_310 = &uStack_98;
            puStack_318 = &uStack_128;
            plStack_320 = (longlong *)&uStack_188;
            plStack_328 = &lStack_f8;
            puStack_330 = &uStack_c8;
            puStack_338 = &uStack_158;
            puStack_340 = &uStack_248;
            pplStack_348 = (longlong **)&lStack_1e8;
            pplStack_348 = (longlong **)
                           FUN_18072b750(&uStack_1b8,&UNK_180765ef0,&uStack_278,&plStack_218);
            FUN_1806c8710(lStack_2e8,puStack_2f0[1],
                          *(undefined8 *)(*(longlong *)(lStack_300 + 0x90) + 8 + uVar11),1);
            puVar7 = puStack_2f0;
            lVar5 = lStack_2d8;
            uVar8 = uStack_2e0;
            if (0xf < uStack_1a0) {
              func_0x000180745cac(uStack_1b8);
              puVar7 = puStack_2f0;
              lVar5 = lStack_2d8;
              uVar8 = uStack_2e0;
            }
          }
          iStack_2f8 = iStack_2f8 + 1;
          uVar11 = uVar11 + 8;
        } while (iStack_2f8 < *(int *)(puVar7 + 0x11));
      }
      lVar14 = lVar5;
      iStack_2f8 = uStack_308;
      if ((int)uStack_308 < *(int *)(puVar7 + 0xd)) {
        do {
          lVar13 = lVar14 + 8;
          lVar1 = puVar7[0xe];
          iVar10 = *(int *)(lVar5 + 4 + uVar8);
          if ((*(int *)(lVar13 + lVar1) < iVar10) &&
             (*(int *)(lVar5 + uVar8) < *(int *)(lVar14 + 0xc + lVar1))) {
            uStack_248 = func_0x000180700ef0(iVar10 + -1,auStack_23c);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)(uStack_248 + lVar5) != '\0');
            uStack_240 = (undefined4)lVar5;
            lStack_1e8 = func_0x000180700ef0(*(undefined4 *)(lStack_2d8 + uStack_2e0),auStack_1dc);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)(lStack_1e8 + lVar5) != '\0');
            uStack_1e0 = (undefined4)lVar5;
            plStack_218 = (longlong *)
                          func_0x000180700ef0(*(int *)(lVar14 + 0xc + lVar1) + -1,auStack_20c);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)((longlong)plStack_218 + lVar5) != '\0');
            uStack_210 = (undefined4)lVar5;
            uStack_278 = func_0x000180700ef0(*(undefined4 *)(lVar13 + lVar1),
                                             (longlong)&uStack_270 + 4);
            lVar5 = -1;
            do {
              lVar5 = lVar5 + 1;
            } while (*(char *)(uStack_278 + lVar5) != '\0');
            uStack_270 = (undefined8 *)CONCAT44(uStack_270._4_4_,(int)lVar5);
            uStack_98 = 0;
            uStack_90 = 0xffffffff;
            uStack_128 = 0;
            uStack_120 = 0xffffffff;
            uStack_188 = 0;
            uStack_180 = 0xffffffff;
            lStack_f8 = 0;
            uStack_f0 = 0xffffffff;
            uStack_c8 = 0;
            uStack_c0 = 0xffffffff;
            uStack_158 = 0;
            uStack_150 = 0xffffffff;
            puStack_310 = &uStack_98;
            puStack_318 = &uStack_128;
            plStack_320 = (longlong *)&uStack_188;
            plStack_328 = &lStack_f8;
            puStack_330 = &uStack_c8;
            puStack_338 = &uStack_158;
            puStack_340 = &uStack_248;
            pplStack_348 = (longlong **)&lStack_1e8;
            pplStack_348 = (longlong **)
                           FUN_18072b750(&uStack_1b8,&UNK_180765f30,&uStack_278,&plStack_218);
            FUN_1806c8710(lStack_2e8,puStack_2f0[1],
                          *(undefined8 *)(*(longlong *)(lStack_300 + 0x90) + 8 + lVar13),1);
            lVar5 = lStack_2d8;
            uVar8 = uStack_2e0;
            if (0xf < uStack_1a0) {
              func_0x000180745cac(uStack_1b8);
              lVar5 = lStack_2d8;
              uVar8 = uStack_2e0;
            }
          }
          iStack_2f8 = iStack_2f8 + 1;
          puVar7 = puStack_2f0;
          lVar14 = lVar13;
        } while (iStack_2f8 < *(int *)(puStack_2f0 + 0xd));
      }
      iVar10 = uStack_308 + 1;
      lStack_2d8 = lVar5 + 8;
      bVar4 = (int)uStack_308 < *(int *)(puVar7 + 0xd);
      uStack_308 = iVar10;
    } while (bVar4);
  }
  if (auStack_2c8[2] != 0) {
    __Orphan_all__Container_base0_std__QEAAXXZ(auStack_2c8 + 2);
    func_0x000180745cac(auStack_2c8[2]);
    auStack_2c8[2] = 0;
    auStack_2c8[3] = 0;
    auStack_2c8[4] = 0;
  }
  FUN_18059fa80(auStack_2c8);
  func_0x000180745cac(auStack_2c8[0]);
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_368);
  return;
}

