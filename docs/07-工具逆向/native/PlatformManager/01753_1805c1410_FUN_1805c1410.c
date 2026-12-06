
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805c1410(undefined8 param_1,int param_2,longlong *param_3,longlong *param_4,
                  longlong *param_5)

{
  longlong lVar1;
  code *pcVar2;
  undefined8 *puVar3;
  char cVar4;
  int iVar5;
  int iVar6;
  undefined8 uVar7;
  undefined8 **ppuVar8;
  longlong *plVar9;
  longlong lVar10;
  undefined8 *puVar11;
  longlong *plVar12;
  undefined8 *puVar13;
  longlong *plVar14;
  ulonglong uVar15;
  longlong lVar16;
  undefined8 *puVar17;
  ulonglong uVar18;
  undefined8 *puVar19;
  undefined1 auStack_528 [32];
  undefined4 uStack_508;
  longlong *plStack_500;
  longlong *plStack_4f8;
  longlong *plStack_4e8;
  undefined8 *puStack_4e0;
  undefined8 *puStack_4d8;
  undefined8 uStack_4d0;
  undefined8 *puStack_4c8;
  longlong *plStack_4c0;
  undefined8 *puStack_4b8;
  longlong *plStack_4b0;
  undefined8 *puStack_4a8;
  undefined8 *puStack_4a0;
  undefined8 *puStack_498;
  undefined8 *puStack_490;
  undefined8 uStack_488;
  longlong alStack_480 [2];
  undefined8 uStack_470;
  ulonglong uStack_468;
  undefined1 uStack_460;
  undefined7 uStack_45f;
  undefined8 uStack_450;
  ulonglong uStack_448;
  char acStack_438 [1024];
  ulonglong uStack_38;
  
  uStack_488 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_528;
  plStack_4b0 = param_5;
  plStack_4e8 = param_4;
  plStack_4c0 = param_3;
  if (param_2 == 1) {
    if (param_5 != param_3) {
      lVar16 = *param_5;
      *param_5 = *param_3;
      *param_3 = lVar16;
      lVar16 = param_5[1];
      param_5[1] = param_3[1];
      param_3[1] = lVar16;
    }
  }
  else {
    uStack_468 = 0xf;
    uStack_470 = 0;
    alStack_480[0]._0_1_ = 0;
    acStack_438[0] = '\0';
    func_0x000180746610(acStack_438 + 1,0);
    puStack_4e0 = (undefined8 *)0x0;
    puStack_4d8 = (undefined8 *)0x0;
    uStack_4d0 = 0;
    plVar14 = *(longlong **)*param_3;
    if (plVar14 == (longlong *)*param_3) {
      puVar19 = (undefined8 *)0x0;
    }
    else {
      do {
        cVar4 = FUN_18057a5b0(0);
        if (cVar4 != '\0') {
          plVar9 = plVar14 + 2;
          if (0xf < (ulonglong)plVar14[5]) {
            plVar9 = (longlong *)*plVar9;
          }
          if ((uRam00000001808793b0 & 1) == 0) {
            uRam00000001808793b0 = uRam00000001808793b0 | 1;
            uRam0000000180879360 = 1;
            uRam0000000180879368 = 0;
            uRam0000000180879370 = 0;
            uRam0000000180879378 = 0;
            uRam0000000180879380 = 0;
            uRam0000000180879388 = 0;
            uRam0000000180879390 = 0;
            uRam0000000180879398 = 0;
            uRam00000001808793a0 = 0;
            FUN_180745c88(&UNK_18075e4e0);
          }
          uStack_508 = 0x150;
          plStack_500 = plVar9;
          FUN_18057a4b0(0x180879360,0,&UNK_1807d1618,&UNK_1807d18b8);
          param_4 = plStack_4e8;
        }
        plVar9 = plVar14 + 2;
        plVar12 = plVar9;
        if (0xf < (ulonglong)plVar14[5]) {
          plVar12 = (longlong *)*plVar9;
        }
        uStack_448 = 0xf;
        uStack_450 = 0;
        uStack_460 = 0;
        if ((char)*plVar12 == '\0') {
          lVar16 = 0;
        }
        else {
          lVar16 = -1;
          do {
            lVar16 = lVar16 + 1;
          } while (*(char *)((longlong)plVar12 + lVar16) != '\0');
        }
        FUN_180577de0(&uStack_460,plVar12,lVar16);
        FUN_18058cf50(&uStack_460);
        if (0xf < uStack_448) {
          __3_YAXPEAX_Z(CONCAT71(uStack_45f,uStack_460));
        }
        puVar19 = puStack_4e0;
        uVar18 = (longlong)puStack_4d8 - (longlong)puStack_4e0 >> 5;
        if (uVar18 < 10) {
          cVar4 = FUN_18057a5b0(3);
          if (cVar4 != '\0') {
            if (0xf < (ulonglong)plVar14[5]) {
              plVar9 = (longlong *)*plVar9;
            }
            uVar7 = FUN_18057a310();
            uStack_508 = 0x154;
            plStack_500 = plVar9;
            FUN_18057a4b0(uVar7,3,&UNK_1807d18e8,&UNK_1807d18b8);
          }
        }
        else {
          puVar11 = puStack_4e0;
          if (0xf < (ulonglong)puStack_4e0[3]) {
            puVar11 = (undefined8 *)*puStack_4e0;
          }
          iVar5 = atoi(puVar11);
          puVar11 = (undefined8 *)*param_4;
          cVar4 = *(char *)((longlong)puVar11[1] + 0x19);
          puVar3 = puVar11;
          puVar17 = (undefined8 *)puVar11[1];
          while (cVar4 == '\0') {
            if (*(int *)(puVar17 + 4) < iVar5) {
              puVar13 = (undefined8 *)puVar17[2];
              puVar17 = puVar3;
            }
            else {
              puVar13 = (undefined8 *)*puVar17;
            }
            puVar3 = puVar17;
            puVar17 = puVar13;
            cVar4 = *(char *)((longlong)puVar13 + 0x19);
          }
          if ((puVar3 == puVar11) || (iVar5 < *(int *)(puVar3 + 4))) {
            puStack_4a8 = puVar11;
            ppuVar8 = &puStack_4a8;
          }
          else {
            puStack_498 = puVar3;
            ppuVar8 = &puStack_498;
          }
          if (*ppuVar8 == puVar11) {
            cVar4 = FUN_18057a5b0(3);
            if (cVar4 != '\0') {
              uVar7 = FUN_18057a310();
              plStack_500 = (longlong *)CONCAT44(plStack_500._4_4_,iVar5);
              uStack_508 = 0x15c;
              FUN_18057a4b0(uVar7,3,&UNK_1807d1850,&UNK_1807d18b8);
            }
          }
          else {
            _snprintf(acStack_438,0x3ff,&UNK_1807c90b0,*(undefined4 *)(*ppuVar8 + 5));
            if (acStack_438[0] != '\0') {
              lVar16 = -1;
              do {
                lVar1 = lVar16 + 1;
                lVar16 = lVar16 + 1;
              } while (acStack_438[lVar1] != '\0');
            }
            FUN_180577de0(puVar19);
            if ((ulonglong)puVar19[0xb] < 0x10) {
              puVar11 = puVar19 + 8;
            }
            else {
              puVar11 = (undefined8 *)puVar19[8];
            }
            iVar6 = atoi(puVar11);
            if (iVar6 == iVar5) {
              if (acStack_438[0] == '\0') {
                lVar10 = 0;
              }
              else {
                lVar16 = -1;
                do {
                  lVar10 = lVar16 + 1;
                  lVar1 = lVar16 + 1;
                  lVar16 = lVar10;
                } while (acStack_438[lVar1] != '\0');
              }
              FUN_180577de0(puVar19 + 8,acStack_438,lVar10);
              puVar11 = puVar19 + 0x18;
              if (0xf < (ulonglong)puVar19[0x1b]) {
                puVar11 = (undefined8 *)*puVar11;
              }
              iVar5 = atoi(puVar11);
              if (iVar5 == 0) {
                if ((ulonglong)puVar19[0x13] < 0x10) {
                  puVar11 = puVar19 + 0x10;
                }
                else {
                  puVar11 = (undefined8 *)puVar19[0x10];
                }
                iVar6 = atoi(puVar11);
                if (iVar6 != 990000) {
                  puVar11 = (undefined8 *)*plStack_4e8;
                  cVar4 = *(char *)((longlong)puVar11[1] + 0x19);
                  puVar3 = puVar11;
                  puVar17 = (undefined8 *)puVar11[1];
                  while (cVar4 == '\0') {
                    if (*(int *)(puVar17 + 4) < iVar6) {
                      puVar13 = (undefined8 *)puVar17[2];
                      puVar17 = puVar3;
                    }
                    else {
                      puVar13 = (undefined8 *)*puVar17;
                    }
                    puVar3 = puVar17;
                    puVar17 = puVar13;
                    cVar4 = *(char *)((longlong)puVar13 + 0x19);
                  }
                  if ((puVar3 == puVar11) || (iVar6 < *(int *)(puVar3 + 4))) {
                    puStack_4a0 = puVar11;
                    ppuVar8 = &puStack_4a0;
                  }
                  else {
                    puStack_4b8 = puVar3;
                    ppuVar8 = &puStack_4b8;
                  }
                  if (*ppuVar8 == puVar11) {
                    cVar4 = FUN_18057a5b0(3);
                    if (cVar4 != '\0') {
                      if (0xf < (ulonglong)plVar14[5]) {
                        plVar9 = (longlong *)*plVar9;
                      }
                      uVar7 = FUN_18057a310();
                      plStack_500 = (longlong *)CONCAT44(plStack_500._4_4_,iVar6);
                      uStack_508 = 0x17d;
                      plStack_4f8 = plVar9;
                      FUN_18057a4b0(uVar7,3,&UNK_1807d1630,&UNK_1807d18b8);
                    }
                    goto code_r0x0001805c1b52;
                  }
                  _snprintf(acStack_438,0x3ff,&UNK_1807c90b0,*(undefined4 *)(*ppuVar8 + 5));
                  if (acStack_438[0] == '\0') {
                    lVar10 = 0;
                  }
                  else {
                    lVar16 = -1;
                    do {
                      lVar10 = lVar16 + 1;
                      lVar1 = lVar16 + 1;
                      lVar16 = lVar10;
                    } while (acStack_438[lVar1] != '\0');
                  }
                  FUN_180577de0(puVar19 + 0x10,acStack_438,lVar10);
                }
              }
              puVar11 = puVar19 + 0x24;
              if (0xf < (ulonglong)puVar19[0x27]) {
                puVar11 = (undefined8 *)*puVar11;
              }
              iVar6 = atoi(puVar11);
              if ((iVar5 == 0) && (iVar6 == 0)) {
                if ((ulonglong)puVar19[0x1f] < 0x10) {
                  puVar11 = puVar19 + 0x1c;
                }
                else {
                  puVar11 = (undefined8 *)puVar19[0x1c];
                }
                iVar5 = atoi(puVar11);
                puVar11 = (undefined8 *)*plStack_4e8;
                cVar4 = *(char *)((longlong)puVar11[1] + 0x19);
                puVar3 = puVar11;
                puVar17 = (undefined8 *)puVar11[1];
                while (cVar4 == '\0') {
                  if (*(int *)(puVar17 + 4) < iVar5) {
                    puVar13 = (undefined8 *)puVar17[2];
                    puVar17 = puVar3;
                  }
                  else {
                    puVar13 = (undefined8 *)*puVar17;
                  }
                  puVar3 = puVar17;
                  puVar17 = puVar13;
                  cVar4 = *(char *)((longlong)puVar13 + 0x19);
                }
                if ((puVar3 == puVar11) || (iVar5 < *(int *)(puVar3 + 4))) {
                  puStack_4c8 = puVar11;
                  ppuVar8 = &puStack_4c8;
                }
                else {
                  puStack_490 = puVar3;
                  ppuVar8 = &puStack_490;
                }
                if (*ppuVar8 == puVar11) {
                  cVar4 = FUN_18057a5b0(3);
                  if (cVar4 != '\0') {
                    if (0xf < (ulonglong)plVar14[5]) {
                      plVar9 = (longlong *)*plVar9;
                    }
                    uVar7 = FUN_18057a310();
                    plStack_500 = (longlong *)CONCAT44(plStack_500._4_4_,iVar5);
                    uStack_508 = 0x191;
                    plStack_4f8 = plVar9;
                    FUN_18057a4b0(uVar7,3,&UNK_1807d1680,&UNK_1807d18b8);
                  }
                  goto code_r0x0001805c1b52;
                }
                _snprintf(acStack_438,0x3ff,&UNK_1807c90b0,*(undefined4 *)(*ppuVar8 + 5));
                if (acStack_438[0] == '\0') {
                  lVar10 = 0;
                }
                else {
                  lVar16 = -1;
                  do {
                    lVar10 = lVar16 + 1;
                    lVar1 = lVar16 + 1;
                    lVar16 = lVar10;
                  } while (acStack_438[lVar1] != '\0');
                }
                FUN_180577de0(puVar19 + 0x1c,acStack_438,lVar10);
              }
              uStack_470 = 0;
              plVar9 = alStack_480;
              if (0xf < uStack_468) {
                plVar9 = (longlong *)CONCAT71(alStack_480[0]._1_7_,(undefined1)alStack_480[0]);
              }
              *(undefined1 *)plVar9 = 0;
              uVar15 = 0;
              puVar11 = puVar19;
              if (uVar18 != 0) {
                do {
                  if (uVar15 != 0) {
                    FUN_180581e20(alStack_480,&UNK_1807cd240,3);
                  }
                  FUN_180581d00(alStack_480,puVar11,0,0xffffffffffffffff);
                  uVar15 = uVar15 + 1;
                  puVar11 = puVar11 + 4;
                } while (uVar15 < uVar18);
              }
              cVar4 = FUN_18057a5b0(0);
              if (cVar4 != '\0') {
                plVar9 = alStack_480;
                if (0xf < uStack_468) {
                  plVar9 = (longlong *)CONCAT71(alStack_480[0]._1_7_,(undefined1)alStack_480[0]);
                }
                uVar7 = FUN_18057a310();
                uStack_508 = 0x1a2;
                plStack_500 = plVar9;
                FUN_18057a4b0(uVar7,0,&UNK_1807d1760,&UNK_1807d18b8);
              }
              plVar9 = plStack_4b0;
              lVar16 = *plStack_4b0;
              lVar10 = FUN_1805a2d50(plStack_4b0,lVar16,*(undefined8 *)(lVar16 + 8),alStack_480);
              lVar1 = plVar9[1];
              if (lVar1 == 0x555555555555554) {
                __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
                pcVar2 = (code *)swi(3);
                (*pcVar2)();
                return;
              }
              plVar9[1] = lVar1 + 1;
              *(longlong *)(lVar16 + 8) = lVar10;
              **(longlong **)(lVar10 + 8) = lVar10;
            }
            else {
              cVar4 = FUN_18057a5b0(3);
              if (cVar4 != '\0') {
                uVar7 = FUN_18057a310();
                plStack_4f8 = (longlong *)CONCAT44(plStack_4f8._4_4_,iVar5);
                plStack_500 = (longlong *)CONCAT44(plStack_500._4_4_,iVar6);
                uStack_508 = 0x169;
                FUN_18057a4b0(uVar7,3,&UNK_1807d1888,&UNK_1807d18b8);
              }
            }
          }
        }
code_r0x0001805c1b52:
        plVar14 = (longlong *)*plVar14;
        param_4 = plStack_4e8;
      } while (plVar14 != (longlong *)*plStack_4c0);
    }
    puVar3 = puStack_4d8;
    puVar11 = puVar19;
    if (puVar19 != (undefined8 *)0x0) {
      for (; puVar11 != puVar3; puVar11 = puVar11 + 4) {
        if (0xf < (ulonglong)puVar11[3]) {
          __3_YAXPEAX_Z(*puVar11);
        }
        puVar11[3] = 0xf;
        puVar11[2] = 0;
        *(undefined1 *)puVar11 = 0;
      }
      __3_YAXPEAX_Z(puVar19);
    }
    if (0xf < uStack_468) {
      __3_YAXPEAX_Z(CONCAT71(alStack_480[0]._1_7_,(undefined1)alStack_480[0]));
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_528);
  return;
}

