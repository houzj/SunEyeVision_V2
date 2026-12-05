
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805c0260(undefined8 param_1,longlong *param_2,longlong *param_3,longlong *param_4)

{
  int *piVar1;
  undefined4 uVar2;
  longlong lVar3;
  char cVar4;
  int iVar5;
  int iVar6;
  undefined8 uVar7;
  undefined8 **ppuVar8;
  longlong *plVar9;
  longlong lVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  longlong *plVar15;
  undefined8 *puVar16;
  undefined8 *puVar17;
  ulonglong uVar18;
  longlong *plVar19;
  longlong lVar20;
  ulonglong uVar21;
  undefined1 auStack_378 [32];
  undefined4 uStack_358;
  longlong *plStack_350;
  longlong *plStack_348;
  undefined4 uStack_338;
  longlong *plStack_330;
  undefined8 *puStack_328;
  undefined8 *puStack_320;
  undefined8 uStack_318;
  longlong *plStack_310;
  undefined8 *puStack_308;
  undefined8 *puStack_300;
  undefined8 *puStack_2f8;
  undefined8 *puStack_2f0;
  longlong *plStack_2e8;
  undefined8 *puStack_2e0;
  undefined8 *puStack_2d8;
  undefined8 uStack_2d0;
  undefined4 uStack_2c8;
  undefined4 uStack_2c4;
  undefined1 uStack_2c0;
  undefined7 uStack_2bf;
  undefined8 uStack_2b0;
  ulonglong uStack_2a8;
  longlong alStack_2a0 [2];
  undefined8 uStack_290;
  ulonglong uStack_288;
  undefined8 auStack_280 [2];
  undefined8 uStack_270;
  ulonglong uStack_268;
  undefined1 uStack_260;
  undefined7 uStack_25f;
  undefined8 uStack_250;
  ulonglong uStack_248;
  char acStack_238 [512];
  ulonglong uStack_38;
  
  uStack_2d0 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_378;
  uStack_338 = 0;
  uStack_2a8 = 0xf;
  uStack_2b0 = 0;
  uStack_2c0 = 0;
  uStack_2c8 = 0xffffffff;
  uStack_2c4 = 0;
  plStack_330 = param_3;
  plStack_310 = param_4;
  plStack_2e8 = param_2;
  FUN_180577de0(&uStack_2c0,&UNK_1807c90ad,0);
  uStack_288 = 0xf;
  uStack_290 = 0;
  alStack_2a0[0]._0_1_ = 0;
  acStack_238[0] = '\0';
  func_0x000180746610(acStack_238 + 1,0);
  uStack_268 = 0xf;
  uStack_270 = 0;
  auStack_280[0]._0_1_ = 0;
  FUN_180577de0(auStack_280,&UNK_1807c90ad);
  puStack_328 = (undefined8 *)0x0;
  puStack_320 = (undefined8 *)0x0;
  uStack_318 = 0;
  plVar19 = *(longlong **)*param_2;
  if (plVar19 != (longlong *)*param_2) {
    do {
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
      plVar9 = plRam0000000180879370;
      lVar20 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
      }
      if (lVar20 == 0) {
        if (plVar9 != (longlong *)0x0) {
          LOCK();
          plVar15 = plVar9 + 1;
          *(int *)plVar15 = (int)*plVar15 + -1;
          UNLOCK();
          if ((int)*plVar15 == 0) {
            (**(code **)*plVar9)(plVar9);
            LOCK();
            piVar1 = (int *)((longlong)plVar9 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar9 + 8))(plVar9);
            }
          }
        }
      }
      else {
        iVar5 = *(int *)(lVar20 + 0x40);
        if (plVar9 != (longlong *)0x0) {
          LOCK();
          plVar15 = plVar9 + 1;
          *(int *)plVar15 = (int)*plVar15 + -1;
          UNLOCK();
          if ((int)*plVar15 == 0) {
            (**(code **)*plVar9)(plVar9);
            LOCK();
            piVar1 = (int *)((longlong)plVar9 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar9 + 8))(plVar9);
            }
          }
        }
        if (iVar5 < 1) {
          plVar9 = plVar19 + 2;
          if (0xf < (ulonglong)plVar19[5]) {
            plVar9 = (longlong *)*plVar9;
          }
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
          uStack_358 = 0x6c;
          plStack_350 = plVar9;
          FUN_18057a4b0(0x180879360,0,&UNK_1807d1618,&UNK_1807d15f0);
        }
      }
      plVar9 = plVar19 + 2;
      plVar15 = plVar9;
      if (0xf < (ulonglong)plVar19[5]) {
        plVar15 = (longlong *)*plVar9;
      }
      uStack_248 = 0xf;
      lVar20 = 0;
      uStack_250 = 0;
      uStack_260 = 0;
      if ((char)*plVar15 != '\0') {
        lVar20 = -1;
        do {
          lVar20 = lVar20 + 1;
        } while (*(char *)((longlong)plVar15 + lVar20) != '\0');
      }
      FUN_180577de0(&uStack_260,plVar15,lVar20);
      FUN_18058cf50(&uStack_260,&UNK_1807cd240,&puStack_328);
      if (0xf < uStack_248) {
        __3_YAXPEAX_Z(CONCAT71(uStack_25f,uStack_260));
      }
      puVar13 = puStack_328;
      uVar21 = (longlong)puStack_320 - (longlong)puStack_328 >> 5;
      if (uVar21 < 8) {
        cVar4 = FUN_18057a5b0(3);
        if (cVar4 != '\0') {
          if (0xf < (ulonglong)plVar19[5]) {
            plVar9 = (longlong *)*plVar9;
          }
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
          uStack_358 = 0x70;
          plStack_350 = plVar9;
          FUN_18057a4b0(0x180879360,3,&UNK_1807d15b8);
        }
        uStack_338 = 0xe0000314;
        uStack_2c8 = 0xffffffff;
        uStack_2c4 = 0xe0000314;
        FUN_180577de0(&uStack_2c0,&UNK_1807d15e0);
        if ((uRam0000000180879578 & 1) == 0) {
          uRam0000000180879578 = uRam0000000180879578 | 1;
          FUN_1805a6e80();
          FUN_180745c88(&UNK_18075e9f0);
        }
code_r0x0001805c0628:
        (**(code **)(lRam0000000180879460 + 0x38))(0x180879460);
      }
      else {
        puVar12 = puStack_328;
        if (0xf < (ulonglong)puStack_328[3]) {
          puVar12 = (undefined8 *)*puStack_328;
        }
        iVar5 = atoi(puVar12);
        puVar12 = (undefined8 *)*param_3;
        cVar4 = *(char *)((longlong)puVar12[1] + 0x19);
        puVar14 = puVar12;
        puVar16 = (undefined8 *)puVar12[1];
        while (cVar4 == '\0') {
          if (*(int *)(puVar16 + 4) < iVar5) {
            puVar11 = (undefined8 *)puVar16[2];
            puVar16 = puVar14;
          }
          else {
            puVar11 = (undefined8 *)*puVar16;
          }
          puVar14 = puVar16;
          puVar16 = puVar11;
          cVar4 = *(char *)((longlong)puVar11 + 0x19);
        }
        if ((puVar14 == puVar12) || (iVar5 < *(int *)(puVar14 + 4))) {
          puStack_300 = puVar12;
          ppuVar8 = &puStack_300;
        }
        else {
          puStack_2f8 = puVar14;
          ppuVar8 = &puStack_2f8;
        }
        puVar14 = *ppuVar8;
        if (puVar14 == puVar12) {
          cVar4 = FUN_18057a5b0(3);
          if (cVar4 != '\0') {
            if (0xf < (ulonglong)plVar19[5]) {
              plVar9 = (longlong *)*plVar9;
            }
            uVar7 = FUN_18057a310();
            plStack_350 = (longlong *)CONCAT44(plStack_350._4_4_,iVar5);
            uStack_358 = 0x7e;
            plStack_348 = plVar9;
            FUN_18057a4b0(uVar7,3,&UNK_1807d16d0);
          }
          uStack_338 = 0xe0000302;
          uStack_2c8 = 0xffffffff;
          uStack_2c4 = 0xe0000302;
          FUN_180577de0(&uStack_2c0,&UNK_1807d1710);
          if ((uRam0000000180879578 & 1) == 0) {
            uRam0000000180879578 = uRam0000000180879578 | 1;
            FUN_1805a6e80();
            FUN_180745c88(&UNK_18075e9f0);
          }
          goto code_r0x0001805c0628;
        }
        uVar2 = *(undefined4 *)(puVar14 + 5);
        if (auStack_280 != puVar14 + 10) {
          FUN_180577f30(auStack_280,puVar14 + 10,0,0xffffffffffffffff);
        }
        _snprintf(acStack_238,0x1ff);
        if (acStack_238[0] == '\0') {
          lVar10 = 0;
        }
        else {
          lVar20 = -1;
          do {
            lVar10 = lVar20 + 1;
            lVar3 = lVar20 + 1;
            lVar20 = lVar10;
          } while (acStack_238[lVar3] != '\0');
        }
        FUN_180577de0(puVar13,acStack_238,lVar10);
        puVar12 = puVar13 + 0x10;
        if (0xf < (ulonglong)puVar13[0x13]) {
          puVar12 = (undefined8 *)*puVar12;
        }
        iVar5 = atoi(puVar12);
        if (iVar5 == 0) {
          puVar12 = puStack_328 + 8;
          puVar13 = puVar12;
          if (0xf < (ulonglong)puStack_328[0xb]) {
            puVar13 = (undefined8 *)*puVar12;
          }
          iVar6 = atoi(puVar13);
          if (iVar6 == 990000) goto code_r0x0001805c0966;
          puVar13 = (undefined8 *)*plStack_330;
          cVar4 = *(char *)((longlong)puVar13[1] + 0x19);
          puVar14 = puVar13;
          puVar16 = (undefined8 *)puVar13[1];
          while (cVar4 == '\0') {
            if (*(int *)(puVar16 + 4) < iVar6) {
              puVar11 = (undefined8 *)puVar16[2];
              puVar16 = puVar14;
            }
            else {
              puVar11 = (undefined8 *)*puVar16;
            }
            puVar14 = puVar16;
            puVar16 = puVar11;
            cVar4 = *(char *)((longlong)puVar11 + 0x19);
          }
          if ((puVar14 == puVar13) || (iVar6 < *(int *)(puVar14 + 4))) {
            puStack_2e0 = puVar13;
            ppuVar8 = &puStack_2e0;
          }
          else {
            puStack_2d8 = puVar14;
            ppuVar8 = &puStack_2d8;
          }
          if (*ppuVar8 != puVar13) {
            _snprintf(acStack_238,0x1ff);
            if (acStack_238[0] == '\0') {
              lVar10 = 0;
            }
            else {
              lVar20 = -1;
              do {
                lVar10 = lVar20 + 1;
                lVar3 = lVar20 + 1;
                lVar20 = lVar10;
              } while (acStack_238[lVar3] != '\0');
            }
            FUN_180577de0(puVar12,acStack_238,lVar10);
            goto code_r0x0001805c0966;
          }
          cVar4 = FUN_18057a5b0(3);
          if (cVar4 != '\0') {
            if (0xf < (ulonglong)plVar19[5]) {
              plVar9 = (longlong *)*plVar9;
            }
            uVar7 = FUN_18057a310();
            plStack_350 = (longlong *)CONCAT44(plStack_350._4_4_,iVar6);
            uStack_358 = 0x9b;
            plStack_348 = plVar9;
            FUN_18057a4b0(uVar7,3);
          }
          uStack_338 = 0xe000031c;
          if (iVar6 - 13000U < 999) {
            uStack_338 = 0xe0000332;
          }
          uStack_2c8 = uVar2;
          uStack_2c4 = uStack_338;
          FUN_180577f30(&uStack_2c0,auStack_280,0,0xffffffffffffffff);
          if ((uRam0000000180879578 & 1) == 0) {
            uRam0000000180879578 = uRam0000000180879578 | 1;
            FUN_1805a6e80();
            FUN_180745c88(&UNK_18075e9f0);
          }
          (**(code **)(lRam0000000180879460 + 0x38))(0x180879460);
          param_3 = plStack_330;
        }
        else {
code_r0x0001805c0966:
          puVar13 = puStack_328 + 0x1c;
          if (0xf < (ulonglong)puStack_328[0x1f]) {
            puVar13 = (undefined8 *)*puVar13;
          }
          iVar6 = atoi(puVar13);
          puVar13 = puStack_328;
          if ((iVar5 == 0) && (iVar6 == 0)) {
            puVar12 = puStack_328 + 0x14;
            puVar14 = puVar12;
            if (0xf < (ulonglong)puStack_328[0x17]) {
              puVar14 = (undefined8 *)*puVar12;
            }
            iVar5 = atoi(puVar14);
            puVar14 = (undefined8 *)*plStack_330;
            cVar4 = *(char *)((longlong)puVar14[1] + 0x19);
            puVar16 = puVar14;
            puVar11 = (undefined8 *)puVar14[1];
            while (cVar4 == '\0') {
              if (*(int *)(puVar11 + 4) < iVar5) {
                puVar17 = (undefined8 *)puVar11[2];
                puVar11 = puVar16;
              }
              else {
                puVar17 = (undefined8 *)*puVar11;
              }
              puVar16 = puVar11;
              puVar11 = puVar17;
              cVar4 = *(char *)((longlong)puVar17 + 0x19);
            }
            if ((puVar16 == puVar14) || (iVar5 < *(int *)(puVar16 + 4))) {
              puStack_308 = puVar14;
              ppuVar8 = &puStack_308;
            }
            else {
              puStack_2f0 = puVar16;
              ppuVar8 = &puStack_2f0;
            }
            if (*ppuVar8 == puVar14) {
              cVar4 = FUN_18057a5b0(3);
              if (cVar4 != '\0') {
                if (0xf < (ulonglong)plVar19[5]) {
                  plVar9 = (longlong *)*plVar9;
                }
                uVar7 = FUN_18057a310();
                plStack_350 = (longlong *)CONCAT44(plStack_350._4_4_,iVar5);
                uStack_358 = 0xbb;
                plStack_348 = plVar9;
                FUN_18057a4b0(uVar7,3,&UNK_1807d1680);
              }
              uStack_338 = 0xe000031c;
              if (iVar5 - 13000U < 999) {
                uStack_338 = 0xe0000332;
              }
              uStack_2c8 = uVar2;
              uStack_2c4 = uStack_338;
              FUN_180577f30(&uStack_2c0,auStack_280,0,0xffffffffffffffff);
              plVar9 = (longlong *)FUN_1805a7250();
              (**(code **)(*plVar9 + 0x38))(plVar9);
              param_3 = plStack_330;
              goto code_r0x0001805c0d0a;
            }
            _snprintf(acStack_238,0x1ff,&UNK_1807c90b0,*(undefined4 *)(*ppuVar8 + 5));
            if (acStack_238[0] == '\0') {
              lVar10 = 0;
            }
            else {
              lVar20 = -1;
              do {
                lVar10 = lVar20 + 1;
                lVar3 = lVar20 + 1;
                lVar20 = lVar10;
              } while (acStack_238[lVar3] != '\0');
            }
            FUN_180577de0(puVar12,acStack_238,lVar10);
          }
          uVar18 = 0;
          uStack_290 = 0;
          plVar9 = alStack_2a0;
          if (0xf < uStack_288) {
            plVar9 = (longlong *)CONCAT71(alStack_2a0[0]._1_7_,(undefined1)alStack_2a0[0]);
          }
          *(undefined1 *)plVar9 = 0;
          if (uVar21 != 0) {
            do {
              if (uVar18 != 0) {
                FUN_180581e20(alStack_2a0,&UNK_1807cd240,3);
              }
              FUN_180581d00(alStack_2a0,puVar13,0,0xffffffffffffffff);
              uVar18 = uVar18 + 1;
              puVar13 = puVar13 + 4;
            } while (uVar18 < uVar21);
          }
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
          plVar9 = plRam0000000180879370;
          lVar20 = lRam0000000180879368;
          if (plRam0000000180879370 != (longlong *)0x0) {
            LOCK();
            *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
            UNLOCK();
          }
          if (lVar20 == 0) {
            if (plVar9 != (longlong *)0x0) {
              LOCK();
              plVar15 = plVar9 + 1;
              *(int *)plVar15 = (int)*plVar15 + -1;
              UNLOCK();
              if ((int)*plVar15 == 0) {
                (**(code **)*plVar9)(plVar9);
                LOCK();
                piVar1 = (int *)((longlong)plVar9 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (*piVar1 == 0) {
                  (**(code **)(*plVar9 + 8))(plVar9);
                }
              }
            }
          }
          else {
            iVar5 = *(int *)(lVar20 + 0x40);
            if (plVar9 != (longlong *)0x0) {
              LOCK();
              plVar15 = plVar9 + 1;
              *(int *)plVar15 = (int)*plVar15 + -1;
              UNLOCK();
              if ((int)*plVar15 == 0) {
                (**(code **)*plVar9)(plVar9);
                LOCK();
                piVar1 = (int *)((longlong)plVar9 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (*piVar1 == 0) {
                  (**(code **)(*plVar9 + 8))(plVar9);
                }
              }
            }
            if (iVar5 < 1) {
              plVar9 = alStack_2a0;
              if (0xf < uStack_288) {
                plVar9 = (longlong *)CONCAT71(alStack_2a0[0]._1_7_,(undefined1)alStack_2a0[0]);
              }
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
              uStack_358 = 0xd8;
              plStack_350 = plVar9;
              FUN_18057a4b0(0x180879360,0,&UNK_1807d1760,&UNK_1807d15f0);
            }
          }
          plVar9 = plStack_310;
          lVar20 = *plStack_310;
          lVar10 = FUN_1805a2d50(plStack_310,lVar20);
          lVar3 = plVar9[1];
          if (lVar3 == 0x555555555555554) {
            __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
            break;
          }
          plVar9[1] = lVar3 + 1;
          *(longlong *)(lVar20 + 8) = lVar10;
          **(longlong **)(lVar10 + 8) = lVar10;
          param_3 = plStack_330;
        }
      }
code_r0x0001805c0d0a:
      plVar19 = (longlong *)*plVar19;
    } while (plVar19 != (longlong *)*plStack_2e8);
  }
  puVar13 = puStack_328;
  if (puStack_328 != (undefined8 *)0x0) {
    puVar12 = puStack_328;
    if (puStack_328 != puStack_320) {
      do {
        if (0xf < (ulonglong)puVar12[3]) {
          __3_YAXPEAX_Z(*puVar12);
        }
        puVar12[3] = 0xf;
        puVar12[2] = 0;
        *(undefined1 *)puVar12 = 0;
        puVar12 = puVar12 + 4;
      } while (puVar12 != puStack_320);
    }
    __3_YAXPEAX_Z(puVar13);
  }
  if (0xf < uStack_268) {
    __3_YAXPEAX_Z(CONCAT71(auStack_280[0]._1_7_,(undefined1)auStack_280[0]));
  }
  uStack_268 = 0xf;
  uStack_270 = 0;
  auStack_280[0]._0_1_ = 0;
  if (0xf < uStack_288) {
    __3_YAXPEAX_Z(CONCAT71(alStack_2a0[0]._1_7_,(undefined1)alStack_2a0[0]));
  }
  uStack_288 = 0xf;
  uStack_290 = 0;
  alStack_2a0[0]._0_1_ = 0;
  if (0xf < uStack_2a8) {
    __3_YAXPEAX_Z(CONCAT71(uStack_2bf,uStack_2c0));
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_378);
  return;
}

