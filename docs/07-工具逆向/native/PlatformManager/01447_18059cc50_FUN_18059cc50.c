
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18059cc50(longlong *param_1,int param_2,longlong *param_3,longlong *param_4,
                  undefined8 *param_5,int *param_6,undefined8 param_7,undefined8 param_8,
                  undefined8 param_9,longlong *param_10)

{
  longlong lVar1;
  longlong *plVar2;
  code *pcVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  int iVar7;
  undefined4 uVar8;
  undefined8 uVar9;
  int *piVar10;
  undefined8 *puVar11;
  longlong lVar12;
  longlong **pplVar13;
  undefined1 *puVar14;
  undefined8 uVar15;
  undefined8 *puVar16;
  longlong *plVar17;
  undefined8 **ppuVar18;
  longlong *plVar19;
  undefined8 *puVar20;
  int *piVar21;
  undefined8 *puVar22;
  longlong lVar23;
  undefined *puVar24;
  undefined8 extraout_XMM0_Qa;
  undefined8 extraout_XMM0_Qa_00;
  undefined8 extraout_XMM0_Qa_01;
  undefined8 extraout_XMM0_Qa_02;
  undefined8 extraout_XMM0_Qa_03;
  undefined1 auStack_3d8 [32];
  longlong lStack_3b8;
  longlong *plStack_3b0;
  int iStack_3a8;
  int aiStack_398 [2];
  int aiStack_390 [2];
  undefined8 *puStack_388;
  undefined1 uStack_380;
  undefined1 uStack_37f;
  undefined1 uStack_37e;
  undefined1 uStack_37d;
  undefined1 uStack_37c;
  undefined8 *puStack_378;
  longlong lStack_370;
  undefined8 *puStack_368;
  longlong lStack_360;
  longlong *plStack_358;
  longlong lStack_350;
  undefined8 *puStack_348;
  longlong lStack_340;
  undefined8 *puStack_338;
  longlong lStack_330;
  longlong *plStack_328;
  undefined8 uStack_320;
  undefined8 *puStack_318;
  undefined8 *puStack_310;
  undefined8 uStack_308;
  longlong *plStack_300;
  longlong *plStack_2f8;
  longlong *plStack_2f0;
  int iStack_2e8;
  undefined4 uStack_2e4;
  undefined4 auStack_2e0 [2];
  longlong *plStack_2d8;
  longlong *plStack_2d0;
  longlong *plStack_2c8;
  undefined8 uStack_2c0;
  longlong *plStack_2b8;
  longlong *plStack_2b0;
  undefined8 uStack_2a8;
  int *piStack_2a0;
  undefined8 uStack_298;
  undefined8 *puStack_290;
  undefined8 uStack_288;
  longlong alStack_280 [2];
  longlong lStack_270;
  undefined1 auStack_268 [8];
  undefined1 auStack_260 [8];
  undefined1 auStack_258 [8];
  undefined1 auStack_250 [8];
  undefined8 uStack_248;
  undefined1 auStack_240 [8];
  undefined1 auStack_238 [16];
  undefined8 uStack_228;
  undefined8 uStack_220;
  undefined1 uStack_218;
  undefined7 uStack_217;
  undefined8 uStack_208;
  ulonglong uStack_200;
  undefined1 uStack_1f8;
  undefined7 uStack_1f7;
  undefined8 uStack_1e8;
  ulonglong uStack_1e0;
  undefined1 uStack_1d8;
  undefined7 uStack_1d7;
  undefined8 uStack_1c8;
  ulonglong uStack_1c0;
  undefined1 uStack_1b8;
  undefined7 uStack_1b7;
  undefined8 uStack_1a8;
  ulonglong uStack_1a0;
  undefined8 uStack_198;
  undefined4 uStack_190;
  undefined4 uStack_18c;
  undefined4 uStack_188;
  undefined4 uStack_184;
  undefined1 auStack_180 [16];
  undefined8 uStack_170;
  undefined8 uStack_168;
  undefined1 auStack_160 [16];
  undefined8 uStack_150;
  undefined8 uStack_148;
  undefined1 auStack_140 [16];
  undefined8 uStack_130;
  undefined8 uStack_128;
  undefined1 auStack_120 [16];
  undefined8 uStack_110;
  undefined8 uStack_108;
  undefined1 auStack_100 [16];
  undefined8 uStack_f0;
  undefined8 uStack_e8;
  undefined8 auStack_d8 [3];
  ulonglong uStack_c0;
  undefined8 auStack_b8 [3];
  ulonglong uStack_a0;
  undefined8 auStack_98 [3];
  ulonglong uStack_80;
  undefined1 auStack_78 [32];
  ulonglong uStack_58;
  
  uStack_248 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_3d8;
  puStack_388 = param_5;
  uStack_2a8 = param_7;
  uStack_298 = param_8;
  uStack_288 = param_9;
  plStack_2d0 = param_10;
  aiStack_390[0] = param_2;
  plStack_2d8 = param_4;
  plStack_2b8 = param_3;
  plStack_2b0 = param_1;
  uVar9 = (**(code **)(*param_1 + 0x60))();
  FUN_1806985d0(uVar9,alStack_280,aiStack_390[0]);
  if (alStack_280[0] == 0) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar9 = FUN_18057a310();
      plStack_3b0 = (longlong *)CONCAT44(plStack_3b0._4_4_,aiStack_390[0]);
      lStack_3b8 = CONCAT44(lStack_3b8._4_4_,0x370);
      FUN_18057a4b0(uVar9,4,&UNK_1807cd248,&UNK_1807cd200);
    }
  }
  else {
    *param_6 = aiStack_390[0];
    piVar10 = (int *)FUN_1806560b0(alStack_280[0],auStack_98);
    piVar21 = param_6 + 2;
    uVar9 = extraout_XMM0_Qa;
    if (piVar21 != piVar10) {
      if (0xf < *(ulonglong *)(param_6 + 8)) {
        __3_YAXPEAX_Z(*(undefined8 *)piVar21);
      }
      param_6[8] = 0xf;
      param_6[9] = 0;
      param_6[6] = 0;
      param_6[7] = 0;
      *(undefined1 *)piVar21 = 0;
      uVar9 = FUN_180581c90(piVar21,piVar10);
    }
    if (0xf < uStack_80) {
      uVar9 = __3_YAXPEAX_Z(auStack_98[0]);
    }
    lStack_360 = 0;
    puVar11 = (undefined8 *)FUN_1805a1900(uVar9,0,0);
    lVar23 = alStack_280[0] + 0x1d8;
    uVar9 = extraout_XMM0_Qa_00;
    puStack_368 = puVar11;
    lStack_270 = lVar23;
    if (lVar23 != 0) {
      uVar9 = EnterCriticalSection(lVar23);
    }
    if (*(longlong *)(alStack_280[0] + 0x208) == 0) {
      if (lVar23 != 0) {
        uVar9 = LeaveCriticalSection(lVar23);
      }
    }
    else {
      uVar9 = FUN_1806583b0(&puStack_368,puVar11,**(undefined8 **)(alStack_280[0] + 0x200));
      if (lVar23 != 0) {
        uVar9 = LeaveCriticalSection(lVar23);
      }
      if ((lStack_360 != 0) &&
         (ppuVar18 = (undefined8 **)FUN_18059f600(param_8,aiStack_390), uVar9 = extraout_XMM0_Qa_01,
         ppuVar18 != &puStack_368)) {
        uVar9 = FUN_1805a2700(ppuVar18,*puStack_368,puStack_368);
      }
    }
    plStack_328 = (longlong *)0x0;
    uStack_320 = 0;
    plStack_328 = (longlong *)FUN_1805a18b0(uVar9,0,0);
    uVar9 = (**(code **)(*param_1 + 0x60))(param_1);
    FUN_18069a3d0(uVar9,aiStack_390[0],&plStack_328);
    uStack_37c = 0;
    FUN_1805a2180(&plStack_328,0);
    aiStack_398[0] = -1;
    uStack_168 = 0xf;
    uStack_170 = 0;
    auStack_180[0] = 0;
    uStack_148 = 0xf;
    uStack_150 = 0;
    auStack_160[0] = 0;
    uStack_128 = 0xf;
    uStack_130 = 0;
    auStack_140[0] = 0;
    uStack_108 = 0xf;
    uStack_110 = 0;
    auStack_120[0] = 0;
    uStack_e8 = 0xf;
    uStack_f0 = 0;
    auStack_100[0] = 0;
    uStack_198 = 0;
    uStack_190 = 0;
    uStack_184 = 0xffffffff;
    FUN_180577de0(auStack_180,&UNK_1807c90ad,0);
    FUN_180577de0(auStack_160,&UNK_1807c90ad,0);
    FUN_180577de0(auStack_140,&UNK_1807c90ad,0);
    FUN_180577de0(auStack_120,&UNK_1807c90ad,0);
    uStack_18c = 1;
    uStack_188 = 1;
    uVar9 = FUN_180577de0(auStack_100,&UNK_1807c90ad,0);
    puStack_348 = (undefined8 *)0x0;
    lStack_340 = 0;
    puStack_348 = (undefined8 *)FUN_1805a18b0(uVar9,0,0);
    puStack_338 = (undefined8 *)0x0;
    lStack_330 = 0;
    puStack_338 = (undefined8 *)FUN_1805a18b0(extraout_XMM0_Qa_02,0,0);
    puStack_378 = (undefined8 *)0x0;
    lStack_370 = 0;
    puStack_378 = (undefined8 *)FUN_1805a1950(&puStack_378,0,0);
    plStack_358 = (longlong *)0x0;
    lStack_350 = 0;
    plStack_358 = (longlong *)FUN_1805a18b0(extraout_XMM0_Qa_03,0,0);
    plVar17 = (longlong *)*plStack_328;
    plStack_2f0 = plVar17;
    if (plVar17 != plStack_328) {
      do {
        aiStack_398[0] = (int)plVar17[2];
        plStack_2f0 = plVar17;
        uVar9 = (**(code **)(*param_1 + 0x60))(param_1);
        uVar9 = FUN_1806985d0(uVar9,&plStack_300,aiStack_398[0]);
        plVar19 = plStack_2d0;
        plVar2 = plStack_300;
        if (plStack_300 == (longlong *)0x0) {
          cVar5 = FUN_18057a5b0(4);
          if (cVar5 != '\0') {
            uVar9 = FUN_18057a310();
            plStack_3b0 = (longlong *)CONCAT44(plStack_3b0._4_4_,aiStack_398[0]);
            lStack_3b8 = CONCAT44(lStack_3b8._4_4_,0x390);
            FUN_18057a4b0(uVar9,4,&UNK_1807cd220,&UNK_1807cd200);
          }
          plVar17 = plStack_2f8;
          if (plStack_2f8 != (longlong *)0x0) {
            LOCK();
            plVar2 = plStack_2f8 + 1;
            lVar23 = *plVar2;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            if ((int)lVar23 == 1) {
              (**(code **)*plStack_2f8)(plStack_2f8);
              LOCK();
              piVar10 = (int *)((longlong)plVar17 + 0xc);
              iVar6 = *piVar10;
              *piVar10 = *piVar10 + -1;
              UNLOCK();
              if (iVar6 == 1) {
                (**(code **)(*plStack_2f8 + 8))();
              }
            }
          }
          break;
        }
        lVar23 = *plStack_2d0;
        lVar12 = FUN_1805a39d0(uVar9,lVar23,*(undefined8 *)(lVar23 + 8),&plStack_300);
        lVar1 = plVar19[1];
        if (lVar1 == 0x7fffffffffffffe) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          pcVar3 = (code *)swi(3);
          (*pcVar3)();
          return;
        }
        plVar19[1] = lVar1 + 1;
        *(longlong *)(lVar23 + 8) = lVar12;
        **(longlong **)(lVar12 + 8) = lVar12;
        iVar6 = (**(code **)(*plVar2 + 0x68))(plVar2);
        uStack_198 = 0;
        uStack_190 = 0;
        uStack_184 = 0xffffffff;
        iStack_2e8 = iVar6;
        FUN_180577de0(auStack_180,&UNK_1807c90ad,0);
        FUN_180577de0(auStack_160,&UNK_1807c90ad,0);
        FUN_180577de0(auStack_140,&UNK_1807c90ad,0);
        FUN_180577de0(auStack_120,&UNK_1807c90ad,0);
        uStack_18c = 1;
        uStack_188 = 1;
        FUN_180577de0(auStack_100,&UNK_1807c90ad,0);
        uVar9 = (**(code **)(*plVar2 + 0x80))(plVar2,&uStack_198);
        plVar19 = plStack_2b8;
        lVar23 = *plStack_2b8;
        lVar12 = FUN_1805a3050(uVar9,lVar23,*(undefined8 *)(lVar23 + 8),&uStack_198);
        lVar1 = plVar19[1];
        if (lVar1 == 0x147ae147ae147ad) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          pcVar3 = (code *)swi(3);
          (*pcVar3)();
          return;
        }
        plVar19[1] = lVar1 + 1;
        *(longlong *)(lVar23 + 8) = lVar12;
        **(longlong **)(lVar12 + 8) = lVar12;
        if (aiStack_390[0] == aiStack_398[0]) {
code_r0x00018059d2c5:
          (**(code **)(*plVar2 + 0xa8))(plVar2,&puStack_378);
          puStack_318 = (undefined8 *)0x0;
          puStack_310 = (undefined8 *)0x0;
          uStack_308 = 0;
          puVar11 = (undefined8 *)*puStack_378;
          if (puVar11 != puStack_378) {
            do {
              __Orphan_all__Container_base0_std__QEAAXXZ(&puStack_318);
              puVar22 = puStack_310;
              for (puVar16 = puStack_318; puVar16 != puVar22; puVar16 = puVar16 + 4) {
                if (0xf < (ulonglong)puVar16[3]) {
                  __3_YAXPEAX_Z(*puVar16);
                }
                puVar16[3] = 0xf;
                puVar16[2] = 0;
                *(undefined1 *)puVar16 = 0;
              }
              plVar17 = puVar11 + 2;
              plVar19 = plVar17;
              if (0xf < (ulonglong)puVar11[5]) {
                plVar19 = (longlong *)*plVar17;
              }
              uStack_1a0 = 0xf;
              uStack_1a8 = 0;
              uStack_1b8 = 0;
              lVar23 = 0;
              if ((char)*plVar19 != '\0') {
                lVar23 = -1;
                do {
                  lVar23 = lVar23 + 1;
                } while (*(char *)((longlong)plVar19 + lVar23) != '\0');
              }
              puStack_310 = puStack_318;
              FUN_180577de0(&uStack_1b8,plVar19,lVar23);
              FUN_18058cf50(&uStack_1b8,&UNK_1807cd240,&puStack_318);
              if (0xf < uStack_1a0) {
                __3_YAXPEAX_Z(CONCAT71(uStack_1b7,uStack_1b8));
              }
              if ((ulonglong)((longlong)puStack_310 - (longlong)puStack_318 >> 5) < 8) {
                cVar5 = FUN_18057a5b0(4);
                if (cVar5 != '\0') {
                  if (0xf < (ulonglong)puVar11[5]) {
                    plVar17 = (longlong *)*plVar17;
                  }
                  uVar9 = FUN_18057a310();
                  lStack_3b8 = CONCAT44(lStack_3b8._4_4_,0x3c2);
                  plStack_3b0 = plVar17;
                  FUN_18057a4b0(uVar9,4,&UNK_1807cd2b0,&UNK_1807cd200);
                }
              }
              else {
                puVar16 = puStack_318 + 0x10;
                if (0xf < (ulonglong)puStack_318[0x13]) {
                  puVar16 = (undefined8 *)*puVar16;
                }
                iVar6 = atoi(puVar16);
                if (iVar6 == 0) {
                  puVar16 = puStack_318 + 8;
                  if (0xf < (ulonglong)puStack_318[0xb]) {
                    puVar16 = (undefined8 *)*puVar16;
                  }
                  iVar7 = atoi(puVar16);
                  if (iVar7 == 990000) goto code_r0x00018059d4ca;
                  for (plVar19 = (longlong *)*plStack_328; plVar19 != plStack_328;
                      plVar19 = (longlong *)*plVar19) {
                    if (iVar7 == (int)plVar19[2]) goto code_r0x00018059d4ca;
                  }
                  cVar5 = FUN_18057a5b0(3);
                  param_5 = puStack_388;
                  if (cVar5 == '\0') goto code_r0x00018059d58f;
                  if (0xf < (ulonglong)puVar11[5]) {
                    plVar17 = (longlong *)*plVar17;
                  }
                  uVar9 = FUN_18057a310();
                  lStack_3b8 = CONCAT44(lStack_3b8._4_4_,0x3ce);
                  puVar24 = &UNK_1807cd270;
                  plStack_3b0 = plVar17;
                  iStack_3a8 = iVar7;
code_r0x00018059d580:
                  FUN_18057a4b0(uVar9,3,puVar24,&UNK_1807cd200);
                  param_5 = puStack_388;
                }
                else {
code_r0x00018059d4ca:
                  puVar16 = puStack_318 + 0x1c;
                  if (0xf < (ulonglong)puStack_318[0x1f]) {
                    puVar16 = (undefined8 *)*puVar16;
                  }
                  iVar7 = atoi(puVar16);
                  if ((iVar6 == 0) && (iVar7 == 0)) {
                    puVar16 = puStack_318 + 0x14;
                    if (0xf < (ulonglong)puStack_318[0x17]) {
                      puVar16 = (undefined8 *)*puVar16;
                    }
                    iVar6 = atoi(puVar16);
                    for (plVar19 = (longlong *)*plStack_328; plVar19 != plStack_328;
                        plVar19 = (longlong *)*plVar19) {
                      if (iVar6 == (int)plVar19[2]) goto code_r0x00018059d56e;
                    }
                    cVar5 = FUN_18057a5b0(3);
                    param_5 = puStack_388;
                    if (cVar5 != '\0') {
                      if (0xf < (ulonglong)puVar11[5]) {
                        plVar17 = (longlong *)*plVar17;
                      }
                      uVar9 = FUN_18057a310();
                      lStack_3b8 = CONCAT44(lStack_3b8._4_4_,0x3db);
                      puVar24 = &UNK_1807cd2f0;
                      plStack_3b0 = plVar17;
                      iStack_3a8 = iVar6;
                      goto code_r0x00018059d580;
                    }
                  }
                  else {
code_r0x00018059d56e:
                    param_5 = puStack_388;
                    FUN_18059f1d0(puStack_388,plVar17);
                  }
                }
              }
code_r0x00018059d58f:
              puVar11 = (undefined8 *)*puVar11;
              plVar17 = plStack_2f0;
              iVar6 = iStack_2e8;
            } while (puVar11 != puStack_378);
          }
          FUN_18059f930(&puStack_318);
        }
        else {
          (**(code **)(*plVar2 + 0xd8))(plVar2,&puStack_348);
          (**(code **)(*plVar2 + 0xe0))(plVar2,&puStack_338);
          plVar19 = plStack_2d8;
          if ((lStack_340 != 0) || (lStack_330 != 0)) {
            puVar11 = (undefined8 *)*plStack_2d8;
            cVar5 = *(char *)((longlong)puVar11[1] + 0x19);
            puVar16 = puVar11;
            puVar22 = (undefined8 *)puVar11[1];
            while (cVar5 == '\0') {
              if (*(int *)(puVar22 + 4) < aiStack_398[0]) {
                puVar20 = (undefined8 *)puVar22[2];
                puVar22 = puVar16;
              }
              else {
                puVar20 = (undefined8 *)*puVar22;
              }
              puVar16 = puVar22;
              puVar22 = puVar20;
              cVar5 = *(char *)((longlong)puVar20 + 0x19);
            }
            if ((puVar16 == puVar11) || (aiStack_398[0] < *(int *)(puVar16 + 4))) {
              piStack_2a0 = aiStack_398;
              lStack_3b8 = FUN_1805a30b0(plStack_2d8,puVar22,&piStack_2a0);
              FUN_1805a3150(plVar19,&puStack_290,puVar16,lStack_3b8 + 0x20);
              puVar16 = puStack_290;
            }
            if ((undefined8 **)(puVar16 + 5) != &puStack_348) {
              FUN_1805a2030(puVar16 + 5,*puStack_348,puStack_348);
            }
            if ((undefined8 **)(puVar16 + 7) != &puStack_338) {
              FUN_1805a2030(puVar16 + 7,*puStack_338,puStack_338);
            }
          }
          if (aiStack_390[0] == aiStack_398[0]) goto code_r0x00018059d2c5;
          (**(code **)(*plVar2 + 0xa8))(plVar2,&puStack_378);
          if (lStack_370 != 0) {
            FUN_1805a2a90(param_5,*param_5,*puStack_378);
          }
        }
        if (iVar6 == 0x14) {
          plVar19 = (longlong *)*plStack_358;
          *plStack_358 = (longlong)plStack_358;
          plStack_358[1] = (longlong)plStack_358;
          lStack_350 = 0;
          if (plVar19 != plStack_358) {
            do {
              plVar19 = (longlong *)*plVar19;
              __3_YAXPEAX_Z();
            } while (plVar19 != plStack_358);
          }
          (**(code **)(*plVar2 + 0x128))(plVar2,&plStack_358);
          if ((lStack_350 != 0) &&
             (pplVar13 = (longlong **)FUN_18059f550(uStack_2a8,aiStack_398),
             pplVar13 != &plStack_358)) {
            FUN_1805a2030(pplVar13,*plStack_358,plStack_358);
          }
          uStack_200 = 0xf;
          uStack_208 = 0;
          uStack_218 = 0;
          uStack_1e0 = 0xf;
          uStack_1e8 = 0;
          uStack_1f8 = 0;
          uStack_1c0 = 0xf;
          uStack_1c8 = 0;
          uStack_1d8 = 0;
          uStack_228 = _UNK_1807ee880;
          uStack_220 = _UNK_1807ee888;
          plStack_2c8 = (longlong *)0x0;
          uStack_2c0 = 0;
          plStack_2c8 = (longlong *)FUN_18058c5d0(_UNK_1807ee880,0,0);
          (**(code **)(*plVar2 + 0x150))(plVar2,&plStack_2c8);
          plVar4 = plStack_2c8;
          plVar19 = plStack_300;
          for (plVar2 = (longlong *)*plStack_2c8; plVar2 != plVar4; plVar2 = (longlong *)*plVar2) {
            uVar8 = (**(code **)(*plVar19 + 0x58))(plVar19);
            uStack_220 = CONCAT44(0x14,uVar8);
            uVar8 = (**(code **)(*(longlong *)plVar2[2] + 0x58))();
            uStack_228 = CONCAT44(uStack_228._4_4_,uVar8);
            uVar8 = (**(code **)(*(longlong *)plVar2[2] + 0x68))();
            uStack_228 = CONCAT44(uVar8,(undefined4)uStack_228);
            auStack_2e0[0] = 2;
            puVar14 = (undefined1 *)
                      (**(code **)(*(longlong *)plVar2[2] + 0x78))
                                ((longlong *)plVar2[2],auStack_b8,auStack_2e0);
            if (&uStack_218 != puVar14) {
              if (0xf < uStack_200) {
                __3_YAXPEAX_Z(CONCAT71(uStack_217,uStack_218));
              }
              uStack_200 = 0xf;
              uStack_208 = 0;
              uStack_218 = 0;
              FUN_180581c90(&uStack_218,puVar14);
            }
            if (0xf < uStack_a0) {
              __3_YAXPEAX_Z(auStack_b8[0]);
            }
            puVar14 = (undefined1 *)
                      (**(code **)(*(longlong *)plVar2[2] + 0x100))
                                ((longlong *)plVar2[2],auStack_d8);
            if (&uStack_1f8 != puVar14) {
              if (0xf < uStack_1e0) {
                __3_YAXPEAX_Z(CONCAT71(uStack_1f7,uStack_1f8));
              }
              uStack_1e0 = 0xf;
              uStack_1e8 = 0;
              uStack_1f8 = 0;
              FUN_180581c90(&uStack_1f8,puVar14);
            }
            if (0xf < uStack_c0) {
              __3_YAXPEAX_Z(auStack_d8[0]);
            }
            puVar14 = (undefined1 *)FUN_1806560b0(plVar2[2],auStack_78);
            if (&uStack_1d8 != puVar14) {
              if (0xf < uStack_1c0) {
                __3_YAXPEAX_Z(CONCAT71(uStack_1d7,uStack_1d8));
              }
              uStack_1c0 = 0xf;
              uStack_1c8 = 0;
              uStack_1d8 = 0;
              uVar9 = func_0x000180578340(&uStack_37e,&uStack_37d);
              uVar15 = func_0x000180578340(&uStack_37f,&uStack_380);
              cVar5 = func_0x0001805764a0(uVar15,uVar9);
              if (cVar5 == '\0') {
                puVar11 = (undefined8 *)func_0x0001805820a0(puVar14,auStack_268);
                puVar16 = (undefined8 *)func_0x000180582080(puVar14,auStack_238);
                FUN_180583750(&uStack_1d8,*puVar16,*puVar11);
              }
              else {
                uVar9 = func_0x000180578340(puVar14);
                FUN_180581c90(&uStack_1d8,uVar9);
              }
            }
            FUN_180577d70(auStack_78);
            FUN_18059f6b0(uStack_288,&uStack_228);
            plVar17 = (longlong *)func_0x00018058c510(plVar2 + 2);
            (**(code **)(*plVar17 + 0xd8))(plVar17,&puStack_348);
            plVar17 = (longlong *)func_0x00018058c510(plVar2 + 2);
            (**(code **)(*plVar17 + 0xe0))(plVar17,&puStack_338);
            cVar5 = func_0x00018059ef70(&puStack_348);
            if ((cVar5 == '\0') || (cVar5 = func_0x00018059ef70(&puStack_338), cVar5 == '\0')) {
              plVar17 = (longlong *)func_0x00018058c510(plVar2 + 2);
              uStack_2e4 = (**(code **)(*plVar17 + 0x58))(plVar17);
              uVar9 = FUN_18059f490(plStack_2d8,&uStack_2e4);
              FUN_18059dd20(uVar9,&puStack_348);
            }
            plVar17 = (longlong *)func_0x00018058c510(plVar2 + 2);
            (**(code **)(*plVar17 + 0xa8))(plVar17,&puStack_378);
            cVar5 = func_0x00018059ef70(&puStack_378);
            param_5 = puStack_388;
            if (cVar5 == '\0') {
              puVar11 = (undefined8 *)func_0x000180596540(puStack_388,auStack_250);
              uVar9 = *puVar11;
              plVar17 = (longlong *)func_0x000180596540(&puStack_378,auStack_258);
              puVar11 = (undefined8 *)func_0x000180596530(&puStack_378,auStack_240);
              param_5 = puStack_388;
              lStack_3b8 = *plVar17;
              FUN_1805a1f00(puStack_388,auStack_260,uVar9,*puVar11);
            }
            FUN_18059f720(plStack_2d0,plVar2 + 2);
            plVar17 = plStack_2f0;
          }
          FUN_18058c520(&plStack_2c8);
          FUN_18059dd70(&uStack_228);
        }
        FUN_18059f090(&puStack_368);
        uVar9 = func_0x00018058c510(&plStack_300);
        FUN_180657e90(uVar9,&puStack_368);
        cVar5 = func_0x00018059ef70(&puStack_368);
        if ((cVar5 == '\0') &&
           (ppuVar18 = (undefined8 **)FUN_18059f600(uStack_298,aiStack_398),
           ppuVar18 != &puStack_368)) {
          FUN_18059f070(ppuVar18,&puStack_368);
        }
        FUN_1805819f0(&plStack_300);
        plVar17 = (longlong *)*plVar17;
        param_1 = plStack_2b0;
        plStack_2f0 = plVar17;
      } while (plVar17 != plStack_328);
    }
    FUN_18059eef0(&plStack_358);
    FUN_18059f1b0(&puStack_378);
    FUN_18059dc80(&puStack_348);
    FUN_18059dba0(&uStack_198);
    FUN_18059eef0(&plStack_328);
    FUN_18059f050(&puStack_368);
  }
  FUN_1805819f0(alStack_280);
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_3d8);
  return;
}

