
/* WARNING: Removing unreachable block (ram,0x0001806d24c5) */
/* WARNING: Removing unreachable block (ram,0x0001806d24ca) */
/* WARNING: Removing unreachable block (ram,0x0001806d24d0) */
/* WARNING: Removing unreachable block (ram,0x0001806d24d9) */
/* WARNING: Removing unreachable block (ram,0x0001806d24fe) */
/* WARNING: Removing unreachable block (ram,0x0001806d2508) */
/* WARNING: Removing unreachable block (ram,0x0001806d250e) */
/* WARNING: Removing unreachable block (ram,0x0001806d251b) */
/* WARNING: Removing unreachable block (ram,0x0001806d24e3) */
/* WARNING: Removing unreachable block (ram,0x0001806d24f0) */
/* WARNING: Removing unreachable block (ram,0x0001806d24fc) */
/* WARNING: Removing unreachable block (ram,0x0001806d251e) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d1280(undefined8 *param_1,int param_2,longlong param_3,longlong **param_4,char param_5)

{
  longlong *plVar1;
  char cVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  longlong lVar8;
  longlong lVar9;
  undefined8 *puVar10;
  longlong lVar11;
  undefined *puVar12;
  int iVar13;
  ulonglong uVar14;
  ulonglong uVar15;
  uint uVar16;
  undefined8 *puVar17;
  longlong **pplVar18;
  longlong **pplVar19;
  ulonglong uVar20;
  undefined8 *puVar21;
  undefined1 auStack_3a8 [32];
  longlong **pplStack_388;
  longlong **pplStack_380;
  longlong **pplStack_378;
  longlong **pplStack_370;
  longlong **pplStack_368;
  longlong **pplStack_360;
  longlong **pplStack_358;
  longlong **pplStack_350;
  int iStack_348;
  longlong lStack_340;
  undefined8 *puStack_338;
  undefined8 uStack_330;
  longlong **pplStack_328;
  undefined8 *puStack_320;
  undefined8 uStack_318;
  undefined8 uStack_310;
  longlong alStack_308 [2];
  undefined8 uStack_2f8;
  ulonglong uStack_2f0;
  longlong *plStack_2e8;
  undefined4 uStack_2e0;
  undefined1 auStack_2dc [12];
  ulonglong uStack_2d0;
  longlong *plStack_2b8;
  undefined4 uStack_2b0;
  undefined1 auStack_2ac [36];
  longlong *plStack_288;
  undefined4 uStack_280;
  longlong *plStack_258;
  undefined4 uStack_250;
  longlong *plStack_228;
  undefined4 uStack_220;
  longlong *plStack_1f8;
  undefined4 uStack_1f0;
  longlong *plStack_1c8;
  undefined4 uStack_1c0;
  longlong *plStack_198;
  undefined4 uStack_190;
  longlong *plStack_168;
  undefined4 uStack_160;
  longlong *plStack_138;
  undefined4 uStack_130;
  char acStack_108 [8];
  undefined1 auStack_100 [16];
  undefined1 uStack_f0;
  undefined7 uStack_ef;
  undefined8 uStack_e0;
  ulonglong uStack_d8;
  undefined1 uStack_d0;
  undefined7 uStack_cf;
  longlong lStack_c0;
  ulonglong uStack_b8;
  undefined8 *puStack_b0;
  undefined8 *puStack_a8;
  undefined8 uStack_a0;
  undefined2 uStack_98;
  char cStack_96;
  undefined1 uStack_90;
  undefined7 uStack_8f;
  undefined8 uStack_80;
  ulonglong uStack_78;
  longlong *plStack_68;
  undefined4 uStack_60;
  ulonglong uStack_38;
  
  uStack_310 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_3a8;
  lStack_340 = param_3;
  pplStack_328 = param_4;
  puStack_320 = param_1;
  if (*(char *)(param_1[4] + 0x4b) != '\0') goto code_r0x0001806d263c;
  uStack_2f0 = 0xf;
  uStack_2f8 = 0;
  alStack_308[0]._0_1_ = 0;
  FUN_1806a81b0(alStack_308,(longlong)(param_2 * 2),0x20);
  uStack_d8 = 0xf;
  uStack_e0 = 0;
  uStack_f0 = 0;
  uStack_b8 = 0xf;
  lStack_c0 = 0;
  uStack_d0 = 0;
  puStack_b0 = (undefined8 *)0x0;
  puStack_a8 = (undefined8 *)0x0;
  uStack_a0 = 0;
  uStack_98 = *(undefined2 *)pplStack_328;
  cStack_96 = *(char *)((longlong)pplStack_328 + 2);
  uStack_78 = 0xf;
  uStack_80 = 0;
  uStack_90 = 0;
  iStack_348 = param_2 + 1;
  FUN_180577f30(&uStack_90,alStack_308,0);
  if (*(char *)pplStack_328 == '\0') {
code_r0x0001806d13ac:
    acStack_108[0] = '\0';
  }
  else {
    cVar2 = FUN_1806d6ed0(param_1,auStack_100);
    acStack_108[0] = '\x01';
    if (cVar2 == '\0') goto code_r0x0001806d13ac;
  }
  FUN_1806c9480(acStack_108,param_3);
  if (param_5 != '\0') {
    plVar5 = (longlong *)*param_1;
    plStack_1f8 = plVar5;
    if (0xf < (ulonglong)plVar5[3]) {
      plStack_1f8 = (longlong *)*plVar5;
    }
    uStack_1f0 = (undefined4)plVar5[2];
    plStack_198 = alStack_308;
    if (0xf < uStack_2f0) {
      plStack_198 = (longlong *)CONCAT71(alStack_308[0]._1_7_,(undefined1)alStack_308[0]);
    }
    uStack_190 = (undefined4)uStack_2f8;
    plStack_2b8 = (longlong *)0x0;
    uStack_2b0 = 0xffffffff;
    plStack_2e8 = (longlong *)0x0;
    uStack_2e0 = 0xffffffff;
    plStack_138 = (longlong *)0x0;
    uStack_130 = 0xffffffff;
    plStack_228 = (longlong *)0x0;
    uStack_220 = 0xffffffff;
    plStack_168 = (longlong *)0x0;
    uStack_160 = 0xffffffff;
    plStack_1c8 = (longlong *)0x0;
    uStack_1c0 = 0xffffffff;
    plStack_288 = (longlong *)0x0;
    uStack_280 = 0xffffffff;
    plStack_258 = (longlong *)0x0;
    uStack_250 = 0xffffffff;
    pplStack_350 = &plStack_2b8;
    pplStack_358 = &plStack_2e8;
    pplStack_360 = &plStack_138;
    pplStack_368 = &plStack_228;
    pplStack_370 = &plStack_168;
    pplStack_378 = &plStack_1c8;
    pplStack_380 = &plStack_288;
    pplStack_388 = &plStack_258;
    FUN_18072b800(param_3,&UNK_180765838,&plStack_198);
  }
  FUN_180581e20(param_3,&UNK_180765848,3);
  FUN_1806d65e0(param_2 + 1,param_1[4],param_3);
  puStack_338 = (undefined8 *)0x0;
  uStack_330 = 0;
  puStack_338 = (undefined8 *)FUN_1806de750(&puStack_338);
  uVar14 = 0;
  uVar20 = uVar14;
  if (0 < *(int *)((longlong)param_1 + 0x2c)) {
    do {
      if (*(int *)(uVar14 + 0x3c + param_1[6]) == 10) {
        uStack_318 = *(undefined8 *)(uVar14 + 0x68 + param_1[6]);
        pplStack_388 = (longlong **)CONCAT71(pplStack_388._1_7_,uRam000000018085cdcc);
        FUN_1806c62b0(&puStack_338,&plStack_2e8,0);
      }
      uVar16 = (int)uVar20 + 1;
      uVar14 = uVar14 + 0x90;
      uVar20 = (ulonglong)uVar16;
    } while ((int)uVar16 < *(int *)((longlong)param_1 + 0x2c));
  }
  uVar14 = 0;
  uVar20 = uVar14;
  if (0 < *(int *)(param_1 + 0xf)) {
    do {
      if (*(int *)(uVar14 + 0x3c + param_1[0x10]) == 10) {
        uStack_318 = *(undefined8 *)(uVar14 + 0x68 + param_1[0x10]);
        pplStack_388 = (longlong **)CONCAT71(pplStack_388._1_7_,uRam000000018085cdcc);
        FUN_1806c62b0(&puStack_338,&plStack_2e8,0);
      }
      uVar16 = (int)uVar20 + 1;
      uVar14 = uVar14 + 0x90;
      uVar20 = (ulonglong)uVar16;
    } while ((int)uVar16 < *(int *)(param_1 + 0xf));
  }
  lVar8 = lStack_340;
  iVar13 = 0;
  puVar21 = puStack_338;
  if (0 < *(int *)(param_1 + 9)) {
    do {
      uVar20 = (longlong)iVar13 * 0xa8 + param_1[10];
      puVar10 = (undefined8 *)puVar21[1];
      cVar2 = *(char *)((longlong)puVar10 + 0x19);
      puVar7 = puVar10;
      puVar4 = puVar21;
      puVar17 = puVar21;
      while (puVar3 = puVar7, cVar2 == '\0') {
        if ((ulonglong)puVar3[4] < uVar20) {
          puVar7 = (undefined8 *)puVar3[2];
          puVar3 = puVar4;
        }
        else {
          if ((*(char *)((longlong)puVar17 + 0x19) != '\0') && (uVar20 < (ulonglong)puVar3[4])) {
            puVar17 = puVar3;
          }
          puVar7 = (undefined8 *)*puVar3;
        }
        cVar2 = *(char *)((longlong)puVar7 + 0x19);
        puVar4 = puVar3;
      }
      lVar11 = 0;
      if (*(char *)((longlong)puVar17 + 0x19) == '\0') {
        puVar10 = (undefined8 *)*puVar17;
      }
      cVar2 = *(char *)((longlong)puVar10 + 0x19);
      while (cVar2 == '\0') {
        if (uVar20 < (ulonglong)puVar10[4]) {
          puVar7 = (undefined8 *)*puVar10;
          puVar17 = puVar10;
        }
        else {
          puVar7 = (undefined8 *)puVar10[2];
        }
        puVar10 = puVar7;
        cVar2 = *(char *)((longlong)puVar7 + 0x19);
      }
      if (puVar4 == puVar17) {
code_r0x0001806d16e8:
        pplStack_388 = (longlong **)CONCAT71(pplStack_388._1_7_,1);
        FUN_1806d1280(uVar20,iStack_348,lVar8);
        puVar21 = puStack_338;
      }
      else {
        do {
          lVar11 = lVar11 + 1;
          if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
            puVar10 = (undefined8 *)puVar4[2];
            if (*(char *)((longlong)puVar10 + 0x19) == '\0') {
              cVar2 = *(char *)((longlong)*puVar10 + 0x19);
              puVar4 = puVar10;
              puVar10 = (undefined8 *)*puVar10;
              while (cVar2 == '\0') {
                cVar2 = *(char *)((longlong)*puVar10 + 0x19);
                puVar4 = puVar10;
                puVar10 = (undefined8 *)*puVar10;
              }
            }
            else {
              cVar2 = *(char *)((longlong)puVar4[1] + 0x19);
              puVar7 = (undefined8 *)puVar4[1];
              puVar10 = puVar4;
              while ((puVar4 = puVar7, cVar2 == '\0' && (puVar10 == (undefined8 *)puVar4[2]))) {
                cVar2 = *(char *)((longlong)puVar4[1] + 0x19);
                puVar7 = (undefined8 *)puVar4[1];
                puVar10 = puVar4;
              }
            }
          }
        } while (puVar4 != puVar17);
        if (lVar11 == 0) goto code_r0x0001806d16e8;
      }
      iVar13 = iVar13 + 1;
    } while (iVar13 < *(int *)(param_1 + 9));
  }
  iVar13 = 0;
  if (0 < *(int *)(param_1 + 0xb)) {
    do {
      FUN_1806d2660((longlong)iVar13 * 0x38 + param_1[0xc],iStack_348,lVar8);
      iVar13 = iVar13 + 1;
    } while (iVar13 < *(int *)(param_1 + 0xb));
  }
  uVar14 = 0;
  uVar20 = uVar14;
  if (0 < *(int *)((longlong)param_1 + 0x2c)) {
    do {
      lVar8 = param_1[6];
      lVar11 = *(longlong *)(uVar20 + 0x58 + lVar8);
      iVar13 = (int)uVar14;
      if (lVar11 == 0) {
        pplStack_388 = pplStack_328;
        FUN_1806d2ff0((longlong)iVar13 * 0x90 + lVar8,iStack_348,0);
      }
      else if (**(longlong **)(lVar11 + 0x20) == (longlong)iVar13 * 0x90 + lVar8) {
        FUN_1806d38f0(lVar11,iStack_348,lStack_340);
      }
      uVar14 = (ulonglong)(iVar13 + 1U);
      uVar20 = uVar20 + 0x90;
    } while ((int)(iVar13 + 1U) < *(int *)((longlong)param_1 + 0x2c));
  }
  uVar14 = 0;
  uVar20 = uVar14;
  if (0 < *(int *)(param_1 + 0xd)) {
    do {
      plStack_2e8 = (longlong *)
                    func_0x000180700ef0(*(int *)(uVar14 + 4 + param_1[0xe]) + -1,auStack_2dc);
      lVar8 = -1;
      do {
        lVar8 = lVar8 + 1;
      } while (*(char *)((longlong)plStack_2e8 + lVar8) != '\0');
      uStack_2e0 = (undefined4)lVar8;
      plStack_2b8 = (longlong *)
                    func_0x000180700ef0(*(undefined4 *)(uVar14 + param_1[0xe]),auStack_2ac);
      lVar8 = -1;
      do {
        lVar8 = lVar8 + 1;
      } while (*(char *)((longlong)plStack_2b8 + lVar8) != '\0');
      uStack_2b0 = (undefined4)lVar8;
      plStack_138 = alStack_308;
      if (0xf < uStack_2f0) {
        plStack_138 = (longlong *)CONCAT71(alStack_308[0]._1_7_,(undefined1)alStack_308[0]);
      }
      uStack_130 = (undefined4)uStack_2f8;
      plStack_198 = (longlong *)0x0;
      uStack_190 = 0xffffffff;
      plStack_1f8 = (longlong *)0x0;
      uStack_1f0 = 0xffffffff;
      plStack_258 = (longlong *)0x0;
      uStack_250 = 0xffffffff;
      plStack_288 = (longlong *)0x0;
      uStack_280 = 0xffffffff;
      plStack_1c8 = (longlong *)0x0;
      uStack_1c0 = 0xffffffff;
      plStack_168 = (longlong *)0x0;
      uStack_160 = 0xffffffff;
      plStack_228 = (longlong *)0x0;
      uStack_220 = 0xffffffff;
      pplStack_350 = &plStack_198;
      pplStack_358 = &plStack_1f8;
      pplStack_360 = &plStack_258;
      pplStack_368 = &plStack_288;
      pplStack_370 = &plStack_1c8;
      pplStack_378 = &plStack_168;
      pplStack_380 = &plStack_228;
      pplStack_388 = &plStack_2e8;
      FUN_18072b800(lStack_340,&UNK_180765850,&plStack_138);
      uVar16 = (int)uVar20 + 1;
      uVar14 = uVar14 + 8;
      uVar20 = (ulonglong)uVar16;
    } while ((int)uVar16 < *(int *)(param_1 + 0xd));
  }
  uVar15 = 0;
  uVar20 = uVar15;
  uVar14 = uVar15;
  if (0 < *(int *)(puStack_320 + 0xf)) {
    do {
      iVar13 = (int)uVar15;
      if (*(ulonglong *)(uVar14 + 0x50 + puStack_320[0x10]) != uVar20) {
        if (0 < iVar13) {
          plStack_2e8 = alStack_308;
          if (0xf < uStack_2f0) {
            plStack_2e8 = (longlong *)CONCAT71(alStack_308[0]._1_7_,(undefined1)alStack_308[0]);
          }
          uStack_2e0 = (undefined4)uStack_2f8;
          plStack_198 = (longlong *)0x0;
          uStack_190 = 0xffffffff;
          plStack_1f8 = (longlong *)0x0;
          uStack_1f0 = 0xffffffff;
          plStack_258 = (longlong *)0x0;
          uStack_250 = 0xffffffff;
          plStack_288 = (longlong *)0x0;
          uStack_280 = 0xffffffff;
          plStack_1c8 = (longlong *)0x0;
          uStack_1c0 = 0xffffffff;
          plStack_168 = (longlong *)0x0;
          uStack_160 = 0xffffffff;
          plStack_228 = (longlong *)0x0;
          uStack_220 = 0xffffffff;
          plStack_138 = (longlong *)0x0;
          uStack_130 = 0xffffffff;
          plStack_2b8 = (longlong *)0x0;
          uStack_2b0 = 0xffffffff;
          pplStack_350 = &plStack_198;
          pplStack_358 = &plStack_1f8;
          pplStack_360 = &plStack_258;
          pplStack_368 = &plStack_288;
          pplStack_370 = &plStack_1c8;
          pplStack_378 = &plStack_168;
          pplStack_380 = &plStack_228;
          pplStack_388 = &plStack_138;
          FUN_18072b800(lStack_340,&UNK_18076586c,&plStack_2e8);
        }
        uVar20 = *(ulonglong *)(uVar14 + 0x50 + puStack_320[0x10]);
        plVar5 = *(longlong **)(uVar20 + 8);
        plStack_2b8 = plVar5;
        if (0xf < (ulonglong)plVar5[3]) {
          plStack_2b8 = (longlong *)*plVar5;
        }
        uStack_2b0 = (undefined4)plVar5[2];
        plStack_2e8 = alStack_308;
        if (0xf < uStack_2f0) {
          plStack_2e8 = (longlong *)CONCAT71(alStack_308[0]._1_7_,(undefined1)alStack_308[0]);
        }
        uStack_2e0 = (undefined4)uStack_2f8;
        plStack_198 = (longlong *)0x0;
        uStack_190 = 0xffffffff;
        plStack_1f8 = (longlong *)0x0;
        uStack_1f0 = 0xffffffff;
        plStack_258 = (longlong *)0x0;
        uStack_250 = 0xffffffff;
        plStack_288 = (longlong *)0x0;
        uStack_280 = 0xffffffff;
        plStack_1c8 = (longlong *)0x0;
        uStack_1c0 = 0xffffffff;
        plStack_168 = (longlong *)0x0;
        uStack_160 = 0xffffffff;
        plStack_228 = (longlong *)0x0;
        uStack_220 = 0xffffffff;
        plStack_138 = (longlong *)0x0;
        uStack_130 = 0xffffffff;
        pplStack_350 = &plStack_198;
        pplStack_358 = &plStack_1f8;
        pplStack_360 = &plStack_258;
        pplStack_368 = &plStack_288;
        pplStack_370 = &plStack_1c8;
        pplStack_378 = &plStack_168;
        pplStack_380 = &plStack_228;
        pplStack_388 = &plStack_138;
        FUN_18072b800(lStack_340,&UNK_180765878,&plStack_2e8,&plStack_2b8);
      }
      pplStack_388 = pplStack_328;
      FUN_1806d2ff0((longlong)iVar13 * 0x90 + puStack_320[0x10],iStack_348 + 1,0,lStack_340);
      uVar15 = (ulonglong)(iVar13 + 1U);
      uVar14 = uVar14 + 0x90;
    } while ((int)(iVar13 + 1U) < *(int *)(puStack_320 + 0xf));
  }
  puVar21 = puStack_320;
  lVar8 = lStack_340;
  if (0 < *(int *)(puStack_320 + 0xf)) {
    plStack_2e8 = alStack_308;
    if (0xf < uStack_2f0) {
      plStack_2e8 = (longlong *)CONCAT71(alStack_308[0]._1_7_,(undefined1)alStack_308[0]);
    }
    uStack_2e0 = (undefined4)uStack_2f8;
    plStack_198 = (longlong *)0x0;
    uStack_190 = 0xffffffff;
    plStack_1f8 = (longlong *)0x0;
    uStack_1f0 = 0xffffffff;
    plStack_258 = (longlong *)0x0;
    uStack_250 = 0xffffffff;
    plStack_288 = (longlong *)0x0;
    uStack_280 = 0xffffffff;
    plStack_1c8 = (longlong *)0x0;
    uStack_1c0 = 0xffffffff;
    plStack_168 = (longlong *)0x0;
    uStack_160 = 0xffffffff;
    plStack_228 = (longlong *)0x0;
    uStack_220 = 0xffffffff;
    plStack_138 = (longlong *)0x0;
    uStack_130 = 0xffffffff;
    plStack_2b8 = (longlong *)0x0;
    uStack_2b0 = 0xffffffff;
    pplStack_350 = &plStack_198;
    pplStack_358 = &plStack_1f8;
    pplStack_360 = &plStack_258;
    pplStack_368 = &plStack_288;
    pplStack_370 = &plStack_1c8;
    pplStack_378 = &plStack_168;
    pplStack_380 = &plStack_228;
    pplStack_388 = &plStack_138;
    FUN_18072b800(lStack_340,&UNK_18076586c,&plStack_2e8,&plStack_2b8);
  }
  if (0 < *(int *)(puVar21 + 0x11)) {
    plStack_2e8 = alStack_308;
    if (0xf < uStack_2f0) {
      plStack_2e8 = (longlong *)CONCAT71(alStack_308[0]._1_7_,(undefined1)alStack_308[0]);
    }
    uStack_2e0 = (undefined4)uStack_2f8;
    lVar11 = 0;
    plStack_198 = (longlong *)0x0;
    uStack_190 = 0xffffffff;
    plStack_1f8 = (longlong *)0x0;
    uStack_1f0 = 0xffffffff;
    plStack_258 = (longlong *)0x0;
    uStack_250 = 0xffffffff;
    plStack_288 = (longlong *)0x0;
    uStack_280 = 0xffffffff;
    plStack_1c8 = (longlong *)0x0;
    uStack_1c0 = 0xffffffff;
    plStack_168 = (longlong *)0x0;
    uStack_160 = 0xffffffff;
    plStack_228 = (longlong *)0x0;
    uStack_220 = 0xffffffff;
    plStack_138 = (longlong *)0x0;
    uStack_130 = 0xffffffff;
    plStack_2b8 = (longlong *)0x0;
    uStack_2b0 = 0xffffffff;
    pplStack_350 = &plStack_198;
    pplStack_358 = &plStack_1f8;
    pplStack_360 = &plStack_258;
    pplStack_368 = &plStack_288;
    pplStack_370 = &plStack_1c8;
    pplStack_378 = &plStack_168;
    pplStack_380 = &plStack_228;
    pplStack_388 = &plStack_138;
    FUN_18072b800(lVar8,&UNK_180765890,&plStack_2e8,&plStack_2b8);
    iStack_348 = 0;
    if (0 < *(int *)(puVar21 + 0x11)) {
      do {
        lVar8 = puVar21[0x12];
        iVar13 = *(int *)(lVar8 + 4 + lVar11);
        if (iVar13 == *(int *)(lVar8 + lVar11) + 1) {
          plStack_2b8 = (longlong *)func_0x000180700ef0(*(int *)(lVar8 + lVar11),auStack_2ac);
          lVar8 = -1;
          do {
            lVar8 = lVar8 + 1;
          } while (*(char *)((longlong)plStack_2b8 + lVar8) != '\0');
          uStack_2b0 = (undefined4)lVar8;
          plStack_2e8 = (longlong *)0x0;
          uStack_2e0 = 0xffffffff;
          pplVar19 = &plStack_2e8;
          pplVar18 = &plStack_2b8;
          puVar12 = &UNK_1807658a0;
        }
        else {
          plStack_2b8 = (longlong *)func_0x000180700ef0(iVar13 + -1,auStack_2ac);
          lVar9 = -1;
          do {
            lVar9 = lVar9 + 1;
          } while (*(char *)((longlong)plStack_2b8 + lVar9) != '\0');
          uStack_2b0 = (undefined4)lVar9;
          plStack_2e8 = (longlong *)func_0x000180700ef0(*(undefined4 *)(lVar8 + lVar11),auStack_2dc)
          ;
          lVar8 = -1;
          do {
            lVar8 = lVar8 + 1;
          } while (*(char *)((longlong)plStack_2e8 + lVar8) != '\0');
          uStack_2e0 = (undefined4)lVar8;
          pplVar19 = &plStack_2b8;
          pplVar18 = &plStack_2e8;
          puVar12 = &UNK_1807658a8;
        }
        lVar8 = lStack_340;
        uStack_1c0 = 0xffffffff;
        plStack_1c8 = (longlong *)0x0;
        uStack_280 = 0xffffffff;
        plStack_288 = (longlong *)0x0;
        uStack_250 = 0xffffffff;
        plStack_258 = (longlong *)0x0;
        uStack_1f0 = 0xffffffff;
        plStack_1f8 = (longlong *)0x0;
        uStack_190 = 0xffffffff;
        plStack_198 = (longlong *)0x0;
        plStack_168 = (longlong *)0x0;
        plStack_228 = (longlong *)0x0;
        plStack_138 = (longlong *)0x0;
        pplStack_350 = &plStack_198;
        pplStack_358 = &plStack_1f8;
        pplStack_360 = &plStack_258;
        pplStack_368 = &plStack_288;
        pplStack_370 = &plStack_1c8;
        pplStack_378 = &plStack_168;
        pplStack_380 = &plStack_228;
        pplStack_388 = &plStack_138;
        uStack_160 = 0xffffffff;
        uStack_220 = 0xffffffff;
        uStack_130 = 0xffffffff;
        FUN_18072b800(lStack_340,puVar12,pplVar18,pplVar19);
        iStack_348 = iStack_348 + 1;
        lVar11 = lVar11 + 8;
      } while (iStack_348 < *(int *)(puVar21 + 0x11));
    }
    pplStack_388 = (longlong **)0x2;
    FUN_180583b60(lVar8,*(longlong *)(lVar8 + 0x10) + -2,2,&UNK_1807658b4);
  }
  if (0 < *(int *)(puVar21 + 0x13)) {
    plStack_2e8 = alStack_308;
    if (0xf < uStack_2f0) {
      plStack_2e8 = (longlong *)CONCAT71(alStack_308[0]._1_7_,(undefined1)alStack_308[0]);
    }
    uStack_2e0 = (undefined4)uStack_2f8;
    iVar13 = 0;
    plStack_198 = (longlong *)0x0;
    uStack_190 = 0xffffffff;
    plStack_1f8 = (longlong *)0x0;
    uStack_1f0 = 0xffffffff;
    plStack_258 = (longlong *)0x0;
    uStack_250 = 0xffffffff;
    plStack_288 = (longlong *)0x0;
    uStack_280 = 0xffffffff;
    plStack_1c8 = (longlong *)0x0;
    uStack_1c0 = 0xffffffff;
    plStack_168 = (longlong *)0x0;
    uStack_160 = 0xffffffff;
    plStack_228 = (longlong *)0x0;
    uStack_220 = 0xffffffff;
    plStack_138 = (longlong *)0x0;
    uStack_130 = 0xffffffff;
    plStack_2b8 = (longlong *)0x0;
    uStack_2b0 = 0xffffffff;
    pplStack_350 = &plStack_198;
    pplStack_358 = &plStack_1f8;
    pplStack_360 = &plStack_258;
    pplStack_368 = &plStack_288;
    pplStack_370 = &plStack_1c8;
    pplStack_378 = &plStack_168;
    pplStack_380 = &plStack_228;
    pplStack_388 = &plStack_138;
    FUN_18072b800(lVar8,&UNK_180765890,&plStack_2e8,&plStack_2b8);
    if (0 < *(int *)(puVar21 + 0x13)) {
      lVar11 = 0;
      do {
        plVar5 = (longlong *)FUN_180700a50(&plStack_2e8,*(undefined8 *)(lVar11 + puVar21[0x14]));
        plStack_68 = plVar5;
        if (0xf < (ulonglong)plVar5[3]) {
          plStack_68 = (longlong *)*plVar5;
        }
        uStack_60 = (undefined4)plVar5[2];
        plStack_198 = (longlong *)0x0;
        uStack_190 = 0xffffffff;
        plStack_1f8 = (longlong *)0x0;
        uStack_1f0 = 0xffffffff;
        plStack_258 = (longlong *)0x0;
        uStack_250 = 0xffffffff;
        plStack_288 = (longlong *)0x0;
        uStack_280 = 0xffffffff;
        plStack_1c8 = (longlong *)0x0;
        uStack_1c0 = 0xffffffff;
        plStack_168 = (longlong *)0x0;
        uStack_160 = 0xffffffff;
        plStack_228 = (longlong *)0x0;
        uStack_220 = 0xffffffff;
        plStack_138 = (longlong *)0x0;
        uStack_130 = 0xffffffff;
        plStack_2b8 = (longlong *)0x0;
        uStack_2b0 = 0xffffffff;
        pplStack_350 = &plStack_198;
        pplStack_358 = &plStack_1f8;
        pplStack_360 = &plStack_258;
        pplStack_368 = &plStack_288;
        pplStack_370 = &plStack_1c8;
        pplStack_378 = &plStack_168;
        pplStack_380 = &plStack_228;
        pplStack_388 = &plStack_138;
        FUN_18072b800(lStack_340,&UNK_1807658b8,&plStack_68,&plStack_2b8);
        if (0xf < uStack_2d0) {
          func_0x000180745cac(plStack_2e8);
        }
        iVar13 = iVar13 + 1;
        lVar11 = lVar11 + 8;
        lVar8 = lStack_340;
      } while (iVar13 < *(int *)(puVar21 + 0x13));
    }
    pplStack_388 = (longlong **)0x2;
    FUN_180583b60(lVar8,*(longlong *)(lVar8 + 0x10) + -2,2,&UNK_1807658b4);
  }
  plStack_2b8 = alStack_308;
  if (0xf < uStack_2f0) {
    plStack_2b8 = (longlong *)CONCAT71(alStack_308[0]._1_7_,(undefined1)alStack_308[0]);
  }
  uStack_2b0 = (undefined4)uStack_2f8;
  plStack_68 = (longlong *)0x0;
  uStack_60 = 0xffffffff;
  plStack_198 = (longlong *)0x0;
  uStack_190 = 0xffffffff;
  plStack_1f8 = (longlong *)0x0;
  uStack_1f0 = 0xffffffff;
  plStack_258 = (longlong *)0x0;
  uStack_250 = 0xffffffff;
  plStack_288 = (longlong *)0x0;
  uStack_280 = 0xffffffff;
  plStack_1c8 = (longlong *)0x0;
  uStack_1c0 = 0xffffffff;
  plStack_168 = (longlong *)0x0;
  uStack_160 = 0xffffffff;
  plStack_228 = (longlong *)0x0;
  uStack_220 = 0xffffffff;
  plStack_138 = (longlong *)0x0;
  uStack_130 = 0xffffffff;
  pplStack_350 = &plStack_68;
  pplStack_358 = &plStack_198;
  pplStack_360 = &plStack_1f8;
  pplStack_368 = &plStack_258;
  pplStack_370 = &plStack_288;
  pplStack_378 = &plStack_1c8;
  pplStack_380 = &plStack_168;
  pplStack_388 = &plStack_228;
  FUN_18072b800(lVar8,&UNK_1807658c0,&plStack_2b8,&plStack_138);
  if ((acStack_108[0] != '\0') && (lStack_c0 != 0)) {
    uVar6 = FUN_1806d6330(acStack_108,&plStack_2e8,&uStack_d0);
    FUN_180581d00(lVar8,uVar6,0,0xffffffffffffffff);
    if (0xf < uStack_2d0) {
      func_0x000180745cac(plStack_2e8);
    }
  }
  cVar2 = *(char *)((longlong)puStack_338[1] + 0x19);
  plVar5 = (longlong *)puStack_338[1];
  while (cVar2 == '\0') {
    FUN_1807275d0(&puStack_338,plVar5[2]);
    plVar1 = (longlong *)*plVar5;
    func_0x000180745cac(plVar5);
    plVar5 = plVar1;
    cVar2 = *(char *)((longlong)plVar1 + 0x19);
  }
  puStack_338[1] = puStack_338;
  *puStack_338 = puStack_338;
  puStack_338[2] = puStack_338;
  uStack_330 = 0;
  func_0x000180745cac(puStack_338);
  if (0xf < uStack_78) {
    func_0x000180745cac(CONCAT71(uStack_8f,uStack_90));
  }
  puVar10 = puStack_a8;
  uStack_78 = 0xf;
  uStack_80 = 0;
  uStack_90 = 0;
  puVar21 = puStack_b0;
  if (puStack_b0 != (undefined8 *)0x0) {
    for (; puVar21 != puVar10; puVar21 = puVar21 + 4) {
      if (0xf < (ulonglong)puVar21[3]) {
        func_0x000180745cac(*puVar21);
      }
      puVar21[3] = 0xf;
      puVar21[2] = 0;
      *(undefined1 *)puVar21 = 0;
    }
    func_0x000180745cac(puStack_b0);
    puStack_b0 = (undefined8 *)0x0;
    puStack_a8 = (undefined8 *)0x0;
    uStack_a0 = 0;
  }
  if (0xf < uStack_b8) {
    func_0x000180745cac(CONCAT71(uStack_cf,uStack_d0));
  }
  uStack_b8 = 0xf;
  lStack_c0 = 0;
  uStack_d0 = 0;
  if (0xf < uStack_d8) {
    func_0x000180745cac(CONCAT71(uStack_ef,uStack_f0));
  }
  uStack_d8 = 0xf;
  uStack_e0 = 0;
  uStack_f0 = 0;
  if (0xf < uStack_2f0) {
    func_0x000180745cac(CONCAT71(alStack_308[0]._1_7_,(undefined1)alStack_308[0]));
  }
code_r0x0001806d263c:
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_3a8);
  return;
}

