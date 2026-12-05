
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18061ec80(undefined8 param_1,longlong *param_2,undefined8 param_3)

{
  longlong *plVar1;
  int *piVar2;
  char *pcVar3;
  int iVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  longlong lVar7;
  char cVar8;
  undefined4 uVar9;
  int iVar10;
  undefined8 uVar11;
  undefined8 ******ppppppuVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  longlong lVar15;
  undefined *puVar16;
  longlong lVar17;
  longlong lVar18;
  undefined8 uVar19;
  undefined4 uVar20;
  undefined1 auStack_3b8 [32];
  undefined8 *****pppppuStack_398;
  undefined8 *****pppppuStack_390;
  longlong lStack_388;
  undefined8 *****pppppuStack_380;
  undefined4 uStack_378;
  undefined8 uStack_370;
  undefined8 *puStack_368;
  undefined8 uStack_360;
  longlong lStack_358;
  longlong *plStack_350;
  undefined4 uStack_348;
  undefined4 uStack_344;
  longlong lStack_340;
  longlong *plStack_338;
  undefined4 auStack_330 [2];
  longlong lStack_328;
  undefined8 uStack_320;
  undefined8 *****apppppuStack_318 [2];
  undefined8 ****ppppuStack_308;
  undefined8 ****ppppuStack_300;
  undefined8 *****apppppuStack_2f8 [2];
  undefined8 ****ppppuStack_2e8;
  undefined8 ****ppppuStack_2e0;
  undefined8 *****apppppuStack_2d8 [2];
  undefined8 ****ppppuStack_2c8;
  undefined8 ****ppppuStack_2c0;
  undefined8 auStack_2b8 [3];
  ulonglong uStack_2a0;
  undefined8 auStack_298 [3];
  ulonglong uStack_280;
  undefined8 auStack_278 [3];
  ulonglong uStack_260;
  char cStack_258;
  undefined8 uStack_257;
  undefined8 uStack_24f;
  undefined8 uStack_247;
  undefined4 uStack_23f;
  undefined2 uStack_23b;
  undefined1 uStack_239;
  char acStack_238 [512];
  ulonglong uStack_38;
  
  uStack_320 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_3b8;
  uStack_370 = param_3;
  cVar8 = FUN_18057a5b0(2);
  if (cVar8 != '\0') {
    uVar11 = FUN_18057a310();
    pppppuStack_398 = (undefined8 *****)CONCAT44(pppppuStack_398._4_4_,0xf70);
    FUN_18057a4b0(uVar11,2,&UNK_1807dfdb0,&UNK_1807dfde8);
  }
  lVar15 = 0;
  uVar9 = 0;
  lVar18 = *param_2;
  if ((param_2[1] - lVar18 & 0xffffffffffffffe0U) == 0x40) {
    puVar13 = (undefined8 *)(lVar18 + 0x20);
    if (0xf < *(ulonglong *)(lVar18 + 0x38)) {
      puVar13 = (undefined8 *)*puVar13;
    }
    uVar9 = atoi(puVar13);
    uStack_378 = uVar9;
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805dd580(0x180879580,&lStack_340,uVar9);
    if (lStack_340 != 0) {
      FUN_180577de0(param_3,&UNK_1807d8b24,3);
      ppppuStack_2c0 = (undefined8 *****)0xf;
      ppppuStack_2c8 = (undefined8 *****)0x0;
      apppppuStack_2d8[0] = (undefined8 *****)((ulonglong)apppppuStack_2d8[0] & 0xffffffffffffff00);
      FUN_180577de0(apppppuStack_2d8,&UNK_1807c90ad,0);
      ppppuStack_2e0 = (undefined8 *****)0xf;
      ppppuStack_2e8 = (undefined8 *****)0x0;
      apppppuStack_2f8[0] = (undefined8 *****)((ulonglong)apppppuStack_2f8[0] & 0xffffffffffffff00);
      FUN_180577de0(apppppuStack_2f8,&UNK_1807c90ad,0);
      ppppuStack_300 = (undefined8 *****)0xf;
      ppppuStack_308 = (undefined8 *****)0x0;
      apppppuStack_318[0] = (undefined8 *****)((ulonglong)apppppuStack_318[0] & 0xffffffffffffff00);
      FUN_180577de0(apppppuStack_318,&UNK_1807c90ad,0);
      acStack_238[0] = '\0';
      uVar20 = func_0x000180746610(acStack_238 + 1,0,0x1ff);
      uStack_360 = 0;
      puVar13 = (undefined8 *)FUN_18058c5d0(uVar20,0,0);
      puStack_368 = puVar13;
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      FUN_1805dd580(0x180879580,&lStack_358,uVar9);
      if (lStack_358 == 0) {
        cVar8 = FUN_18057a5b0(4);
        plVar6 = plStack_350;
        if (cVar8 != '\0') {
          uVar11 = FUN_18057a310();
          pppppuStack_390 = (undefined8 *****)CONCAT44(pppppuStack_390._4_4_,uVar9);
          pppppuStack_398 = (undefined8 *****)CONCAT44(pppppuStack_398._4_4_,0x631);
          FUN_18057a4b0(uVar11,4,&UNK_1807d6278,&UNK_1807d62b0);
          plVar6 = plStack_350;
        }
      }
      else {
        lVar18 = lStack_358 + 0x238;
        lStack_328 = lVar18;
        if (lVar18 != 0) {
          EnterCriticalSection(lVar18);
        }
        if ((uRam000000018087957c & 1) == 0) {
          uRam000000018087957c = uRam000000018087957c | 1;
          FUN_1805d2e40();
          FUN_180745c88(&UNK_18075ec30);
        }
        iVar10 = FUN_18069a5e0(0x1808f6a10,lStack_358 + 0x228,&puStack_368);
        if (lVar18 != 0) {
          LeaveCriticalSection(lVar18);
        }
        puVar13 = puStack_368;
        plVar6 = plStack_350;
        if ((iVar10 != 0) &&
           (cVar8 = FUN_18057a5b0(4), puVar13 = puStack_368, plVar6 = plStack_350, cVar8 != '\0')) {
          uVar11 = FUN_18057a310();
          pppppuStack_390 = (undefined8 *****)CONCAT44(pppppuStack_390._4_4_,uVar9);
          pppppuStack_398 = (undefined8 *****)CONCAT44(pppppuStack_398._4_4_,0x638);
          FUN_18057a4b0(uVar11,4,&UNK_1807d6240,&UNK_1807d62b0);
          puVar13 = puStack_368;
          plVar6 = plStack_350;
        }
      }
      if (plVar6 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar6 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        puVar13 = puStack_368;
        if ((int)*plVar1 == 0) {
          plStack_350 = plVar6;
          (**(code **)*plVar6)(plVar6);
          LOCK();
          piVar2 = (int *)((longlong)plVar6 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          puVar13 = puStack_368;
          if (*piVar2 == 0) {
            (**(code **)(*plStack_350 + 8))();
            puVar13 = puStack_368;
          }
        }
      }
      for (puVar14 = (undefined8 *)*puVar13; puVar14 != puVar13; puVar14 = (undefined8 *)*puVar14) {
        uVar20 = (**(code **)(*(longlong *)puVar14[2] + 0x58))();
        uStack_348 = 2;
        ppppppuVar12 = (undefined8 ******)
                       (**(code **)(*(longlong *)puVar14[2] + 0x78))
                                 ((longlong *)puVar14[2],auStack_2b8,&uStack_348);
        if (apppppuStack_2d8 != ppppppuVar12) {
          if ((undefined8 *****)0xf < ppppuStack_2c0) {
            __3_YAXPEAX_Z(apppppuStack_2d8[0]);
          }
          ppppuStack_2c0 = (undefined8 ****)0xf;
          ppppuStack_2c8 = (undefined8 ****)0x0;
          apppppuStack_2d8[0] =
               (undefined8 *****)((ulonglong)apppppuStack_2d8[0] & 0xffffffffffffff00);
          if (ppppppuVar12[3] < (undefined8 *****)0x10) {
            if (ppppppuVar12[2] != (undefined8 *****)0xffffffffffffffff) {
              memmove(apppppuStack_2d8,ppppppuVar12);
            }
          }
          else {
            apppppuStack_2d8[0] = *ppppppuVar12;
            *ppppppuVar12 = (undefined8 *****)0x0;
          }
          ppppuStack_2c8 = ppppppuVar12[2];
          ppppuStack_2c0 = ppppppuVar12[3];
          ppppppuVar12[3] = (undefined8 *****)0xf;
          ppppppuVar12[2] = (undefined8 *****)0x0;
          *(undefined1 *)ppppppuVar12 = 0;
        }
        if (0xf < uStack_2a0) {
          __3_YAXPEAX_Z(auStack_2b8[0]);
        }
        uStack_344 = 1;
        ppppppuVar12 = (undefined8 ******)
                       (**(code **)(*(longlong *)puVar14[2] + 0x78))
                                 ((longlong *)puVar14[2],auStack_298,&uStack_344);
        if (apppppuStack_2f8 != ppppppuVar12) {
          if ((undefined8 *****)0xf < ppppuStack_2e0) {
            __3_YAXPEAX_Z(apppppuStack_2f8[0]);
          }
          ppppuStack_2e0 = (undefined8 ****)0xf;
          ppppuStack_2e8 = (undefined8 ****)0x0;
          apppppuStack_2f8[0] =
               (undefined8 *****)((ulonglong)apppppuStack_2f8[0] & 0xffffffffffffff00);
          if (ppppppuVar12[3] < (undefined8 *****)0x10) {
            if (ppppppuVar12[2] != (undefined8 *****)0xffffffffffffffff) {
              memmove(apppppuStack_2f8,ppppppuVar12);
            }
          }
          else {
            apppppuStack_2f8[0] = *ppppppuVar12;
            *ppppppuVar12 = (undefined8 *****)0x0;
          }
          ppppuStack_2e8 = ppppppuVar12[2];
          ppppuStack_2e0 = ppppppuVar12[3];
          ppppppuVar12[3] = (undefined8 *****)0xf;
          ppppppuVar12[2] = (undefined8 *****)0x0;
          *(undefined1 *)ppppppuVar12 = 0;
        }
        if (0xf < uStack_280) {
          __3_YAXPEAX_Z(auStack_298[0]);
        }
        auStack_330[0] = 3;
        ppppppuVar12 = (undefined8 ******)
                       (**(code **)(*(longlong *)puVar14[2] + 0x78))
                                 ((longlong *)puVar14[2],auStack_278,auStack_330);
        if (apppppuStack_318 != ppppppuVar12) {
          if ((undefined8 *****)0xf < ppppuStack_300) {
            __3_YAXPEAX_Z(apppppuStack_318[0]);
          }
          ppppuStack_300 = (undefined8 ****)0xf;
          ppppuStack_308 = (undefined8 ****)0x0;
          apppppuStack_318[0] =
               (undefined8 *****)((ulonglong)apppppuStack_318[0] & 0xffffffffffffff00);
          if (ppppppuVar12[3] < (undefined8 *****)0x10) {
            if (ppppppuVar12[2] != (undefined8 *****)0xffffffffffffffff) {
              memmove(apppppuStack_318,ppppppuVar12);
            }
          }
          else {
            apppppuStack_318[0] = *ppppppuVar12;
            *ppppppuVar12 = (undefined8 *****)0x0;
          }
          ppppuStack_308 = ppppppuVar12[2];
          ppppuStack_300 = ppppppuVar12[3];
          ppppppuVar12[3] = (undefined8 *****)0xf;
          ppppppuVar12[2] = (undefined8 *****)0x0;
          *(undefined1 *)ppppppuVar12 = 0;
        }
        if (0xf < uStack_260) {
          __3_YAXPEAX_Z(auStack_278[0]);
        }
        puVar16 = &UNK_1807dfd28;
        if ((undefined8 *)*puVar13 != puVar14) {
          puVar16 = &UNK_1807dfd18;
        }
        pppppuStack_380 = apppppuStack_318;
        if ((undefined8 *****)0xf < ppppuStack_300) {
          pppppuStack_380 = apppppuStack_318[0];
        }
        pppppuStack_390 = apppppuStack_2f8;
        if ((undefined8 *****)0xf < ppppuStack_2e0) {
          pppppuStack_390 = apppppuStack_2f8[0];
        }
        lStack_388 = CONCAT44(lStack_388._4_4_,uVar9);
        pppppuStack_398 = apppppuStack_2d8;
        if ((undefined8 *****)0xf < ppppuStack_2c0) {
          pppppuStack_398 = apppppuStack_2d8[0];
        }
        _snprintf(acStack_238,0x1ff,puVar16,uVar20);
        lVar18 = lVar15;
        if (acStack_238[0] != '\0') {
          lVar17 = -1;
          do {
            lVar7 = lVar17 + 1;
            lVar18 = lVar17 + 1;
            lVar17 = lVar17 + 1;
          } while (acStack_238[lVar7] != '\0');
        }
        FUN_180581e20(uStack_370,acStack_238,lVar18);
      }
      puVar14 = (undefined8 *)*puVar13;
      *puVar13 = puVar13;
      puVar13[1] = puVar13;
      if (puVar14 != puVar13) {
        do {
          puVar5 = (undefined8 *)*puVar14;
          plVar6 = (longlong *)puVar14[3];
          if (plVar6 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar6 + 1;
            lVar18 = *plVar1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            puVar13 = puStack_368;
            if ((int)lVar18 == 1) {
              (**(code **)*plVar6)(plVar6);
              LOCK();
              piVar2 = (int *)((longlong)plVar6 + 0xc);
              iVar10 = *piVar2;
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              puVar13 = puStack_368;
              if (iVar10 == 1) {
                (**(code **)(*plVar6 + 8))(plVar6);
                puVar13 = puStack_368;
              }
            }
          }
          __3_YAXPEAX_Z(puVar14);
          puVar14 = puVar5;
        } while (puVar5 != puVar13);
      }
      __3_YAXPEAX_Z(puVar13);
      if ((undefined8 *****)0xf < ppppuStack_300) {
        __3_YAXPEAX_Z(apppppuStack_318[0]);
      }
      ppppuStack_300 = (undefined8 ****)0xf;
      ppppuStack_308 = (undefined8 ****)0x0;
      apppppuStack_318[0] = (undefined8 *****)((ulonglong)apppppuStack_318[0] & 0xffffffffffffff00);
      if ((undefined8 *****)0xf < ppppuStack_2e0) {
        __3_YAXPEAX_Z(apppppuStack_2f8[0]);
      }
      ppppuStack_2e0 = (undefined8 ****)0xf;
      ppppuStack_2e8 = (undefined8 ****)0x0;
      apppppuStack_2f8[0] = (undefined8 *****)((ulonglong)apppppuStack_2f8[0] & 0xffffffffffffff00);
      if ((undefined8 *****)0xf < ppppuStack_2c0) {
        __3_YAXPEAX_Z(apppppuStack_2d8[0]);
      }
      plVar6 = plStack_338;
      ppppuStack_2c0 = (undefined8 ****)0xf;
      ppppuStack_2c8 = (undefined8 ****)0x0;
      apppppuStack_2d8[0] = (undefined8 *****)((ulonglong)apppppuStack_2d8[0] & 0xffffffffffffff00);
      uVar9 = uStack_378;
      if (plStack_338 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_338 + 1;
        lVar18 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar18 == 1) {
          (**(code **)*plStack_338)(plStack_338);
          LOCK();
          piVar2 = (int *)((longlong)plVar6 + 0xc);
          iVar10 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          uVar9 = uStack_378;
          if (iVar10 == 1) {
            (**(code **)(*plStack_338 + 8))();
            uVar9 = uStack_378;
          }
        }
      }
      goto code_r0x00018061f78b;
    }
    cVar8 = FUN_18057a5b0(4);
    if (cVar8 != '\0') {
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        lRam0000000180879368 = 0;
        plRam0000000180879370 = (longlong *)0x0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      pppppuStack_390 = (undefined8 *****)CONCAT44(pppppuStack_390._4_4_,uVar9);
      pppppuStack_398 = (undefined8 *****)CONCAT44(pppppuStack_398._4_4_,0xf7d);
      FUN_18057a4b0(0x180879360,4,&UNK_1807dfd78,&UNK_1807dfde8);
    }
    plVar6 = plStack_338;
    uVar19 = 0xe0000316;
    uVar11 = param_3;
    uVar9 = uStack_378;
    if (plStack_338 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_338 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      uVar11 = param_3;
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_338)(plStack_338);
        LOCK();
        piVar2 = (int *)((longlong)plVar6 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        uVar11 = uStack_370;
        uVar9 = uStack_378;
        if (*piVar2 == 0) {
          (**(code **)(*plStack_338 + 8))();
          uVar11 = uStack_370;
          uVar9 = uStack_378;
        }
      }
    }
  }
  else {
    uVar19 = 0xe0000109;
    if ((uRam00000001808793b0 & 1) == 0) {
      uRam00000001808793b0 = uRam00000001808793b0 | 1;
      uRam0000000180879360 = 1;
      lRam0000000180879368 = 0;
      plRam0000000180879370 = (longlong *)0x0;
      uRam0000000180879378 = 0;
      uRam0000000180879380 = 0;
      uRam0000000180879388 = 0;
      uRam0000000180879390 = 0;
      uRam0000000180879398 = 0;
      uRam00000001808793a0 = 0;
      FUN_180745c88(&UNK_18075e4e0);
    }
    plVar6 = plRam0000000180879370;
    lVar18 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar18 == 0) {
      uVar11 = uStack_370;
      if (plVar6 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar6 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar6)(plVar6);
          LOCK();
          piVar2 = (int *)((longlong)plVar6 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          uVar11 = uStack_370;
          if (*piVar2 == 0) {
            (**(code **)(*plVar6 + 8))(plVar6);
            uVar11 = uStack_370;
          }
        }
      }
    }
    else {
      iVar10 = *(int *)(lVar18 + 0x40);
      if (plVar6 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar6 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar6)(plVar6);
          LOCK();
          piVar2 = (int *)((longlong)plVar6 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar6 + 8))(plVar6);
          }
        }
      }
      uVar11 = uStack_370;
      if (iVar10 < 5) {
        lVar18 = param_2[1];
        lVar17 = *param_2;
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          lRam0000000180879368 = 0;
          plRam0000000180879370 = (longlong *)0x0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        pppppuStack_390 = (undefined8 *****)CONCAT44(pppppuStack_390._4_4_,2);
        pppppuStack_398 = (undefined8 *****)CONCAT44(pppppuStack_398._4_4_,0xf76);
        lStack_388 = lVar18 - lVar17 >> 5;
        FUN_18057a4b0(0x180879360,4,&UNK_1807deda0,&UNK_1807dfde8);
        uVar11 = uStack_370;
        uVar9 = 0;
      }
    }
  }
  cStack_258 = '\0';
  uStack_257 = 0;
  uStack_24f = 0;
  uStack_247 = 0;
  uStack_23f = 0;
  uStack_23b = 0;
  uStack_239 = 0;
  _snprintf(&cStack_258,0x1f,&UNK_1807d7c04,uVar19);
  if (cStack_258 != '\0') {
    lVar18 = -1;
    do {
      lVar15 = lVar18 + 1;
      pcVar3 = (char *)((longlong)&uStack_257 + lVar18);
      lVar18 = lVar15;
    } while (*pcVar3 != '\0');
  }
  FUN_180577de0(uVar11,&cStack_258,lVar15);
code_r0x00018061f78b:
  if ((uRam00000001808793b0 & 1) == 0) {
    uRam00000001808793b0 = uRam00000001808793b0 | 1;
    uRam0000000180879360 = 1;
    lRam0000000180879368 = 0;
    plRam0000000180879370 = (longlong *)0x0;
    uRam0000000180879378 = 0;
    uRam0000000180879380 = 0;
    uRam0000000180879388 = 0;
    uRam0000000180879390 = 0;
    uRam0000000180879398 = 0;
    uRam00000001808793a0 = 0;
    FUN_180745c88(&UNK_18075e4e0);
  }
  plVar6 = plRam0000000180879370;
  lVar18 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar18 == 0) {
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar6 + 1;
      lVar18 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar18 == 1) {
        (**(code **)*plVar6)(plVar6);
        LOCK();
        piVar2 = (int *)((longlong)plVar6 + 0xc);
        iVar10 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar10 == 1) {
          (**(code **)(*plVar6 + 8))(plVar6);
        }
      }
    }
  }
  else {
    iVar10 = *(int *)(lVar18 + 0x40);
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar6 + 1;
      lVar18 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar18 == 1) {
        (**(code **)*plVar6)(plVar6);
        LOCK();
        piVar2 = (int *)((longlong)plVar6 + 0xc);
        iVar4 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar4 == 1) {
          (**(code **)(*plVar6 + 8))(plVar6);
        }
      }
    }
    if (iVar10 < 3) {
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        lRam0000000180879368 = 0;
        plRam0000000180879370 = (longlong *)0x0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      pppppuStack_390 = (undefined8 *****)CONCAT44(pppppuStack_390._4_4_,uVar9);
      pppppuStack_398 = (undefined8 *****)CONCAT44(pppppuStack_398._4_4_,0xfb5);
      FUN_18057a4b0(0x180879360,2,&UNK_1807dfea8,&UNK_1807dfde8);
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_3b8);
  return;
}

