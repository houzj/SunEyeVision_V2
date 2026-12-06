
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180659ca0(undefined8 param_1,char *param_2,undefined4 param_3,undefined8 param_4)

{
  int *piVar1;
  ulonglong uVar2;
  undefined1 *puVar3;
  char cVar4;
  undefined4 uVar5;
  int iVar6;
  uint uVar7;
  int iVar8;
  uint uVar9;
  int iVar10;
  undefined4 uVar11;
  undefined8 uVar12;
  undefined8 *puVar13;
  longlong lVar14;
  ulonglong uVar15;
  longlong lVar16;
  longlong lVar17;
  undefined8 *puVar18;
  longlong *plVar19;
  longlong *plVar20;
  char *pcVar21;
  ulonglong uVar22;
  undefined *puVar23;
  ulonglong uVar24;
  bool bVar25;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined1 auStack_528 [32];
  longlong *plStack_508;
  undefined8 uStack_500;
  undefined1 *puStack_4f8;
  undefined1 *puStack_4f0;
  longlong lStack_4e8;
  undefined1 *puStack_4d8;
  undefined4 uStack_4c8;
  undefined4 uStack_4c4;
  int iStack_4c0;
  int iStack_4bc;
  longlong lStack_4b8;
  undefined *puStack_4b0;
  longlong lStack_4a8;
  longlong *plStack_4a0;
  longlong lStack_498;
  longlong alStack_490 [3];
  undefined8 *puStack_478;
  longlong lStack_470;
  undefined8 uStack_468;
  longlong lStack_460;
  undefined *puStack_458;
  code *pcStack_450;
  undefined1 uStack_448;
  undefined8 uStack_440;
  longlong alStack_438 [2];
  ulonglong uStack_428;
  ulonglong uStack_420;
  undefined *puStack_418;
  undefined8 uStack_410;
  undefined8 uStack_408;
  longlong lStack_400;
  undefined8 *puStack_3f8;
  undefined1 uStack_3f0;
  undefined7 uStack_3ef;
  undefined8 uStack_3e0;
  ulonglong uStack_3d8;
  char cStack_3d0;
  undefined7 uStack_3cf;
  longlong lStack_3c0;
  ulonglong uStack_3b8;
  undefined1 uStack_3b0;
  undefined7 uStack_3af;
  undefined8 uStack_3a0;
  ulonglong uStack_398;
  undefined1 uStack_390;
  undefined7 uStack_38f;
  undefined8 uStack_380;
  ulonglong uStack_378;
  undefined4 auStack_368 [2];
  undefined4 uStack_360;
  int iStack_35c;
  undefined4 uStack_358;
  int iStack_354;
  undefined1 auStack_350 [32];
  undefined1 auStack_330 [96];
  undefined1 auStack_2d0 [40];
  undefined8 auStack_2a8 [3];
  ulonglong uStack_290;
  undefined1 uStack_288;
  undefined8 uStack_287;
  undefined8 uStack_27f;
  undefined8 uStack_277;
  undefined8 uStack_26f;
  undefined8 uStack_267;
  undefined8 uStack_25f;
  undefined8 uStack_257;
  undefined4 uStack_24f;
  undefined2 uStack_24b;
  undefined1 uStack_249;
  char acStack_248 [512];
  ulonglong uStack_48;
  
  uStack_440 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_528;
  lStack_4b8 = CONCAT44(lStack_4b8._4_4_,param_3);
  puStack_478 = (undefined8 *)0x0;
  lStack_470 = 0;
  lVar14 = 0;
  uStack_468 = 0;
  uStack_378 = 0xf;
  uStack_380 = 0;
  uStack_390 = 0;
  if (*param_2 != '\0') {
    lVar14 = -1;
    do {
      lVar14 = lVar14 + 1;
    } while (param_2[lVar14] != '\0');
  }
  alStack_490[2] = param_4;
  FUN_180577de0(&uStack_390,param_2,lVar14);
  FUN_18058cf50(&uStack_390,&UNK_1807cc60c,&puStack_478);
  if (0xf < uStack_378) {
    __3_YAXPEAX_Z(CONCAT71(uStack_38f,uStack_390));
  }
  puVar13 = puStack_478;
  if ((ulonglong)(lStack_470 - (longlong)puStack_478 >> 5) < 6) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar12 = FUN_18057a310();
      plStack_508 = (longlong *)CONCAT44(plStack_508._4_4_,0x13e);
      FUN_18057a4b0(uVar12,4,&UNK_1807e6590,&UNK_1807e66b0);
    }
    goto code_r0x00018065aaad;
  }
  puVar18 = puStack_478;
  if (0xf < (ulonglong)puStack_478[3]) {
    puVar18 = (undefined8 *)*puStack_478;
  }
  uVar5 = atoi(puVar18);
  if ((ulonglong)puVar13[7] < 0x10) {
    puVar18 = puVar13 + 4;
  }
  else {
    puVar18 = (undefined8 *)puVar13[4];
  }
  uStack_4c8 = uVar5;
  iVar6 = atoi(puVar18);
  uStack_420 = 0xf;
  uStack_428 = 0;
  alStack_438[0]._0_1_ = 0;
  iStack_4c0 = iVar6;
  FUN_180577f30(alStack_438,puVar13 + 8,0,0xffffffffffffffff);
  if ((ulonglong)puVar13[0xf] < 0x10) {
    puVar18 = puVar13 + 0xc;
  }
  else {
    puVar18 = (undefined8 *)puVar13[0xc];
  }
  uVar7 = atoi(puVar18);
  uVar24 = (ulonglong)uVar7;
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    plVar20 = alStack_438;
    if (0xf < uStack_420) {
      plVar20 = (longlong *)CONCAT71(alStack_438[0]._1_7_,(undefined1)alStack_438[0]);
    }
    uVar12 = FUN_18057a310();
    puStack_4f8 = (undefined1 *)CONCAT44(puStack_4f8._4_4_,iVar6);
    uStack_500 = (undefined1 *)CONCAT44(uStack_500._4_4_,uVar5);
    plStack_508 = (longlong *)CONCAT44(plStack_508._4_4_,0x145);
    puStack_4f0 = (undefined1 *)plVar20;
    FUN_18057a4b0(uVar12,2,&UNK_1807e65b0,&UNK_1807e66b0);
  }
  iStack_4bc = 1;
  lStack_4a8 = 0;
  plStack_4a0 = (longlong *)0x0;
  uStack_4c4 = 0;
  plStack_508 = &lStack_4a8;
  iVar8 = FUN_1806599c0(0,uVar5,&iStack_4bc,&uStack_4c4);
  if (iVar8 == 0) {
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    cVar4 = FUN_1806982f0(0x1808f6a10,iVar6);
    if (cVar4 == '\0') {
      uStack_3b8 = 0xf;
      lStack_3c0 = 0;
      cStack_3d0 = '\0';
      if ((ulonglong)puVar13[0x13] < 0x10) {
        puVar18 = puVar13 + 0x10;
      }
      else {
        puVar18 = (undefined8 *)puVar13[0x10];
      }
      iVar6 = atoi(puVar18);
      if (iVar6 == 2) {
        iVar6 = FUN_18058b450(puVar13 + 0x14,&cStack_3d0);
        if (iVar6 == 0) {
          pcVar21 = &cStack_3d0;
          lVar14 = lStack_3c0;
          uVar5 = extraout_XMM0_Da_00;
          if (0xf < uStack_3b8) {
            pcVar21 = (char *)CONCAT71(uStack_3cf,cStack_3d0);
          }
          goto code_r0x00018065a053;
        }
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 != '\0') {
          uVar12 = FUN_18057a310();
          plStack_508 = (longlong *)CONCAT44(plStack_508._4_4_,0x163);
          FUN_18057a4b0(uVar12,4,&UNK_1807e6768,&UNK_1807e66b0);
        }
      }
      else {
        lVar14 = puVar13[0x12] + puVar13[0xe] + puVar13[10] + puVar13[2] + 5 + puVar13[6];
        pcVar21 = param_2 + lVar14;
        lVar14 = (int)lStack_4b8 - lVar14;
        uVar5 = extraout_XMM0_Da;
code_r0x00018065a053:
        puStack_418 = &UNK_1807c6120;
        uStack_410 = 0;
        if (lRam000000018085ce38 != 2) {
          puStack_458 = &UNK_180761e68;
          pcStack_450 = FUN_1806ef5c0;
          uStack_448 = 0;
          FUN_1806c0250(0x18085ce38,&puStack_458);
          uVar5 = func_0x0001806e5570(&puStack_458);
        }
        uStack_408 = 0;
        lStack_400 = 0;
        puStack_3f8 = puRam000000018085ce30;
        iVar8 = FUN_180658eb0(uVar5,pcVar21,lVar14,&puStack_418);
        lVar14 = lStack_400;
        uVar15 = uStack_428;
        iVar6 = iStack_4c0;
        lVar16 = lRam0000000180879170;
        if (iVar8 == 0) {
          lVar17 = lStack_400;
          if (lStack_400 == 0) {
            lVar17 = *(longlong *)(lRam0000000180879170 + 0x18);
          }
          if (iStack_4c0 == *(int *)(lVar17 + 0x18)) {
            lVar17 = lStack_400;
            if (lStack_400 == 0) {
              lVar17 = *(longlong *)(lRam0000000180879170 + 0x18);
            }
            plVar20 = *(longlong **)(lVar17 + 0x28);
            uVar2 = plVar20[2];
            if (0xf < (ulonglong)plVar20[3]) {
              plVar20 = (longlong *)*plVar20;
            }
            plVar19 = alStack_438;
            if (0xf < uStack_420) {
              plVar19 = (longlong *)CONCAT71(alStack_438[0]._1_7_,(undefined1)alStack_438[0]);
            }
            uVar22 = uVar2;
            if (uStack_428 < uVar2) {
              uVar22 = uStack_428;
            }
            uVar9 = 0;
            if (uVar22 != 0) {
              uVar9 = func_0x00018074660a(plVar19,plVar20);
            }
            if (uVar9 == 0) {
              if (uVar15 < uVar2) {
                uVar9 = 0xffffffff;
              }
              else {
                uVar9 = (uint)(uVar15 != uVar2);
              }
            }
            if (uVar9 != 0) goto code_r0x00018065a1a0;
          }
          else {
code_r0x00018065a1a0:
            cVar4 = FUN_18057a5b0(3);
            lVar14 = lStack_400;
            lVar16 = lRam0000000180879170;
            if (cVar4 != '\0') {
              if (lStack_400 == 0) {
                lVar14 = *(longlong *)(lRam0000000180879170 + 0x18);
              }
              plVar20 = *(longlong **)(lVar14 + 0x28);
              if (0xf < (ulonglong)plVar20[3]) {
                plVar20 = (longlong *)*plVar20;
              }
              plVar19 = alStack_438;
              if (0xf < uStack_420) {
                plVar19 = (longlong *)CONCAT71(alStack_438[0]._1_7_,(undefined1)alStack_438[0]);
              }
              lVar14 = lStack_400;
              if (lStack_400 == 0) {
                lVar14 = *(longlong *)(lRam0000000180879170 + 0x18);
              }
              uVar5 = *(undefined4 *)(lVar14 + 0x18);
              uVar12 = FUN_18057a310();
              puStack_4f8 = (undefined1 *)CONCAT44(puStack_4f8._4_4_,uVar5);
              uStack_500 = (undefined1 *)CONCAT44(uStack_500._4_4_,iVar6);
              plStack_508 = (longlong *)CONCAT44(plStack_508._4_4_,0x17d);
              puStack_4f0 = (undefined1 *)plVar19;
              lStack_4e8 = (longlong)plVar20;
              FUN_18057a4b0(uVar12,3,&UNK_1807e67a8,&UNK_1807e66b0);
              lVar14 = lStack_400;
              lVar16 = lRam0000000180879170;
            }
          }
          iVar8 = iStack_4bc;
          puStack_4b0 = &UNK_1807ea4f0;
          if (lVar14 == 0) {
            lVar14 = *(longlong *)(lVar16 + 0x18);
          }
          if (*(int *)(lVar14 + 0x1c) - 3U < 6) {
            cVar4 = FUN_18069f130(&puStack_4b0,alStack_438);
            if (cVar4 == '\0') {
code_r0x00018065a2f4:
              lStack_460 = GetTickCount64();
              if (uVar7 == 0) {
                uVar24 = 3000;
              }
              else {
                if (uVar7 < 0x7531) {
                  if (uVar7 < 0xbb9) goto code_r0x00018065a32c;
                }
                else {
                  uVar7 = 30000;
                }
                uVar24 = (ulonglong)(uVar7 - 200);
              }
code_r0x00018065a32c:
              uStack_398 = 0xf;
              uStack_3a0 = 0;
              uStack_3b0 = 0;
              FUN_180577de0(&uStack_3b0,&UNK_1807c90ad,0);
              lVar14 = lStack_400;
              if (lStack_400 == 0) {
                lVar14 = *(longlong *)(lRam0000000180879170 + 0x18);
              }
              puVar3 = *(undefined1 **)(lVar14 + 0x30);
              plVar20 = alStack_438;
              if (0xf < uStack_420) {
                plVar20 = (longlong *)CONCAT71(alStack_438[0]._1_7_,(undefined1)alStack_438[0]);
              }
              lVar14 = lStack_400;
              if (lStack_400 == 0) {
                lVar14 = *(longlong *)(lRam0000000180879170 + 0x18);
              }
              plVar19 = *(longlong **)(lVar14 + 0x20);
              if (0xf < (ulonglong)plVar19[3]) {
                plVar19 = (longlong *)*plVar19;
              }
              uVar12 = FUN_1805d32d0();
              uVar5 = uStack_4c4;
              puStack_4d8 = &uStack_3b0;
              lStack_4e8 = CONCAT44(lStack_4e8._4_4_,uStack_4c8);
              puStack_4f0 = (undefined1 *)CONCAT44(puStack_4f0._4_4_,iVar8);
              puStack_4f8 = (undefined1 *)CONCAT71(puStack_4f8._1_7_,iVar8 == 0x14);
              plStack_508 = plVar20;
              uStack_500 = puVar3;
              iVar10 = FUN_1805f1da0(uVar12,uStack_4c4,iVar6,plVar19);
              if (iVar10 == 0) {
                lStack_498 = 0;
                lStack_4b8 = 0;
                uStack_288 = 0;
                uStack_287 = 0;
                uStack_27f = 0;
                uStack_277 = 0;
                uStack_26f = 0;
                uStack_267 = 0;
                uStack_25f = 0;
                uStack_257 = 0;
                uStack_24f = 0;
                uStack_24b = 0;
                uStack_249 = 0;
                GetCurrentProcessId();
                puVar13 = (undefined8 *)FUN_18058f9c0(auStack_2a8);
                uVar11 = GetCurrentProcessId();
                if (0xf < (ulonglong)puVar13[3]) {
                  puVar13 = (undefined8 *)*puVar13;
                }
                uStack_500 = (undefined1 *)CONCAT44(uStack_500._4_4_,uVar11);
                plStack_508 = (longlong *)&UNK_1807e6730;
                _snprintf(&uStack_288,0x3f,&UNK_1807cbcd8,puVar13);
                if (0xf < uStack_290) {
                  __3_YAXPEAX_Z(auStack_2a8[0]);
                }
                FUN_1805971d0(auStack_368);
                iStack_354 = iVar6;
                uStack_360 = uVar5;
                lVar14 = lStack_400;
                if (lStack_400 == 0) {
                  lVar14 = *(longlong *)(lRam0000000180879170 + 0x18);
                }
                auStack_368[0] = *(undefined4 *)(lVar14 + 0x1c);
                uStack_358 = 1;
                lVar14 = lStack_400;
                if (lStack_400 == 0) {
                  lVar14 = *(longlong *)(lRam0000000180879170 + 0x18);
                }
                iStack_35c = *(int *)(lVar14 + 0x40);
                FUN_180577f30(auStack_330,alStack_438,0,0xffffffffffffffff);
                lVar14 = lStack_400;
                if (lStack_400 == 0) {
                  lVar14 = *(longlong *)(lRam0000000180879170 + 0x18);
                }
                if (auStack_350 != *(undefined1 **)(lVar14 + 0x20)) {
                  FUN_180577f30(auStack_350,*(undefined1 **)(lVar14 + 0x20),0,0xffffffffffffffff);
                }
                lVar14 = lStack_400;
                if (lStack_400 == 0) {
                  lVar14 = *(longlong *)(lRam0000000180879170 + 0x18);
                }
                if (auStack_2d0 != *(undefined1 **)(lVar14 + 0x30)) {
                  FUN_180577f30(auStack_2d0,*(undefined1 **)(lVar14 + 0x30),0,0xffffffffffffffff);
                }
                lVar14 = FUN_1805d32d0();
                iVar10 = FUN_180697dc0(lVar14 + 0x7d490,auStack_368);
                if (iVar10 == 0) {
                  bVar25 = iStack_35c != 0;
                  uVar12 = FUN_1805d32d0();
                  iVar10 = FUN_1805e6ed0(uVar12,iVar6,bVar25,1);
                  if (iVar10 != 0) {
                    cVar4 = FUN_18057a5b0(4);
                    if (cVar4 != '\0') {
                      uVar12 = FUN_18057a310();
                      plStack_508 = (longlong *)CONCAT44(plStack_508._4_4_,0x1c0);
                      puVar23 = &UNK_1807e6748;
                      goto code_r0x00018065a601;
                    }
                    goto code_r0x00018065a616;
                  }
                  puVar13 = puStack_3f8;
                  if (0xf < (ulonglong)puStack_3f8[3]) {
                    puVar13 = (undefined8 *)*puStack_3f8;
                  }
                  plStack_508 = &lStack_4b8;
                  iVar10 = FUN_18058b5b0(puVar13,puStack_3f8[2],&uStack_288,&lStack_498);
                  if (iVar10 == 0) {
                    lVar14 = GetTickCount64();
                    uVar15 = lVar14 - lStack_460;
                    if (uVar15 < uVar24) {
                      uVar12 = FUN_1805d32d0();
                      plStack_508 = (longlong *)
                                    CONCAT44(plStack_508._4_4_,(int)uVar24 - (int)uVar15);
                      iVar10 = FUN_1805e2130(uVar12,iVar6,&UNK_1807e6908,&uStack_288);
                      if (iVar10 == 0) {
                        lVar14 = lStack_400;
                        if (lStack_400 == 0) {
                          lVar14 = *(longlong *)(lRam0000000180879170 + 0x18);
                        }
                        if ((*(uint *)(lVar14 + 0x10) >> 6 & 1) != 0) {
                          lVar14 = FUN_180571780(&puStack_418);
                          *(uint *)(lVar14 + 0x10) = *(uint *)(lVar14 + 0x10) & 0xffffffbf;
                          uVar12 = *(undefined8 *)(lVar14 + 0x38);
                          *(undefined8 *)(lVar14 + 0x38) = 0;
                          uVar5 = FUN_1806b0d40();
                          iVar10 = FUN_1806b1700(uVar5,iVar6,uVar12);
                          if (iVar10 != 0) {
                            cVar4 = FUN_18057a5b0(4);
                            if (cVar4 != '\0') {
                              uVar12 = FUN_18057a310();
                              uStack_500 = (undefined1 *)CONCAT44(uStack_500._4_4_,iVar10);
                              plStack_508 = (longlong *)CONCAT44(plStack_508._4_4_,0x1e3);
                              FUN_18057a4b0(uVar12,4,&UNK_1807e6810,&UNK_1807e66b0);
                            }
                            goto code_r0x00018065a9bc;
                          }
                        }
                        lVar14 = 0;
                        uVar5 = FUN_1806a3820(lStack_4a8,iVar6);
                        if (iVar8 == 0x14) {
                          alStack_490[1] = 0;
                          lVar16 = FUN_1805a18b0(uVar5,0,0);
                          alStack_490[0] = lVar16;
                          lVar17 = FUN_1805a2b50(extraout_XMM0_Da_01,lVar16,
                                                 *(undefined8 *)(lVar16 + 8),&iStack_4c0);
                          alStack_490[1] = 1;
                          *(longlong *)(lVar16 + 8) = lVar17;
                          **(longlong **)(lVar17 + 8) = lVar17;
                          uVar12 = FUN_1805d32d0();
                          iVar10 = FUN_1805ec5a0(uVar12,uStack_4c8,alStack_490);
                          if (iVar10 != 0) {
                            FUN_18059eef0(alStack_490);
                            goto code_r0x00018065a9bc;
                          }
                          FUN_18059eef0(alStack_490);
                        }
                        uStack_3d8 = 0xf;
                        uStack_3e0 = 0;
                        uStack_3f0 = 0;
                        lVar16 = lStack_400;
                        if (lStack_400 == 0) {
                          lVar16 = *(longlong *)(lRam0000000180879170 + 0x18);
                        }
                        uVar5 = *(undefined4 *)(lVar16 + 0x1c);
                        lVar16 = lStack_400;
                        if (lStack_400 == 0) {
                          lVar16 = *(longlong *)(lRam0000000180879170 + 0x18);
                        }
                        if (&uStack_3f0 != *(undefined1 **)(lVar16 + 0x20)) {
                          FUN_180577f30(&uStack_3f0,*(undefined1 **)(lVar16 + 0x20),0,
                                        0xffffffffffffffff);
                        }
                        uVar24 = uStack_3d8;
                        acStack_248[0] = '\0';
                        func_0x000180746610(acStack_248 + 1,0,0x1ff);
                        puStack_4f8 = (undefined1 *)alStack_438;
                        if (0xf < uStack_420) {
                          puStack_4f8 = (undefined1 *)
                                        CONCAT71(alStack_438[0]._1_7_,(undefined1)alStack_438[0]);
                        }
                        uStack_500 = &uStack_3f0;
                        if (0xf < uVar24) {
                          uStack_500 = (undefined1 *)CONCAT71(uStack_3ef,uStack_3f0);
                        }
                        plStack_508 = (longlong *)CONCAT44(plStack_508._4_4_,uVar5);
                        _snprintf(acStack_248,0x1ff,&UNK_1807e02b8,iVar6);
                        if (acStack_248[0] != '\0') {
                          lVar16 = -1;
                          do {
                            lVar14 = lVar16 + 1;
                            lVar17 = lVar16 + 1;
                            lVar16 = lVar14;
                          } while (acStack_248[lVar17] != '\0');
                        }
                        FUN_180577de0(alStack_490[2],acStack_248,lVar14);
                        if (0xf < uStack_3d8) {
                          __3_YAXPEAX_Z(CONCAT71(uStack_3ef,uStack_3f0));
                        }
                        uStack_3d8 = 0xf;
                        uStack_3e0 = 0;
                        uStack_3f0 = 0;
                      }
                      else {
                        cVar4 = FUN_18057a5b0(4);
                        if (cVar4 != '\0') {
                          uVar12 = FUN_18057a310();
                          uStack_500 = (undefined1 *)CONCAT44(uStack_500._4_4_,iVar10);
                          plStack_508 = (longlong *)CONCAT44(plStack_508._4_4_,0x1da);
                          FUN_18057a4b0(uVar12,4,&UNK_1807e6920,&UNK_1807e66b0);
                        }
                      }
                    }
                    else {
                      cVar4 = FUN_18057a5b0(4);
                      if (cVar4 != '\0') {
                        uVar12 = FUN_18057a310();
                        uStack_500 = (undefined1 *)CONCAT44(uStack_500._4_4_,(int)uVar24);
                        plStack_508 = (longlong *)CONCAT44(plStack_508._4_4_,0x1d0);
                        FUN_18057a4b0(uVar12,4,&UNK_1807e68e0,&UNK_1807e66b0);
                      }
                      iVar10 = -0x1ffffff7;
                    }
                  }
                  else {
                    cVar4 = FUN_18057a5b0(4);
                    if (cVar4 != '\0') {
                      uVar12 = FUN_18057a310();
                      plStack_508 = (longlong *)CONCAT44(plStack_508._4_4_,0x1c8);
                      FUN_18057a4b0(uVar12,4,&UNK_1807e68b8,&UNK_1807e66b0);
                    }
                  }
code_r0x00018065a9bc:
                  FUN_18059dba0(auStack_368);
                  if (lStack_4b8 != 0) {
                    UnmapViewOfFile();
                  }
                  if (lStack_498 != 0) {
                    CloseHandle();
                  }
                }
                else {
                  cVar4 = FUN_18057a5b0(4);
                  if (cVar4 != '\0') {
                    uVar12 = FUN_18057a310();
                    plStack_508 = (longlong *)CONCAT44(plStack_508._4_4_,0x1b6);
                    puVar23 = &UNK_1807d68a8;
code_r0x00018065a601:
                    FUN_18057a4b0(uVar12,4,puVar23,&UNK_1807e66b0);
                  }
code_r0x00018065a616:
                  FUN_18059dba0(auStack_368);
                }
                if (iVar10 != 0) {
                  uVar12 = FUN_1805d32d0();
                  FUN_1805e53f0(uVar12,iVar6);
                }
              }
              else {
                cVar4 = FUN_18057a5b0(4);
                if (cVar4 != '\0') {
                  uVar12 = FUN_18057a310();
                  plStack_508 = (longlong *)CONCAT44(plStack_508._4_4_,0x19e);
                  FUN_18057a4b0(uVar12,4,&UNK_1807e6708,&UNK_1807e66b0);
                }
              }
              if (0xf < uStack_398) {
                __3_YAXPEAX_Z(CONCAT71(uStack_3af,uStack_3b0));
              }
              uStack_398 = 0xf;
              uStack_3a0 = 0;
              uStack_3b0 = 0;
            }
            else {
              cVar4 = FUN_18057a5b0(4);
              if (cVar4 != '\0') {
                uVar12 = FUN_18057a310();
                plStack_508 = (longlong *)CONCAT44(plStack_508._4_4_,0x186);
                puVar23 = &UNK_1807e67e0;
code_r0x00018065a2d3:
                uStack_500 = (undefined1 *)CONCAT44(uStack_500._4_4_,iVar6);
                FUN_18057a4b0(uVar12,4,puVar23,&UNK_1807e66b0);
              }
            }
          }
          else {
            cVar4 = FUN_18069cab0(&puStack_4b0,iStack_4bc,uStack_4c8,alStack_438);
            if (cVar4 == '\0') goto code_r0x00018065a2f4;
            cVar4 = FUN_18057a5b0(4);
            if (cVar4 != '\0') {
              uVar12 = FUN_18057a310();
              plStack_508 = (longlong *)CONCAT44(plStack_508._4_4_,0x18e);
              puVar23 = &UNK_1807e66e0;
              goto code_r0x00018065a2d3;
            }
          }
          puStack_4b0 = &UNK_1807ea080;
        }
        else {
          cVar4 = FUN_18057a5b0(4);
          if (cVar4 != '\0') {
            uVar12 = FUN_18057a310();
            plStack_508 = (longlong *)CONCAT44(plStack_508._4_4_,0x178);
            FUN_18057a4b0(uVar12,4,&UNK_1807e6788,&UNK_1807e66b0);
          }
        }
        FUN_180574f00(&puStack_418);
      }
      if (0xf < uStack_3b8) {
        __3_YAXPEAX_Z(CONCAT71(uStack_3cf,cStack_3d0));
      }
      uStack_3b8 = 0xf;
      lStack_3c0 = 0;
      cStack_3d0 = '\0';
    }
    else {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar12 = FUN_18057a310();
        uStack_500 = (undefined1 *)CONCAT44(uStack_500._4_4_,iVar6);
        plStack_508 = (longlong *)CONCAT44(plStack_508._4_4_,0x155);
        FUN_18057a4b0(uVar12,4,&UNK_1807e6608,&UNK_1807e66b0);
      }
    }
  }
  else {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar12 = FUN_18057a310();
      plStack_508 = (longlong *)CONCAT44(plStack_508._4_4_,0x14e);
      FUN_18057a4b0(uVar12,4,&UNK_1807e65f0,&UNK_1807e66b0);
    }
  }
  plVar20 = plStack_4a0;
  if (plStack_4a0 != (longlong *)0x0) {
    LOCK();
    plVar19 = plStack_4a0 + 1;
    *(int *)plVar19 = (int)*plVar19 + -1;
    UNLOCK();
    if ((int)*plVar19 == 0) {
      (**(code **)*plStack_4a0)(plStack_4a0);
      LOCK();
      piVar1 = (int *)((longlong)plVar20 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plStack_4a0 + 8))();
      }
    }
  }
  if (0xf < uStack_420) {
    __3_YAXPEAX_Z(CONCAT71(alStack_438[0]._1_7_,(undefined1)alStack_438[0]));
  }
  uStack_420 = 0xf;
  uStack_428 = 0;
  alStack_438[0]._0_1_ = 0;
code_r0x00018065aaad:
  FUN_18059f930(&puStack_478);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_528);
  return;
}

