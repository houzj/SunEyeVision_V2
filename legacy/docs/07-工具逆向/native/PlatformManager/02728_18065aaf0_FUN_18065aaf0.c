
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18065aaf0(undefined8 param_1,char *param_2,longlong *param_3,undefined8 param_4,
                  undefined4 *param_5)

{
  int *piVar1;
  undefined1 *puVar2;
  undefined4 uVar3;
  undefined4 *puVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  char cVar7;
  undefined4 uVar8;
  undefined4 uVar9;
  int iVar10;
  int iVar11;
  undefined8 uVar12;
  longlong lVar13;
  undefined8 *puVar14;
  longlong *plVar15;
  longlong *plVar16;
  longlong *plVar17;
  longlong *plVar18;
  undefined *puVar19;
  longlong lVar20;
  longlong lVar21;
  bool bVar22;
  undefined4 uVar23;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_498 [32];
  longlong *plStack_478;
  undefined8 uStack_470;
  longlong *plStack_468;
  longlong *plStack_460;
  undefined4 uStack_458;
  undefined1 *puStack_448;
  undefined4 auStack_438 [2];
  longlong *plStack_430;
  longlong *plStack_428;
  int iStack_420;
  undefined4 uStack_41c;
  undefined *puStack_418;
  longlong *plStack_410;
  undefined8 uStack_408;
  longlong lStack_400;
  longlong *plStack_3f8;
  undefined4 *puStack_3f0;
  longlong lStack_3e8;
  undefined8 *puStack_3e0;
  longlong lStack_3d8;
  undefined8 uStack_3d0;
  longlong lStack_3c8;
  undefined8 uStack_3c0;
  undefined1 uStack_3b8;
  undefined7 uStack_3b7;
  undefined8 uStack_3a8;
  ulonglong uStack_3a0;
  undefined1 uStack_398;
  undefined7 uStack_397;
  undefined8 uStack_388;
  ulonglong uStack_380;
  undefined1 uStack_378;
  undefined7 uStack_377;
  undefined8 uStack_368;
  ulonglong uStack_360;
  int aiStack_358 [2];
  undefined4 uStack_350;
  int iStack_34c;
  undefined4 uStack_348;
  undefined4 uStack_344;
  undefined1 auStack_340 [32];
  longlong alStack_320 [12];
  undefined1 auStack_2c0 [40];
  int iStack_298;
  undefined1 auStack_294 [4];
  int iStack_290;
  char acStack_28c [384];
  char acStack_10c [68];
  undefined1 uStack_c8;
  undefined1 auStack_c7 [127];
  ulonglong uStack_48;
  
  uStack_3c0 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_498;
  puStack_3f0 = param_5;
  if (((param_2 == (char *)0x0) || (param_3 == (longlong *)0x0)) || (param_5 == (undefined4 *)0x0))
  {
    cVar7 = FUN_18057a5b0(4);
    if (cVar7 != '\0') {
      uVar12 = FUN_18057a310();
      plStack_478 = (longlong *)CONCAT44(plStack_478._4_4_,0x210);
      FUN_18057a4b0(uVar12,4,&UNK_1807cae80,&UNK_1807e6830);
    }
    goto code_r0x00018065b4ed;
  }
  puStack_3e0 = (undefined8 *)0x0;
  lStack_3d8 = 0;
  lVar13 = 0;
  uStack_3d0 = 0;
  uStack_360 = 0xf;
  uStack_368 = 0;
  uStack_378 = 0;
  if (*param_2 != '\0') {
    lVar13 = -1;
    do {
      lVar13 = lVar13 + 1;
    } while (param_2[lVar13] != '\0');
  }
  FUN_180577de0(&uStack_378,param_2,lVar13);
  FUN_18058cf50(&uStack_378,&UNK_1807cc60c,&puStack_3e0);
  if (0xf < uStack_360) {
    __3_YAXPEAX_Z(CONCAT71(uStack_377,uStack_378));
  }
  puVar5 = puStack_3e0;
  if ((ulonglong)(lStack_3d8 - (longlong)puStack_3e0 >> 5) < 3) {
    cVar7 = FUN_18057a5b0(4);
    if (cVar7 != '\0') {
      uVar12 = FUN_18057a310();
      plStack_478 = (longlong *)CONCAT44(plStack_478._4_4_,0x218);
      FUN_18057a4b0(uVar12,4,&UNK_1807e6860,&UNK_1807e6830);
    }
  }
  else {
    puVar14 = puStack_3e0;
    if (0xf < (ulonglong)puStack_3e0[3]) {
      puVar14 = (undefined8 *)*puStack_3e0;
    }
    uVar8 = atoi(puVar14);
    plVar15 = puVar5 + 4;
    if (0xf < (ulonglong)puVar5[7]) {
      plVar15 = (longlong *)*plVar15;
    }
    uVar9 = atoi(plVar15);
    plVar15 = puVar5 + 8;
    auStack_438[0] = uVar9;
    cVar7 = FUN_18057a5b0(2);
    if (cVar7 != '\0') {
      plVar17 = plVar15;
      if (0xf < (ulonglong)puVar5[0xb]) {
        plVar17 = (longlong *)*plVar15;
      }
      uVar12 = FUN_18057a310();
      plStack_468 = (longlong *)CONCAT44(plStack_468._4_4_,uVar9);
      uStack_470 = (undefined1 *)CONCAT44(uStack_470._4_4_,uVar8);
      plStack_478 = (longlong *)CONCAT44(plStack_478._4_4_,0x21e);
      plStack_460 = plVar17;
      FUN_18057a4b0(uVar12,2,&UNK_1807e65b0,&UNK_1807e6830);
    }
    iStack_420 = 1;
    lStack_400 = 0;
    plStack_3f8 = (longlong *)0x0;
    uStack_41c = 0;
    plStack_478 = &lStack_400;
    iVar10 = FUN_1806599c0(0,uVar8,&iStack_420,&uStack_41c);
    if (iVar10 == 0) {
      lVar13 = FUN_1805d32d0();
      cVar7 = FUN_1806982f0(lVar13 + 0x7d490,uVar9);
      if (cVar7 == '\0') {
        lStack_3c8 = *param_3;
        plStack_430 = param_3 + 1;
        lStack_3e8 = *(longlong *)((longlong)plStack_430 + lStack_3c8);
        plStack_410 = (longlong *)((longlong)plStack_430 + lStack_3c8) + 1;
        plVar17 = (longlong *)((longlong)plStack_410 + lStack_3e8);
        iStack_298 = 0;
        func_0x000180746610(auStack_294,0,0x1c8);
        iVar10 = iStack_420;
        puVar2 = (undefined1 *)*plVar17;
        if (puVar2 == (undefined1 *)0x1cc) {
          lVar13 = 3;
          plVar6 = (longlong *)&iStack_298;
          plVar17 = plVar17 + 1;
          do {
            plVar18 = plVar17;
            plVar16 = plVar6;
            lVar20 = plVar18[1];
            *plVar16 = *plVar18;
            plVar16[1] = lVar20;
            lVar20 = plVar18[3];
            plVar16[2] = plVar18[2];
            plVar16[3] = lVar20;
            lVar20 = plVar18[5];
            plVar16[4] = plVar18[4];
            plVar16[5] = lVar20;
            lVar20 = plVar18[7];
            plVar16[6] = plVar18[6];
            plVar16[7] = lVar20;
            lVar20 = plVar18[9];
            plVar16[8] = plVar18[8];
            plVar16[9] = lVar20;
            lVar20 = plVar18[0xb];
            plVar16[10] = plVar18[10];
            plVar16[0xb] = lVar20;
            lVar20 = plVar18[0xd];
            plVar16[0xc] = plVar18[0xc];
            plVar16[0xd] = lVar20;
            lVar20 = plVar18[0xf];
            plVar16[0xe] = plVar18[0xe];
            plVar16[0xf] = lVar20;
            lVar13 = lVar13 + -1;
            plVar6 = plVar16 + 0x10;
            plVar17 = plVar18 + 0x10;
          } while (lVar13 != 0);
          lVar13 = plVar18[0x11];
          plVar16[0x10] = plVar18[0x10];
          plVar16[0x11] = lVar13;
          lVar13 = plVar18[0x13];
          plVar16[0x12] = plVar18[0x12];
          plVar16[0x13] = lVar13;
          uVar23 = *(undefined4 *)((longlong)plVar18 + 0xa4);
          lVar13 = plVar18[0x15];
          uVar3 = *(undefined4 *)((longlong)plVar18 + 0xac);
          *(int *)(plVar16 + 0x14) = (int)plVar18[0x14];
          *(undefined4 *)((longlong)plVar16 + 0xa4) = uVar23;
          *(int *)(plVar16 + 0x15) = (int)lVar13;
          *(undefined4 *)((longlong)plVar16 + 0xac) = uVar3;
          uVar23 = *(undefined4 *)((longlong)plVar18 + 0xb4);
          lVar13 = plVar18[0x17];
          uVar3 = *(undefined4 *)((longlong)plVar18 + 0xbc);
          *(int *)(plVar16 + 0x16) = (int)plVar18[0x16];
          *(undefined4 *)((longlong)plVar16 + 0xb4) = uVar23;
          *(int *)(plVar16 + 0x17) = (int)lVar13;
          *(undefined4 *)((longlong)plVar16 + 0xbc) = uVar3;
          plVar16[0x18] = plVar18[0x18];
          *(int *)(plVar16 + 0x19) = (int)plVar18[0x19];
          puStack_418 = &UNK_1807ea4f0;
          if (iStack_298 - 3U < 6) {
            cVar7 = FUN_18069f130(&puStack_418,plVar15);
            if (cVar7 == '\0') {
code_r0x00018065af49:
              GetTickCount64();
              uStack_3a0 = 0xf;
              lVar13 = 0;
              uStack_3a8 = 0;
              uStack_3b8 = 0;
              FUN_180577de0(&uStack_3b8,&UNK_1807c90ad,0);
              uStack_380 = 0xf;
              uStack_388 = 0;
              uStack_398 = 0;
              if (acStack_10c[0] != '\0') {
                lVar20 = -1;
                do {
                  lVar13 = lVar20 + 1;
                  lVar21 = lVar20 + 1;
                  lVar20 = lVar13;
                } while (acStack_10c[lVar21] != '\0');
              }
              FUN_180577de0(&uStack_398,acStack_10c,lVar13);
              plVar17 = plVar15;
              if (0xf < (ulonglong)puVar5[0xb]) {
                plVar17 = (longlong *)*plVar15;
              }
              uVar12 = FUN_1805d32d0();
              uVar23 = uStack_41c;
              puStack_448 = &uStack_3b8;
              plStack_460 = (longlong *)CONCAT44(plStack_460._4_4_,iVar10);
              plStack_468 = (longlong *)CONCAT71(plStack_468._1_7_,iVar10 == 0x14);
              plStack_478 = plVar17;
              uStack_470 = &uStack_398;
              uStack_458 = uVar8;
              iVar11 = FUN_1805f1da0(uVar12,uStack_41c,uVar9,acStack_28c);
              if (0xf < uStack_380) {
                __3_YAXPEAX_Z(CONCAT71(uStack_397,uStack_398));
              }
              if (iVar11 == 0) {
                FUN_1805971d0(aiStack_358);
                uStack_350 = uVar23;
                aiStack_358[0] = iStack_298;
                uStack_348 = 1;
                iStack_34c = iStack_290;
                uStack_344 = uVar9;
                if (alStack_320 != plVar15) {
                  FUN_180577f30(alStack_320,plVar15,0,0xffffffffffffffff);
                }
                if (acStack_28c[0] == '\0') {
                  lVar21 = 0;
                }
                else {
                  lVar13 = -1;
                  do {
                    lVar21 = lVar13 + 1;
                    lVar20 = lVar13 + 1;
                    lVar13 = lVar21;
                  } while (acStack_28c[lVar20] != '\0');
                }
                FUN_180577de0(auStack_340,acStack_28c,lVar21);
                if (acStack_10c[0] == '\0') {
                  lVar21 = 0;
                }
                else {
                  lVar13 = -1;
                  do {
                    lVar21 = lVar13 + 1;
                    lVar20 = lVar13 + 1;
                    lVar13 = lVar21;
                  } while (acStack_10c[lVar20] != '\0');
                }
                FUN_180577de0(auStack_2c0,acStack_10c,lVar21);
                lVar13 = FUN_1805d32d0();
                iVar11 = FUN_180697dc0(lVar13 + 0x7d490,aiStack_358);
                if (iVar11 == 0) {
                  bVar22 = iStack_34c != 0;
                  uVar12 = FUN_1805d32d0();
                  iVar11 = FUN_1805e6ed0(uVar12,uVar9,bVar22,1);
                  if (iVar11 == 0) {
                    uStack_c8 = 0;
                    func_0x000180746610(auStack_c7,0,0x7f);
                    plStack_478 = (longlong *)&UNK_1807e6908;
                    _snprintf(&uStack_c8,0x7f,&UNK_1807e3128,uVar9);
                    uVar12 = FUN_1805d32d0();
                    iVar11 = FUN_1805f62e0(uVar12,&uStack_c8,plStack_430,lStack_3c8);
                    if (iVar11 == 0) {
                      uVar12 = FUN_1805d32d0();
                      FUN_1805d6520(uVar12,&plStack_430,uVar9);
                      if (plStack_430 != (longlong *)0x0) {
                        FUN_1806b8120(plStack_430,uVar9,plStack_410,lStack_3e8);
                        uVar23 = FUN_1806a3820(lStack_400,uVar9);
                        if (iVar10 == 0x14) {
                          uStack_408 = 0;
                          plVar17 = (longlong *)FUN_1805a18b0(uVar23,0,0);
                          plStack_410 = plVar17;
                          lVar13 = FUN_1805a2b50(extraout_XMM0_Da,plVar17,plVar17[1],auStack_438);
                          uStack_408 = 1;
                          plVar17[1] = lVar13;
                          **(longlong **)(lVar13 + 8) = lVar13;
                          uVar12 = FUN_1805d32d0();
                          iVar10 = FUN_1805ec5a0(uVar12,uVar8,&plStack_410);
                          if (iVar10 != 0) {
                            FUN_18059eef0(&plStack_410);
                            goto code_r0x00018065b36b;
                          }
                          FUN_18059eef0(&plStack_410);
                        }
                        puVar4 = puStack_3f0;
                        *puStack_3f0 = uVar9;
                        puStack_3f0[1] = iStack_298;
                        _snprintf(puStack_3f0 + 2,0x7f,&UNK_1807cb88c,acStack_28c);
                        uVar12 = func_0x000180577f10(plVar15);
                        _snprintf(puVar4 + 0x22,0xff,&UNK_1807cb88c,uVar12);
                        plVar15 = plStack_428;
                        if (plStack_428 != (longlong *)0x0) {
                          LOCK();
                          plVar17 = plStack_428 + 1;
                          *(int *)plVar17 = (int)*plVar17 + -1;
                          UNLOCK();
                          if ((int)*plVar17 == 0) {
                            (**(code **)*plStack_428)(plStack_428);
                            LOCK();
                            piVar1 = (int *)((longlong)plVar15 + 0xc);
                            *piVar1 = *piVar1 + -1;
                            UNLOCK();
                            if (*piVar1 == 0) {
                              (**(code **)(*plStack_428 + 8))();
                            }
                          }
                        }
                        FUN_18059dba0(aiStack_358);
                        goto code_r0x00018065b449;
                      }
                      cVar7 = FUN_18057a5b0(4);
                      if (cVar7 != '\0') {
                        if (0xf < (ulonglong)puVar5[0xb]) {
                          plVar15 = (longlong *)*plVar15;
                        }
                        uVar12 = FUN_18057a310();
                        uStack_470 = (undefined1 *)CONCAT44(uStack_470._4_4_,uVar9);
                        plStack_478 = (longlong *)CONCAT44(plStack_478._4_4_,0x29a);
                        plStack_468 = plVar15;
                        FUN_18057a4b0(uVar12,4,&UNK_1807e62c8,&UNK_1807e6830);
                      }
code_r0x00018065b36b:
                      plVar15 = plStack_428;
                      if (plStack_428 != (longlong *)0x0) {
                        LOCK();
                        plVar17 = plStack_428 + 1;
                        *(int *)plVar17 = (int)*plVar17 + -1;
                        UNLOCK();
                        uVar9 = auStack_438[0];
                        if ((int)*plVar17 == 0) {
                          (**(code **)*plStack_428)(plStack_428);
                          LOCK();
                          piVar1 = (int *)((longlong)plVar15 + 0xc);
                          *piVar1 = *piVar1 + -1;
                          UNLOCK();
                          uVar9 = auStack_438[0];
                          if (*piVar1 == 0) {
                            (**(code **)(*plStack_428 + 8))();
                            uVar9 = auStack_438[0];
                          }
                        }
                      }
                    }
                    else {
                      cVar7 = FUN_18057a5b0(4);
                      if (cVar7 != '\0') {
                        uVar12 = FUN_18057a310();
                        uStack_470 = (undefined1 *)CONCAT44(uStack_470._4_4_,iVar11);
                        plStack_478 = (longlong *)CONCAT44(plStack_478._4_4_,0x292);
                        FUN_18057a4b0(uVar12,4,&UNK_1807e69d0,&UNK_1807e6830);
                      }
                    }
                  }
                  else {
                    cVar7 = FUN_18057a5b0(4);
                    if (cVar7 != '\0') {
                      uVar12 = FUN_18057a310();
                      plStack_478 = (longlong *)CONCAT44(plStack_478._4_4_,0x288);
                      FUN_18057a4b0(uVar12,4,&UNK_1807e6748,&UNK_1807e6830);
                    }
                  }
                }
                else {
                  cVar7 = FUN_18057a5b0(4);
                  if (cVar7 != '\0') {
                    uVar12 = FUN_18057a310();
                    plStack_478 = (longlong *)CONCAT44(plStack_478._4_4_,0x27e);
                    FUN_18057a4b0(uVar12,4,&UNK_1807d68a8,&UNK_1807e6830);
                  }
                }
                FUN_18059dba0(aiStack_358);
                uVar12 = FUN_1805d32d0();
                FUN_1805e53f0(uVar12,uVar9);
              }
              else {
                cVar7 = FUN_18057a5b0(4);
                if (cVar7 != '\0') {
                  uVar12 = FUN_18057a310();
                  plStack_478 = (longlong *)CONCAT44(plStack_478._4_4_,0x269);
                  FUN_18057a4b0(uVar12,4,&UNK_1807e6708,&UNK_1807e6830);
                }
              }
code_r0x00018065b449:
              if (0xf < uStack_3a0) {
                __3_YAXPEAX_Z(CONCAT71(uStack_3b7,uStack_3b8));
              }
              uStack_3a0 = 0xf;
              uStack_3a8 = 0;
              uStack_3b8 = 0;
            }
            else {
              cVar7 = FUN_18057a5b0(4);
              if (cVar7 != '\0') {
                uVar12 = FUN_18057a310();
                plStack_478 = (longlong *)CONCAT44(plStack_478._4_4_,0x252);
                puVar19 = &UNK_1807e67e0;
code_r0x00018065af2b:
                uStack_470 = (undefined1 *)CONCAT44(uStack_470._4_4_,uVar9);
                FUN_18057a4b0(uVar12,4,puVar19,&UNK_1807e6830);
              }
            }
          }
          else {
            cVar7 = FUN_18069cab0(&puStack_418,iStack_420,uVar8,plVar15);
            if (cVar7 == '\0') goto code_r0x00018065af49;
            cVar7 = FUN_18057a5b0(4);
            if (cVar7 != '\0') {
              uVar12 = FUN_18057a310();
              plStack_478 = (longlong *)CONCAT44(plStack_478._4_4_,0x25a);
              puVar19 = &UNK_1807e66e0;
              goto code_r0x00018065af2b;
            }
          }
          puStack_418 = &UNK_1807ea080;
        }
        else {
          cVar7 = FUN_18057a5b0(4);
          if (cVar7 != '\0') {
            uVar12 = FUN_18057a310();
            plStack_468 = (longlong *)0x1cc;
            plStack_478 = (longlong *)CONCAT44(plStack_478._4_4_,0x245);
            uStack_470 = puVar2;
            FUN_18057a4b0(uVar12,4,&UNK_1807e6880,&UNK_1807e6830);
          }
        }
      }
      else {
        cVar7 = FUN_18057a5b0(4);
        if (cVar7 != '\0') {
          uVar12 = FUN_18057a310();
          uStack_470 = (undefined1 *)CONCAT44(uStack_470._4_4_,uVar9);
          plStack_478 = (longlong *)CONCAT44(plStack_478._4_4_,0x22e);
          FUN_18057a4b0(uVar12,4,&UNK_1807e6608,&UNK_1807e6830);
        }
      }
    }
    else {
      cVar7 = FUN_18057a5b0(4);
      if (cVar7 != '\0') {
        uVar12 = FUN_18057a310();
        plStack_478 = (longlong *)CONCAT44(plStack_478._4_4_,0x227);
        FUN_18057a4b0(uVar12,4,&UNK_1807e65f0,&UNK_1807e6830);
      }
    }
    plVar15 = plStack_3f8;
    if (plStack_3f8 != (longlong *)0x0) {
      LOCK();
      plVar17 = plStack_3f8 + 1;
      *(int *)plVar17 = (int)*plVar17 + -1;
      UNLOCK();
      if ((int)*plVar17 == 0) {
        (**(code **)*plStack_3f8)(plStack_3f8);
        LOCK();
        piVar1 = (int *)((longlong)plVar15 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plStack_3f8 + 8))();
        }
      }
    }
  }
  FUN_18059f930(&puStack_3e0);
code_r0x00018065b4ed:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_498);
  return;
}

