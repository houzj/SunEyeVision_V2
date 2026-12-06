
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180624fb0(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  byte bVar3;
  int iVar4;
  longlong *plVar5;
  longlong lVar6;
  undefined8 ***pppuVar7;
  undefined8 **ppuVar8;
  undefined8 **ppuVar9;
  undefined8 **ppuVar10;
  char cVar11;
  int iVar12;
  uint uVar13;
  undefined4 uVar14;
  undefined8 uVar15;
  undefined8 *puVar16;
  undefined8 ****ppppuVar17;
  undefined8 uVar18;
  undefined2 *puVar19;
  undefined1 *puVar20;
  uint uVar21;
  uint uVar22;
  undefined *puVar24;
  undefined8 ***pppuVar25;
  undefined1 auStack_538 [32];
  undefined4 uStack_518;
  undefined8 ***pppuStack_510;
  undefined *puStack_508;
  uint uStack_500;
  undefined4 uStack_4f8;
  undefined4 uStack_4f0;
  undefined4 uStack_4e8;
  undefined8 *puStack_4d8;
  undefined8 uStack_4d0;
  longlong *plStack_4c8;
  undefined8 auStack_4c0 [2];
  undefined8 uStack_4b0;
  undefined8 uStack_4a8;
  undefined8 auStack_4a0 [2];
  undefined8 uStack_490;
  undefined8 uStack_488;
  undefined8 auStack_480 [2];
  undefined8 uStack_470;
  undefined8 uStack_468;
  undefined8 auStack_460 [2];
  undefined8 uStack_450;
  undefined8 uStack_448;
  undefined8 auStack_440 [2];
  undefined8 uStack_430;
  undefined8 uStack_428;
  undefined1 auStack_420 [16];
  undefined8 uStack_410;
  undefined8 uStack_408;
  undefined1 auStack_400 [16];
  undefined8 uStack_3f0;
  undefined8 uStack_3e8;
  undefined1 auStack_3e0 [16];
  undefined8 uStack_3d0;
  undefined8 uStack_3c8;
  undefined1 auStack_3c0 [16];
  undefined8 uStack_3b0;
  undefined8 uStack_3a8;
  undefined1 auStack_3a0 [16];
  undefined8 uStack_390;
  undefined8 uStack_388;
  undefined8 uStack_380;
  undefined8 auStack_378 [4];
  undefined1 auStack_358 [32];
  undefined8 auStack_338 [4];
  undefined8 auStack_318 [4];
  undefined8 auStack_2f8 [4];
  undefined1 auStack_2d8 [32];
  undefined1 auStack_2b8 [32];
  undefined1 auStack_298 [32];
  undefined1 auStack_278 [32];
  undefined1 auStack_258 [32];
  undefined1 auStack_238 [32];
  undefined1 auStack_218 [32];
  undefined8 ***apppuStack_1f8 [2];
  undefined8 **ppuStack_1e8;
  undefined8 **ppuStack_1e0;
  undefined1 uStack_1d8;
  undefined7 uStack_1d7;
  undefined8 **ppuStack_1c8;
  ulonglong uStack_1c0;
  undefined8 **appuStack_1b8 [2];
  undefined8 uStack_1a8;
  ulonglong uStack_1a0;
  undefined2 uStack_198;
  undefined6 uStack_196;
  undefined8 uStack_188;
  ulonglong uStack_180;
  undefined8 auStack_178 [3];
  ulonglong uStack_160;
  undefined8 auStack_158 [3];
  ulonglong uStack_140;
  undefined8 auStack_138 [3];
  ulonglong uStack_120;
  undefined8 auStack_118 [3];
  ulonglong uStack_100;
  undefined1 auStack_f8 [32];
  undefined1 auStack_d8 [32];
  undefined1 auStack_b8 [32];
  undefined1 auStack_98 [32];
  undefined1 auStack_78 [32];
  undefined1 auStack_58 [32];
  ulonglong uStack_38;
  undefined8 *puVar23;
  
  uStack_380 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_538;
  uStack_180 = 7;
  puVar23 = (undefined8 *)0x0;
  uVar21 = 0;
  uStack_188 = 0;
  uStack_198 = 0;
  iVar12 = FUN_18058e8b0(&uStack_198);
  if (iVar12 == 0) {
    puVar16 = (undefined8 *)FUN_180746068(0x18,0x180878bb9);
    puStack_4d8 = puVar16;
    if (puVar16 != (undefined8 *)0x0) {
      *puVar16 = &UNK_1807ebe48;
      puVar16[1] = 0;
      puVar16[2] = 0;
      uVar15 = FUN_1806a5a40();
      puVar16[1] = uVar15;
      puVar23 = puVar16;
    }
    if (puVar23 == (undefined8 *)0x0) {
      cVar11 = FUN_18057a5b0(4);
      if (cVar11 != '\0') {
        uVar15 = FUN_18057a310();
        uStack_518 = 0x1309;
        puVar24 = &UNK_1807e0b58;
        goto code_r0x000180625040;
      }
      goto code_r0x000180625055;
    }
    uStack_4d0 = 0;
    plStack_4c8 = (longlong *)0x0;
    FUN_180639aa0(&uStack_4d0,puVar23);
    plVar5 = *(longlong **)(param_1 + 0x7fc10);
    *(longlong **)(param_1 + 0x7fc10) = plStack_4c8;
    *(undefined8 *)(param_1 + 0x7fc08) = uStack_4d0;
    plStack_4c8 = plVar5;
    if (plVar5 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar5 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar5)(plVar5);
        LOCK();
        piVar2 = (int *)((longlong)plVar5 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_4c8 + 8))();
        }
      }
    }
    puVar19 = &uStack_198;
    if (7 < uStack_180) {
      puVar19 = (undefined2 *)CONCAT62(uStack_196,uStack_198);
    }
    iVar12 = FUN_1806a64f0(puVar23,puVar19);
    if (iVar12 != 0) {
      cVar11 = FUN_18057a5b0(4);
      if (cVar11 != '\0') {
        uVar15 = FUN_18057a310();
        uStack_518 = 0x1313;
        puVar24 = &UNK_1807e0c90;
        goto code_r0x000180625040;
      }
      goto code_r0x000180625055;
    }
    uStack_1a0 = 0xf;
    uStack_1a8 = 0;
    appuStack_1b8[0]._0_1_ = 0;
    FUN_180577de0(appuStack_1b8,&UNK_1807e0c78,0x10);
    uStack_1c0 = 0xf;
    ppuStack_1c8 = (undefined8 ***)0x0;
    uStack_1d8 = 0;
    FUN_180577de0(&uStack_1d8,&UNK_1807c90ad,0);
    puStack_4d8 = auStack_4c0;
    uStack_4a8 = 0xf;
    uStack_4b0 = 0;
    auStack_4c0[0]._0_1_ = 0;
    FUN_180577f30(auStack_4c0,&uStack_1d8,0,0xffffffffffffffff);
    uStack_3c8 = 0xf;
    uStack_3d0 = 0;
    auStack_3e0[0] = 0;
    FUN_180577f30(auStack_3e0,appuStack_1b8,0,0xffffffffffffffff);
    FUN_1806a6c10(puVar23,apppuStack_1f8,auStack_3e0,auStack_4c0);
    ppuVar10 = ppuStack_1c8;
    ppuVar9 = ppuStack_1e0;
    ppuVar8 = ppuStack_1e8;
    pppuVar7 = apppuStack_1f8[0];
    puVar20 = &uStack_1d8;
    if (0xf < uStack_1c0) {
      puVar20 = (undefined1 *)CONCAT71(uStack_1d7,uStack_1d8);
    }
    ppppuVar17 = apppuStack_1f8;
    if ((undefined8 ***)0xf < ppuStack_1e0) {
      ppppuVar17 = (undefined8 ****)apppuStack_1f8[0];
    }
    pppuVar25 = (undefined8 ***)ppuStack_1c8;
    if (ppuStack_1e8 < ppuStack_1c8) {
      pppuVar25 = (undefined8 ***)ppuStack_1e8;
    }
    uVar22 = 0;
    uVar13 = uVar22;
    if (pppuVar25 != (undefined8 ***)0x0) {
      uVar13 = func_0x00018074660a(ppppuVar17,puVar20);
    }
    if (uVar13 == 0) {
      if (ppuVar10 <= ppuVar8) {
        uVar13 = (uint)(ppuVar8 != ppuVar10);
        goto code_r0x0001806252d6;
      }
code_r0x0001806253f3:
      ppppuVar17 = apppuStack_1f8;
      if ((undefined8 ***)0xf < ppuVar9) {
        ppppuVar17 = (undefined8 ****)pppuVar7;
      }
      _snprintf(param_1 + 0xe0,0x3f,&UNK_1807cb88c,ppppuVar17);
      FUN_180577de0(appuStack_1b8,&UNK_1807e0d58,0x12);
      puStack_4d8 = auStack_4a0;
      uStack_488 = 0xf;
      uStack_490 = 0;
      auStack_4a0[0]._0_1_ = 0;
      FUN_180577f30(auStack_4a0,&uStack_1d8,0,0xffffffffffffffff);
      uStack_3e8 = 0xf;
      uStack_3f0 = 0;
      auStack_400[0] = 0;
      FUN_180577f30(auStack_400,appuStack_1b8,0,0xffffffffffffffff);
      ppppuVar17 = (undefined8 ****)FUN_1806a6c10(puVar23,auStack_118,auStack_400,auStack_4a0);
      if (apppuStack_1f8 != ppppuVar17) {
        if ((undefined8 ***)0xf < ppuStack_1e0) {
          __3_YAXPEAX_Z(apppuStack_1f8[0]);
        }
        ppuStack_1e0 = (undefined8 **)0xf;
        ppuStack_1e8 = (undefined8 **)0x0;
        apppuStack_1f8[0] = (undefined8 ***)((ulonglong)apppuStack_1f8[0] & 0xffffffffffffff00);
        if (ppppuVar17[3] < (undefined8 ***)0x10) {
          if (ppppuVar17[2] != (undefined8 ***)0xffffffffffffffff) {
            memmove(apppuStack_1f8,ppppuVar17);
          }
        }
        else {
          apppuStack_1f8[0] = *ppppuVar17;
          *ppppuVar17 = (undefined8 ***)0x0;
        }
        ppuStack_1e8 = ppppuVar17[2];
        ppuStack_1e0 = ppppuVar17[3];
        ppppuVar17[3] = (undefined8 ***)0xf;
        ppppuVar17[2] = (undefined8 ***)0x0;
        *(undefined1 *)ppppuVar17 = 0;
      }
      if (0xf < uStack_100) {
        __3_YAXPEAX_Z(auStack_118[0]);
      }
      ppuVar10 = ppuStack_1c8;
      ppuVar9 = ppuStack_1e0;
      ppuVar8 = ppuStack_1e8;
      pppuVar7 = apppuStack_1f8[0];
      puVar20 = &uStack_1d8;
      if (0xf < uStack_1c0) {
        puVar20 = (undefined1 *)CONCAT71(uStack_1d7,uStack_1d8);
      }
      ppppuVar17 = apppuStack_1f8;
      if ((undefined8 ***)0xf < ppuStack_1e0) {
        ppppuVar17 = (undefined8 ****)apppuStack_1f8[0];
      }
      pppuVar25 = (undefined8 ***)ppuStack_1c8;
      if (ppuStack_1e8 < ppuStack_1c8) {
        pppuVar25 = (undefined8 ***)ppuStack_1e8;
      }
      uVar13 = uVar22;
      if (pppuVar25 != (undefined8 ***)0x0) {
        uVar13 = func_0x00018074660a(ppppuVar17,puVar20);
      }
      if (uVar13 == 0) {
        if (ppuVar10 <= ppuVar8) {
          uVar13 = (uint)(ppuVar8 != ppuVar10);
          goto code_r0x0001806255c1;
        }
code_r0x0001806256af:
        ppppuVar17 = apppuStack_1f8;
        if ((undefined8 ***)0xf < ppuVar9) {
          ppppuVar17 = (undefined8 ****)pppuVar7;
        }
        iVar12 = atoi(ppppuVar17);
        if (0x32 < iVar12 - 0x32U) {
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
          plVar5 = plRam0000000180879370;
          lVar6 = lRam0000000180879368;
          if (plRam0000000180879370 != (longlong *)0x0) {
            LOCK();
            *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
            UNLOCK();
          }
          if (lVar6 == 0) {
            if (plVar5 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar5 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar5)(plVar5);
                LOCK();
                piVar2 = (int *)((longlong)plVar5 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar5 + 8))(plVar5);
                }
              }
            }
          }
          else {
            iVar4 = *(int *)(lVar6 + 0x40);
            if (plVar5 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar5 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar5)(plVar5);
                LOCK();
                piVar2 = (int *)((longlong)plVar5 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar5 + 8))(plVar5);
                }
              }
            }
            if (iVar4 < 5) {
              ppppuVar17 = apppuStack_1f8;
              if ((undefined8 ***)0xf < ppuStack_1e0) {
                ppppuVar17 = (undefined8 ****)apppuStack_1f8[0];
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
              uStack_518 = 0x1334;
              pppuStack_510 = ppppuVar17;
              FUN_18057a4b0(0x180879360,4,&UNK_1807e0cd8,&UNK_1807e0bc0);
            }
          }
          *(undefined4 *)(param_1 + 0x1f0) = 99;
        }
        *(int *)(param_1 + 0x1f0) = iVar12;
        FUN_180577de0(appuStack_1b8,&UNK_1807e0cc0,0x14);
        puStack_4d8 = auStack_480;
        uStack_468 = 0xf;
        uStack_470 = 0;
        auStack_480[0]._0_1_ = 0;
        FUN_180577f30(auStack_480,&uStack_1d8,0,0xffffffffffffffff);
        uStack_408 = 0xf;
        uStack_410 = 0;
        auStack_420[0] = 0;
        FUN_180577f30(auStack_420,appuStack_1b8,0,0xffffffffffffffff);
        ppppuVar17 = (undefined8 ****)FUN_1806a6c10(puVar23,auStack_138,auStack_420,auStack_480);
        if (apppuStack_1f8 != ppppuVar17) {
          if ((undefined8 ***)0xf < ppuStack_1e0) {
            __3_YAXPEAX_Z(apppuStack_1f8[0]);
          }
          ppuStack_1e0 = (undefined8 **)0xf;
          ppuStack_1e8 = (undefined8 **)0x0;
          apppuStack_1f8[0] = (undefined8 ***)((ulonglong)apppuStack_1f8[0] & 0xffffffffffffff00);
          if (ppppuVar17[3] < (undefined8 ***)0x10) {
            if (ppppuVar17[2] != (undefined8 ***)0xffffffffffffffff) {
              memmove(apppuStack_1f8,ppppuVar17);
            }
          }
          else {
            apppuStack_1f8[0] = *ppppuVar17;
            *ppppuVar17 = (undefined8 ***)0x0;
          }
          ppuStack_1e8 = ppppuVar17[2];
          ppuStack_1e0 = ppppuVar17[3];
          ppppuVar17[3] = (undefined8 ***)0xf;
          ppppuVar17[2] = (undefined8 ***)0x0;
          *(undefined1 *)ppppuVar17 = 0;
        }
        if (0xf < uStack_120) {
          __3_YAXPEAX_Z(auStack_138[0]);
        }
        ppuVar10 = ppuStack_1c8;
        ppuVar9 = ppuStack_1e0;
        ppuVar8 = ppuStack_1e8;
        pppuVar7 = apppuStack_1f8[0];
        puVar20 = &uStack_1d8;
        if (0xf < uStack_1c0) {
          puVar20 = (undefined1 *)CONCAT71(uStack_1d7,uStack_1d8);
        }
        ppppuVar17 = apppuStack_1f8;
        if ((undefined8 ***)0xf < ppuStack_1e0) {
          ppppuVar17 = (undefined8 ****)apppuStack_1f8[0];
        }
        pppuVar25 = (undefined8 ***)ppuStack_1c8;
        if (ppuStack_1e8 < ppuStack_1c8) {
          pppuVar25 = (undefined8 ***)ppuStack_1e8;
        }
        uVar13 = uVar22;
        if (pppuVar25 != (undefined8 ***)0x0) {
          uVar13 = func_0x00018074660a(ppppuVar17,puVar20);
        }
        if (uVar13 == 0) {
          if (ppuVar10 <= ppuVar8) {
            uVar13 = (uint)(ppuVar8 != ppuVar10);
            goto code_r0x0001806259f6;
          }
code_r0x000180625a38:
          ppppuVar17 = apppuStack_1f8;
          if ((undefined8 ***)0xf < ppuVar9) {
            ppppuVar17 = (undefined8 ****)pppuVar7;
          }
          iVar12 = atoi(ppppuVar17);
          if (iVar12 == 0) {
            *(undefined1 *)(param_1 + 0x1f5) = 0;
          }
          else {
            *(undefined1 *)(param_1 + 0x1f5) = 1;
          }
          FUN_180577de0(appuStack_1b8,&UNK_1807dda48,0x12);
          puStack_4d8 = auStack_440;
          uStack_428 = 0xf;
          uStack_430 = 0;
          auStack_440[0]._0_1_ = 0;
          FUN_180577f30(auStack_440,&uStack_1d8,0,0xffffffffffffffff);
          uStack_388 = 0xf;
          uStack_390 = 0;
          auStack_3a0[0] = 0;
          FUN_180577f30(auStack_3a0,appuStack_1b8,0,0xffffffffffffffff);
          ppppuVar17 = (undefined8 ****)FUN_1806a6c10(puVar23,auStack_178,auStack_3a0,auStack_440);
          if (apppuStack_1f8 != ppppuVar17) {
            if ((undefined8 ***)0xf < ppuStack_1e0) {
              __3_YAXPEAX_Z(apppuStack_1f8[0]);
            }
            ppuStack_1e0 = (undefined8 ***)0xf;
            ppuStack_1e8 = (undefined8 ***)0x0;
            apppuStack_1f8[0] = (undefined8 ***)((ulonglong)apppuStack_1f8[0] & 0xffffffffffffff00);
            FUN_180581c90(apppuStack_1f8,ppppuVar17);
          }
          if (0xf < uStack_160) {
            __3_YAXPEAX_Z(auStack_178[0]);
          }
          ppuVar10 = ppuStack_1c8;
          ppuVar9 = ppuStack_1e0;
          ppuVar8 = ppuStack_1e8;
          pppuVar7 = apppuStack_1f8[0];
          puVar20 = &uStack_1d8;
          if (0xf < uStack_1c0) {
            puVar20 = (undefined1 *)CONCAT71(uStack_1d7,uStack_1d8);
          }
          ppppuVar17 = apppuStack_1f8;
          if ((undefined8 ***)0xf < ppuStack_1e0) {
            ppppuVar17 = (undefined8 ****)apppuStack_1f8[0];
          }
          pppuVar25 = (undefined8 ***)ppuStack_1c8;
          if (ppuStack_1e8 < ppuStack_1c8) {
            pppuVar25 = (undefined8 ***)ppuStack_1e8;
          }
          uVar13 = uVar22;
          if (pppuVar25 != (undefined8 ***)0x0) {
            uVar13 = func_0x00018074660a(ppppuVar17,puVar20);
          }
          if (uVar13 == 0) {
            if (ppuVar10 <= ppuVar8) {
              uVar13 = (uint)(ppuVar8 != ppuVar10);
              goto code_r0x000180625bc8;
            }
          }
          else {
code_r0x000180625bc8:
            if (uVar13 == 0) {
              cVar11 = FUN_18057a5b0(4);
              if (cVar11 != '\0') {
                ppppuVar17 = (undefined8 ****)appuStack_1b8;
                if (0xf < uStack_1a0) {
                  ppppuVar17 = (undefined8 ****)
                               CONCAT71(appuStack_1b8[0]._1_7_,appuStack_1b8[0]._0_1_);
                }
                uVar15 = FUN_18057a310();
                uStack_518 = 0x1356;
                pppuStack_510 = ppppuVar17;
                goto code_r0x0001806255fe;
              }
              goto code_r0x00018062561a;
            }
          }
          ppppuVar17 = apppuStack_1f8;
          if ((undefined8 ***)0xf < ppuVar9) {
            ppppuVar17 = (undefined8 ****)pppuVar7;
          }
          iVar12 = atoi(ppppuVar17);
          if (0 < iVar12) {
            iVar12 = iVar12 * 1000;
            *(int *)(param_1 + 0x1e8) = iVar12;
            if (iVar12 < 15000) {
              *(undefined4 *)(param_1 + 0x1e8) = 15000;
            }
            else {
              if (3600000 < iVar12) {
                iVar12 = 3600000;
              }
              *(int *)(param_1 + 0x1e8) = iVar12;
            }
            FUN_180577de0(appuStack_1b8,&UNK_1807e0dc8,0x12);
            puStack_4d8 = auStack_460;
            uStack_448 = 0xf;
            uStack_450 = 0;
            auStack_460[0]._0_1_ = 0;
            FUN_180577f30(auStack_460,&uStack_1d8,0,0xffffffffffffffff);
            uStack_3a8 = 0xf;
            uStack_3b0 = 0;
            auStack_3c0[0] = 0;
            FUN_180577f30(auStack_3c0,appuStack_1b8,0,0xffffffffffffffff);
            ppppuVar17 = (undefined8 ****)FUN_1806a6c10(puVar23,auStack_158,auStack_3c0,auStack_460)
            ;
            if (apppuStack_1f8 != ppppuVar17) {
              if ((undefined8 ***)0xf < ppuStack_1e0) {
                __3_YAXPEAX_Z(apppuStack_1f8[0]);
              }
              ppuStack_1e0 = (undefined8 ***)0xf;
              ppuStack_1e8 = (undefined8 ***)0x0;
              apppuStack_1f8[0] =
                   (undefined8 ***)((ulonglong)apppuStack_1f8[0] & 0xffffffffffffff00);
              FUN_180581c90(apppuStack_1f8,ppppuVar17);
            }
            if (0xf < uStack_140) {
              __3_YAXPEAX_Z(auStack_158[0]);
            }
            ppuVar10 = ppuStack_1c8;
            ppuVar9 = ppuStack_1e0;
            ppuVar8 = ppuStack_1e8;
            pppuVar7 = apppuStack_1f8[0];
            puVar20 = &uStack_1d8;
            if (0xf < uStack_1c0) {
              puVar20 = (undefined1 *)CONCAT71(uStack_1d7,uStack_1d8);
            }
            ppppuVar17 = apppuStack_1f8;
            if ((undefined8 ***)0xf < ppuStack_1e0) {
              ppppuVar17 = (undefined8 ****)apppuStack_1f8[0];
            }
            pppuVar25 = (undefined8 ***)ppuStack_1c8;
            if (ppuStack_1e8 < ppuStack_1c8) {
              pppuVar25 = (undefined8 ***)ppuStack_1e8;
            }
            uVar13 = uVar22;
            if (pppuVar25 != (undefined8 ***)0x0) {
              uVar13 = func_0x00018074660a(ppppuVar17,puVar20);
            }
            if (uVar13 == 0) {
              if (ppuVar10 <= ppuVar8) {
                uVar13 = (uint)(ppuVar8 != ppuVar10);
                goto code_r0x000180625db8;
              }
            }
            else {
code_r0x000180625db8:
              if (uVar13 == 0) {
                cVar11 = FUN_18057a5b0(4);
                if (cVar11 != '\0') {
                  ppppuVar17 = (undefined8 ****)appuStack_1b8;
                  if (0xf < uStack_1a0) {
                    ppppuVar17 = (undefined8 ****)
                                 CONCAT71(appuStack_1b8[0]._1_7_,appuStack_1b8[0]._0_1_);
                  }
                  uVar15 = FUN_18057a310();
                  uStack_518 = 0x1376;
                  pppuStack_510 = ppppuVar17;
                  goto code_r0x0001806255fe;
                }
                goto code_r0x00018062561a;
              }
            }
            ppppuVar17 = apppuStack_1f8;
            if ((undefined8 ***)0xf < ppuVar9) {
              ppppuVar17 = (undefined8 ****)pppuVar7;
            }
            iVar12 = atoi(ppppuVar17);
            if (iVar12 < 1) {
              if ((undefined8 ***)0xf < ppuStack_1e0) {
                __3_YAXPEAX_Z(apppuStack_1f8[0]);
              }
              ppuStack_1e0 = (undefined8 ***)0xf;
              ppuStack_1e8 = (undefined8 ***)0x0;
              apppuStack_1f8[0] =
                   (undefined8 ***)((ulonglong)apppuStack_1f8[0] & 0xffffffffffffff00);
              if (0xf < uStack_1c0) {
                __3_YAXPEAX_Z(CONCAT71(uStack_1d7,uStack_1d8));
              }
              uStack_1c0 = 0xf;
              ppuStack_1c8 = (undefined8 ***)0x0;
              uStack_1d8 = 0;
            }
            else {
              iVar12 = iVar12 * 1000;
              *(int *)(param_1 + 0x1ec) = iVar12;
              if (iVar12 < 15000) {
                *(undefined4 *)(param_1 + 0x1ec) = 15000;
              }
              else {
                if (3600000 < iVar12) {
                  iVar12 = 3600000;
                }
                *(int *)(param_1 + 0x1ec) = iVar12;
              }
              iVar12 = *(int *)(param_1 + 0x1ec);
              if (*(int *)(param_1 + 0x1ec) < *(int *)(param_1 + 0x1e8)) {
                iVar12 = *(int *)(param_1 + 0x1e8);
              }
              *(int *)(param_1 + 0x1ec) = iVar12;
              func_0x000180581540(appuStack_1b8,&UNK_1807e0da8);
              puStack_4d8 = auStack_378;
              uVar15 = FUN_180577cd0(auStack_378,&uStack_1d8);
              uVar18 = FUN_180577cd0(auStack_298,appuStack_1b8);
              uVar15 = FUN_1806a6c10(puVar23,auStack_58,uVar18,uVar15);
              FUN_1805814e0(apppuStack_1f8,uVar15);
              FUN_180577d70(auStack_58);
              iVar12 = FUN_1805b2b90(apppuStack_1f8,&uStack_1d8);
              if (iVar12 == 0) {
                cVar11 = FUN_18057a5b0(4);
                if (cVar11 != '\0') {
                  ppppuVar17 = (undefined8 ****)func_0x000180577f10(appuStack_1b8);
                  uVar15 = FUN_18057a310();
                  uStack_518 = 0x139c;
                  pppuStack_510 = ppppuVar17;
                  goto code_r0x00018062615f;
                }
              }
              else {
                uVar15 = func_0x000180577f10(apppuStack_1f8);
                iVar12 = atoi(uVar15);
                if (0 < iVar12) {
                  *(int *)(param_1 + 0x1f8) = iVar12 * 1000;
                  func_0x000180581540(appuStack_1b8,&UNK_1807e0d90);
                  puStack_4d8 = auStack_338;
                  uVar15 = FUN_180577cd0(auStack_338,&uStack_1d8);
                  uVar18 = FUN_180577cd0(auStack_258,appuStack_1b8);
                  uVar15 = FUN_1806a6c10(puVar23,auStack_d8,uVar18,uVar15);
                  FUN_1805814e0(apppuStack_1f8,uVar15);
                  FUN_180577d70(auStack_d8);
                  iVar12 = FUN_1805b2b90(apppuStack_1f8,&uStack_1d8);
                  if (iVar12 == 0) {
                    cVar11 = FUN_18057a5b0(4);
                    if (cVar11 != '\0') {
                      ppppuVar17 = (undefined8 ****)func_0x000180577f10(appuStack_1b8);
                      uVar15 = FUN_18057a310();
                      uStack_518 = 0x13b3;
                      pppuStack_510 = ppppuVar17;
code_r0x00018062615f:
                      FUN_18057a4b0(uVar15,4,&UNK_1807e0d10,&UNK_1807e0bc0);
                    }
                  }
                  else {
                    uVar15 = func_0x000180577f10(apppuStack_1f8);
                    iVar12 = atoi(uVar15);
                    uVar13 = iVar12 * 0x400;
                    if (iVar12 * 0x400 < 0x32001) {
                      uVar13 = uVar22;
                    }
                    FUN_1806b7960((longlong)(int)uVar13);
                    func_0x000180581540(appuStack_1b8,&UNK_1807e0d70);
                    puStack_4d8 = auStack_318;
                    uVar15 = FUN_180577cd0(auStack_318,&uStack_1d8);
                    uVar18 = FUN_180577cd0(auStack_218,appuStack_1b8);
                    uVar15 = FUN_1806a6c10(puVar23,auStack_78,uVar18,uVar15);
                    FUN_1805814e0(apppuStack_1f8,uVar15);
                    FUN_180577d70(auStack_78);
                    iVar12 = FUN_1805b2b90(apppuStack_1f8,&uStack_1d8);
                    if (iVar12 != 0) {
                      uVar15 = func_0x000180577f10(apppuStack_1f8);
                      iVar12 = atoi(uVar15);
                      FUN_1806b8360(iVar12 != 0);
                      func_0x000180581540(appuStack_1b8,&UNK_1807e0e84);
                      puStack_4d8 = (undefined8 *)auStack_358;
                      uVar15 = FUN_180577cd0(auStack_358,&uStack_1d8);
                      uVar18 = FUN_180577cd0(auStack_238,appuStack_1b8);
                      uVar15 = FUN_1806a6c10(puVar23,auStack_98,uVar18,uVar15);
                      FUN_1805814e0(apppuStack_1f8,uVar15);
                      FUN_180577d70(auStack_98);
                      iVar12 = FUN_1805b2b90(apppuStack_1f8,&uStack_1d8);
                      if (iVar12 != 0) {
                        uVar15 = func_0x000180577f10(apppuStack_1f8);
                        iVar12 = atoi(uVar15);
                        uVar21 = (uint)(iVar12 != 0);
                      }
                      *(uint *)(param_1 + 0x7fc18) = uVar21;
                      func_0x000180581540(appuStack_1b8,&UNK_1807e0e78);
                      puStack_4d8 = (undefined8 *)auStack_2d8;
                      uVar15 = FUN_180577cd0(auStack_2d8,&uStack_1d8);
                      uVar18 = FUN_180577cd0(auStack_278,appuStack_1b8);
                      uVar15 = FUN_1806a6c10(puVar23,auStack_f8,uVar18,uVar15);
                      FUN_1805814e0(apppuStack_1f8,uVar15);
                      FUN_180577d70(auStack_f8);
                      iVar12 = FUN_1805b2b90(apppuStack_1f8,&uStack_1d8);
                      if (iVar12 == 0) {
                        cVar11 = FUN_18057a5b0(4);
                        if (cVar11 != '\0') {
                          ppppuVar17 = (undefined8 ****)func_0x000180577f10(appuStack_1b8);
                          uVar15 = FUN_18057a310();
                          uStack_518 = 0x13e8;
                          pppuStack_510 = ppppuVar17;
                          FUN_18057a4b0(uVar15,4,&UNK_1807e0d10,&UNK_1807e0bc0);
                        }
                        *(undefined4 *)(param_1 + 0x7fc3c) = 10000;
                      }
                      else {
                        uVar15 = func_0x000180577f10(apppuStack_1f8);
                        uVar14 = atoi(uVar15);
                        *(undefined4 *)(param_1 + 0x7fc3c) = uVar14;
                      }
                      func_0x000180581540(appuStack_1b8,&UNK_1807e0e68);
                      puStack_4d8 = auStack_2f8;
                      uVar15 = FUN_180577cd0(auStack_2f8,&uStack_1d8);
                      uVar18 = FUN_180577cd0(auStack_2b8,appuStack_1b8);
                      uVar15 = FUN_1806a6c10(puVar23,auStack_b8,uVar18,uVar15);
                      FUN_1805814e0(apppuStack_1f8,uVar15);
                      FUN_180577d70(auStack_b8);
                      iVar12 = FUN_1805b2b90(apppuStack_1f8,&uStack_1d8);
                      if (iVar12 == 0) {
                        cVar11 = FUN_18057a5b0(4);
                        if (cVar11 != '\0') {
                          ppppuVar17 = (undefined8 ****)func_0x000180577f10(appuStack_1b8);
                          uVar15 = FUN_18057a310();
                          uStack_518 = 0x13f5;
                          pppuStack_510 = ppppuVar17;
                          FUN_18057a4b0(uVar15,4,&UNK_1807e0d10,&UNK_1807e0bc0);
                        }
                        *(undefined4 *)(param_1 + 0x7fc40) = 0x2738;
                      }
                      else {
                        uVar15 = func_0x000180577f10(apppuStack_1f8);
                        uVar14 = atoi(uVar15);
                        *(undefined4 *)(param_1 + 0x7fc40) = uVar14;
                      }
                      FUN_180577d70(apppuStack_1f8);
                      FUN_180577d70(&uStack_1d8);
                      FUN_180577d70(appuStack_1b8);
                      FUN_1805817e0(&uStack_198);
                      goto code_r0x000180626510;
                    }
                    cVar11 = FUN_18057a5b0(4);
                    if (cVar11 != '\0') {
                      ppppuVar17 = (undefined8 ****)func_0x000180577f10(appuStack_1b8);
                      uVar15 = FUN_18057a310();
                      uStack_518 = 0x13c6;
                      pppuStack_510 = ppppuVar17;
                      goto code_r0x00018062615f;
                    }
                  }
                }
              }
              FUN_180577d70(apppuStack_1f8);
              FUN_180577d70(&uStack_1d8);
            }
            FUN_180577d70(appuStack_1b8);
            FUN_1805817e0(&uStack_198);
            goto code_r0x0001806261b5;
          }
        }
        else {
code_r0x0001806259f6:
          if (uVar13 != 0) goto code_r0x000180625a38;
          cVar11 = FUN_18057a5b0(4);
          if (cVar11 != '\0') {
            ppppuVar17 = (undefined8 ****)appuStack_1b8;
            if (0xf < uStack_1a0) {
              ppppuVar17 = (undefined8 ****)CONCAT71(appuStack_1b8[0]._1_7_,appuStack_1b8[0]._0_1_);
            }
            uVar15 = FUN_18057a310();
            uStack_518 = 0x1340;
            pppuStack_510 = ppppuVar17;
            goto code_r0x0001806255fe;
          }
        }
      }
      else {
code_r0x0001806255c1:
        if (uVar13 != 0) goto code_r0x0001806256af;
        cVar11 = FUN_18057a5b0(4);
        if (cVar11 == '\0') goto code_r0x00018062561a;
        ppppuVar17 = (undefined8 ****)appuStack_1b8;
        if (0xf < uStack_1a0) {
          ppppuVar17 = (undefined8 ****)CONCAT71(appuStack_1b8[0]._1_7_,appuStack_1b8[0]._0_1_);
        }
        uVar15 = FUN_18057a310();
        uStack_518 = 0x132b;
        pppuStack_510 = ppppuVar17;
code_r0x0001806255fe:
        FUN_18057a4b0(uVar15,4,&UNK_1807e0d10,&UNK_1807e0bc0);
      }
code_r0x00018062561a:
      if ((undefined8 ***)0xf < ppuStack_1e0) {
        __3_YAXPEAX_Z(apppuStack_1f8[0]);
      }
      apppuStack_1f8[0] = (undefined8 ***)((ulonglong)apppuStack_1f8[0] & 0xffffffffffffff00);
      ppuStack_1e8 = (undefined8 ***)0x0;
      ppuStack_1e0 = (undefined8 ***)0xf;
      if (0xf < uStack_1c0) {
        __3_YAXPEAX_Z(CONCAT71(uStack_1d7,uStack_1d8));
      }
      uStack_1c0 = 0xf;
      ppuStack_1c8 = (undefined8 ***)0x0;
      uStack_1d8 = 0;
      if (0xf < uStack_1a0) {
        __3_YAXPEAX_Z(CONCAT71(appuStack_1b8[0]._1_7_,appuStack_1b8[0]._0_1_));
      }
      uStack_1a0 = 0xf;
      uStack_1a8 = 0;
      appuStack_1b8[0]._0_1_ = 0;
      goto code_r0x000180625055;
    }
code_r0x0001806252d6:
    if (uVar13 != 0) goto code_r0x0001806253f3;
    cVar11 = FUN_18057a5b0(4);
    if (cVar11 != '\0') {
      ppppuVar17 = (undefined8 ****)appuStack_1b8;
      if (0xf < uStack_1a0) {
        ppppuVar17 = (undefined8 ****)CONCAT71(appuStack_1b8[0]._1_7_,appuStack_1b8[0]._0_1_);
      }
      uVar15 = FUN_18057a310();
      puStack_508 = &UNK_1807e0c60;
      uStack_518 = 0x131d;
      pppuStack_510 = ppppuVar17;
      FUN_18057a4b0(uVar15,4,&UNK_1807e0c10,&UNK_1807e0bc0);
    }
    if ((undefined8 ***)0xf < ppuStack_1e0) {
      __3_YAXPEAX_Z(apppuStack_1f8[0]);
    }
    ppuStack_1e0 = (undefined8 ***)0xf;
    ppuStack_1e8 = (undefined8 ***)0x0;
    apppuStack_1f8[0] = (undefined8 ***)((ulonglong)apppuStack_1f8[0] & 0xffffffffffffff00);
    if (0xf < uStack_1c0) {
      __3_YAXPEAX_Z(CONCAT71(uStack_1d7,uStack_1d8));
    }
    uStack_1c0 = 0xf;
    ppuStack_1c8 = (undefined8 ***)0x0;
    uStack_1d8 = 0;
    if (0xf < uStack_1a0) {
      __3_YAXPEAX_Z(CONCAT71(appuStack_1b8[0]._1_7_,appuStack_1b8[0]._0_1_));
    }
    uStack_1a0 = 0xf;
    uStack_1a8 = 0;
    appuStack_1b8[0]._0_1_ = 0;
    if (7 < uStack_180) {
      __3_YAXPEAX_Z(CONCAT62(uStack_196,uStack_198));
    }
  }
  else {
    cVar11 = FUN_18057a5b0(4);
    if (cVar11 != '\0') {
      uVar15 = FUN_18057a310();
      uStack_518 = 0x1301;
      puVar24 = &UNK_1807e0b90;
code_r0x000180625040:
      FUN_18057a4b0(uVar15,4,puVar24,&UNK_1807e0bc0);
    }
code_r0x000180625055:
    if (7 < uStack_180) {
      __3_YAXPEAX_Z(CONCAT62(uStack_196,uStack_198));
    }
  }
code_r0x0001806261b5:
  _snprintf(param_1 + 0xe0,0x3f,&UNK_1807cb88c,&UNK_1807e0c60);
  *(undefined4 *)(param_1 + 0x1f0) = 99;
  *(undefined1 *)(param_1 + 0x1f5) = 1;
  *(undefined4 *)(param_1 + 0x1e8) = 15000;
  *(undefined4 *)(param_1 + 0x1ec) = 60000;
  *(undefined4 *)(param_1 + 0x1f8) = 30000;
code_r0x000180626510:
  cVar11 = FUN_18057a5b0(2);
  if (cVar11 != '\0') {
    bVar3 = *(byte *)(param_1 + 0x1f5);
    uVar15 = FUN_18057a310();
    uStack_4e8 = *(undefined4 *)(param_1 + 0x1f8);
    uStack_4f0 = *(undefined4 *)(param_1 + 0x1ec);
    uStack_4f8 = *(undefined4 *)(param_1 + 0x1e8);
    uStack_500 = (uint)bVar3;
    puStack_508 = (undefined *)CONCAT44(puStack_508._4_4_,*(undefined4 *)(param_1 + 0x1f0));
    uStack_518 = 0x140a;
    pppuStack_510 = (undefined8 ****)(param_1 + 0xe0);
    FUN_18057a4b0(uVar15,2,&UNK_1807e0de0,&UNK_1807e0bc0);
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_538);
  return;
}

