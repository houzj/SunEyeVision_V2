
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

ulonglong FUN_18009cfa0(undefined8 param_1,int *param_2,int param_3,longlong *param_4,
                       longlong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  int iVar4;
  bool bVar5;
  int iVar6;
  int iVar7;
  int iVar8;
  int *piVar9;
  char cVar10;
  ulonglong uVar11;
  undefined8 uVar12;
  void *pvVar13;
  longlong lVar14;
  undefined8 *puVar15;
  undefined8 **ppuVar16;
  undefined8 *puVar17;
  undefined8 *puVar18;
  ulonglong uVar19;
  int *piVar20;
  undefined8 *puVar21;
  int *piVar22;
  undefined8 *puVar23;
  int iVar24;
  longlong *plVar25;
  int *piVar26;
  ulonglong uVar27;
  undefined1 auStack_3e8 [32];
  int *local_3c8;
  undefined8 *local_3c0;
  int local_3b8;
  undefined8 *local_3b0;
  undefined8 *local_3a8;
  undefined8 *local_3a0;
  int local_398;
  int local_394;
  longlong *local_390;
  int *local_388;
  longlong *plStack_380;
  int local_378;
  int local_374;
  int local_370;
  undefined8 local_368;
  undefined8 *local_360;
  undefined8 *local_358;
  undefined8 *local_350;
  undefined8 *local_348;
  undefined8 *local_340;
  undefined8 *local_338;
  undefined8 *local_330;
  undefined8 *local_328;
  undefined8 local_320;
  undefined1 local_318;
  undefined7 uStack_317;
  undefined8 local_308;
  ulonglong local_300;
  undefined1 local_2f8;
  undefined7 uStack_2f7;
  undefined8 local_2e8;
  ulonglong local_2e0;
  undefined1 local_2d8;
  undefined7 uStack_2d7;
  undefined8 local_2c8;
  ulonglong local_2c0;
  void *local_2b8 [3];
  ulonglong local_2a0;
  undefined1 local_298 [464];
  undefined8 local_c8;
  undefined8 uStack_c0;
  undefined8 local_b8;
  undefined8 uStack_b0;
  undefined8 local_a8;
  undefined8 uStack_a0;
  undefined8 local_98;
  undefined8 uStack_90;
  undefined8 local_88;
  undefined8 uStack_80;
  undefined8 local_78;
  undefined8 uStack_70;
  int local_68;
  int iStack_64;
  int iStack_60;
  int iStack_5c;
  int local_58;
  int iStack_54;
  int iStack_50;
  int iStack_4c;
  ulonglong local_48;
  
  local_320 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_3e8;
  if (param_2 == (int *)0x0) {
    uVar11 = 0xe0000001;
  }
  else {
    iVar24 = *param_2;
    local_390 = param_4;
    local_368 = param_1;
    if (iVar24 == param_3) {
      iVar24 = param_2[1];
      param_2 = param_2 + 2;
      local_394 = iVar24;
      cVar10 = FUN_18001dbc0(2);
      if (cVar10 != '\0') {
        uVar12 = FUN_18001db50();
        local_3c0 = (undefined8 *)CONCAT44(local_3c0._4_4_,iVar24);
        local_3c8 = (int *)CONCAT44(local_3c8._4_4_,0x1e5);
        FUN_180015b40(uVar12,2,"[%s@%d] there contains %d module\'s binding info",
                      "CGlobalVarBindingMgr::ReadBindingInfoFromMem");
      }
      uVar11 = 0;
      uVar19 = uVar11;
      while (local_378 = (int)uVar19, local_378 < iVar24) {
        local_374 = *param_2;
        puVar17 = (undefined8 *)*local_390;
        cVar10 = *(char *)((longlong)puVar17[1] + 0x19);
        puVar18 = puVar17;
        puVar23 = (undefined8 *)puVar17[1];
        while (cVar10 == '\0') {
          if (*(int *)((longlong)puVar23 + 0x1c) < local_374) {
            puVar15 = (undefined8 *)puVar23[2];
            puVar23 = puVar18;
          }
          else {
            puVar15 = (undefined8 *)*puVar23;
          }
          puVar18 = puVar23;
          puVar23 = puVar15;
          cVar10 = *(char *)((longlong)puVar15 + 0x19);
        }
        if ((puVar18 == puVar17) || (local_374 < *(int *)((longlong)puVar18 + 0x1c))) {
          local_350 = puVar17;
          ppuVar16 = &local_350;
        }
        else {
          local_340 = puVar18;
          ppuVar16 = &local_340;
        }
        iVar24 = local_374;
        if (*ppuVar16 != puVar17) {
          iVar24 = *(int *)(*ppuVar16 + 4);
        }
        local_370 = param_2[1];
        param_2 = param_2 + 2;
        uVar19 = uVar11;
        plVar25 = local_390;
        while (iVar3 = local_370, local_398 = (int)uVar19, local_398 < local_370) {
          local_c8 = *(undefined8 *)param_2;
          uStack_c0 = *(undefined8 *)(param_2 + 2);
          local_b8 = *(undefined8 *)(param_2 + 4);
          uStack_b0 = *(undefined8 *)(param_2 + 6);
          local_a8 = *(undefined8 *)(param_2 + 8);
          uStack_a0 = *(undefined8 *)(param_2 + 10);
          local_98 = *(undefined8 *)(param_2 + 0xc);
          uStack_90 = *(undefined8 *)(param_2 + 0xe);
          local_88 = *(undefined8 *)(param_2 + 0x10);
          uStack_80 = *(undefined8 *)(param_2 + 0x12);
          local_78 = *(undefined8 *)(param_2 + 0x14);
          uStack_70 = *(undefined8 *)(param_2 + 0x16);
          local_68 = param_2[0x18];
          iStack_64 = param_2[0x19];
          iStack_60 = param_2[0x1a];
          iStack_5c = param_2[0x1b];
          local_58 = param_2[0x1c];
          iStack_54 = param_2[0x1d];
          iStack_50 = param_2[0x1e];
          iStack_4c = param_2[0x1f];
          pvVar13 = operator_new(0x110);
          local_388 = (int *)0x0;
          plStack_380 = (longlong *)0x0;
          FUN_18007ea80(&local_388,pvVar13);
          piVar26 = local_388;
          iVar3 = param_2[0x20];
          *local_388 = param_2[0x21];
          lVar14 = 2;
          piVar2 = local_388 + 1;
          piVar9 = param_2 + 0x22;
          do {
            piVar22 = piVar9;
            piVar20 = piVar2;
            uVar12 = *(undefined8 *)(piVar22 + 2);
            *(undefined8 *)piVar20 = *(undefined8 *)piVar22;
            *(undefined8 *)(piVar20 + 2) = uVar12;
            uVar12 = *(undefined8 *)(piVar22 + 6);
            *(undefined8 *)(piVar20 + 4) = *(undefined8 *)(piVar22 + 4);
            *(undefined8 *)(piVar20 + 6) = uVar12;
            uVar12 = *(undefined8 *)(piVar22 + 10);
            *(undefined8 *)(piVar20 + 8) = *(undefined8 *)(piVar22 + 8);
            *(undefined8 *)(piVar20 + 10) = uVar12;
            uVar12 = *(undefined8 *)(piVar22 + 0xe);
            *(undefined8 *)(piVar20 + 0xc) = *(undefined8 *)(piVar22 + 0xc);
            *(undefined8 *)(piVar20 + 0xe) = uVar12;
            uVar12 = *(undefined8 *)(piVar22 + 0x12);
            *(undefined8 *)(piVar20 + 0x10) = *(undefined8 *)(piVar22 + 0x10);
            *(undefined8 *)(piVar20 + 0x12) = uVar12;
            uVar12 = *(undefined8 *)(piVar22 + 0x16);
            *(undefined8 *)(piVar20 + 0x14) = *(undefined8 *)(piVar22 + 0x14);
            *(undefined8 *)(piVar20 + 0x16) = uVar12;
            iVar4 = piVar22[0x18];
            iVar6 = piVar22[0x19];
            iVar7 = piVar22[0x1a];
            iVar8 = piVar22[0x1b];
            piVar20[0x18] = iVar4;
            piVar20[0x19] = iVar6;
            piVar20[0x1a] = iVar7;
            piVar20[0x1b] = iVar8;
            iVar6 = piVar22[0x1d];
            iVar7 = piVar22[0x1e];
            iVar8 = piVar22[0x1f];
            piVar20[0x1c] = piVar22[0x1c];
            piVar20[0x1d] = iVar6;
            piVar20[0x1e] = iVar7;
            piVar20[0x1f] = iVar8;
            lVar14 = lVar14 + -1;
            piVar2 = piVar20 + 0x20;
            piVar9 = piVar22 + 0x20;
          } while (lVar14 != 0);
          *(undefined8 *)(piVar20 + 0x20) = *(undefined8 *)(piVar22 + 0x20);
          piVar20[0x22] = piVar22[0x22];
          param_2 = param_2 + 0x65;
          puVar17 = (undefined8 *)*plVar25;
          cVar10 = *(char *)((longlong)puVar17[1] + 0x19);
          puVar18 = puVar17;
          puVar23 = (undefined8 *)puVar17[1];
          while (cVar10 == '\0') {
            if (*(int *)((longlong)puVar23 + 0x1c) < local_388[0x23]) {
              puVar15 = (undefined8 *)puVar23[2];
              puVar23 = puVar18;
            }
            else {
              puVar15 = (undefined8 *)*puVar23;
            }
            puVar18 = puVar23;
            puVar23 = puVar15;
            cVar10 = *(char *)((longlong)puVar15 + 0x19);
          }
          if ((puVar18 == puVar17) || (local_388[0x23] < *(int *)((longlong)puVar18 + 0x1c))) {
            local_330 = puVar17;
            ppuVar16 = &local_330;
          }
          else {
            local_328 = puVar18;
            ppuVar16 = &local_328;
          }
          if (*ppuVar16 == puVar17) {
            if (plVar25[1] == 0) goto LAB_18009d2dc;
            if (plStack_380 != (longlong *)0x0) {
              LOCK();
              plVar1 = plStack_380 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 != 0) goto LAB_18009d76e;
              goto LAB_18009d74b;
            }
          }
          else {
            local_388[0x23] = *(int *)(*ppuVar16 + 4);
LAB_18009d2dc:
            FUN_18007d820(iVar4,local_388);
            if ((DAT_1802b2218 & 1) == 0) {
              DAT_1802b2218 = DAT_1802b2218 | 1;
              _DAT_1802b2230 = 1;
              DAT_1802b2238 = 0;
              DAT_1802b2240 = (longlong *)0x0;
              uRam00000001802b2248 = 0;
              DAT_1802b2250 = 0;
              uRam00000001802b2258 = 0;
              DAT_1802b2260 = 0;
              uRam00000001802b2268 = 0;
              _DAT_1802b2270 = 0;
              atexit(thunk_FUN_18001da80);
            }
            plVar25 = DAT_1802b2240;
            lVar14 = DAT_1802b2238;
            if (DAT_1802b2240 != (longlong *)0x0) {
              LOCK();
              *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
              UNLOCK();
              piVar26 = local_388;
            }
            if (lVar14 == 0) {
              if (plVar25 != (longlong *)0x0) {
                LOCK();
                plVar1 = plVar25 + 1;
                *(int *)plVar1 = (int)*plVar1 + -1;
                UNLOCK();
                piVar26 = local_388;
                if ((int)*plVar1 == 0) {
                  (**(code **)*plVar25)(plVar25);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar25 + 0xc);
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  piVar26 = local_388;
                  if (*piVar2 == 0) {
                    (**(code **)(*plVar25 + 8))(plVar25);
                    piVar26 = local_388;
                  }
                }
              }
              bVar5 = false;
            }
            else {
              bVar5 = *(int *)(lVar14 + 0x40) < 3;
              piVar26 = local_388;
              if (plVar25 != (longlong *)0x0) {
                LOCK();
                plVar1 = plVar25 + 1;
                *(int *)plVar1 = (int)*plVar1 + -1;
                UNLOCK();
                if ((int)*plVar1 == 0) {
                  (**(code **)*plVar25)(plVar25);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar25 + 0xc);
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  piVar26 = local_388;
                  if (*piVar2 == 0) {
                    (**(code **)(*plVar25 + 8))(plVar25);
                    piVar26 = local_388;
                  }
                }
              }
            }
            if (bVar5) {
              puVar17 = (undefined8 *)FUN_180107500(local_2b8,local_298);
              puVar18 = (undefined8 *)FUN_180107710(&local_2d8,iVar3);
              if (0xf < (ulonglong)puVar17[3]) {
                puVar17 = (undefined8 *)*puVar17;
              }
              if (0xf < (ulonglong)puVar18[3]) {
                puVar18 = (undefined8 *)*puVar18;
              }
              if ((DAT_1802b2218 & 1) == 0) {
                DAT_1802b2218 = DAT_1802b2218 | 1;
                _DAT_1802b2230 = 1;
                DAT_1802b2238 = 0;
                DAT_1802b2240 = (longlong *)0x0;
                uRam00000001802b2248 = 0;
                DAT_1802b2250 = 0;
                uRam00000001802b2258 = 0;
                DAT_1802b2260 = 0;
                uRam00000001802b2268 = 0;
                _DAT_1802b2270 = 0;
                atexit(thunk_FUN_18001da80);
              }
              local_3b0 = &local_c8;
              local_3b8 = local_398;
              local_3c0 = (undefined8 *)CONCAT44(local_3c0._4_4_,iVar24);
              local_3c8 = (int *)CONCAT44(local_3c8._4_4_,0x222);
              local_3a8 = puVar18;
              local_3a0 = puVar17;
              FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] [Module %d][%d] var name=%s, type=%s,\n%s",
                            "CGlobalVarBindingMgr::ReadBindingInfoFromMem");
              if (0xf < local_2c0) {
                operator_delete((void *)CONCAT71(uStack_2d7,local_2d8));
              }
              local_2c0 = 0xf;
              local_2c8 = 0;
              local_2d8 = 0;
              if (0xf < local_2a0) {
                operator_delete(local_2b8[0]);
              }
            }
            if (param_5 == (longlong *)0x0) {
              local_2e0 = 0xf;
              local_2e8 = 0;
              local_2f8 = 0;
              uVar19 = uVar11;
              if ((char)local_c8 != '\0') {
                uVar27 = 0xffffffffffffffff;
                do {
                  lVar14 = uVar27 + 1;
                  uVar19 = uVar27 + 1;
                  uVar27 = uVar27 + 1;
                } while (*(char *)((longlong)&local_c8 + lVar14) != '\0');
              }
              FUN_180006300(&local_2f8,&local_c8,uVar19);
              local_3c8 = piVar26;
              FUN_18009b680(local_368,iVar24,&local_2f8,iVar3);
              if (0xf < local_2e0) {
                pvVar13 = (void *)CONCAT71(uStack_2f7,local_2f8);
                goto LAB_18009d734;
              }
            }
            else {
              puVar17 = (undefined8 *)*param_5;
              puVar18 = (undefined8 *)puVar17[1];
              cVar10 = *(char *)((longlong)puVar18 + 0x19);
              puVar23 = puVar17;
              puVar15 = puVar18;
              while (cVar10 == '\0') {
                if (*(int *)((longlong)puVar15 + 0x1c) < iVar24) {
                  puVar21 = (undefined8 *)puVar15[2];
                  puVar15 = puVar23;
                }
                else {
                  puVar21 = (undefined8 *)*puVar15;
                }
                puVar23 = puVar15;
                puVar15 = puVar21;
                cVar10 = *(char *)((longlong)puVar21 + 0x19);
              }
              if ((puVar23 == puVar17) || (iVar24 < *(int *)((longlong)puVar23 + 0x1c))) {
                local_358 = puVar17;
                ppuVar16 = &local_358;
              }
              else {
                local_360 = puVar23;
                ppuVar16 = &local_360;
              }
              if (*ppuVar16 == puVar17) {
                cVar10 = *(char *)((longlong)puVar18 + 0x19);
                puVar23 = puVar17;
                while (cVar10 == '\0') {
                  if (*(int *)((longlong)puVar18 + 0x1c) < local_374) {
                    puVar15 = (undefined8 *)puVar18[2];
                    puVar18 = puVar23;
                  }
                  else {
                    puVar15 = (undefined8 *)*puVar18;
                  }
                  puVar23 = puVar18;
                  puVar18 = puVar15;
                  cVar10 = *(char *)((longlong)puVar15 + 0x19);
                }
                if ((puVar23 == puVar17) || (local_374 < *(int *)((longlong)puVar23 + 0x1c))) {
                  local_338 = puVar17;
                  ppuVar16 = &local_338;
                }
                else {
                  local_348 = puVar23;
                  ppuVar16 = &local_348;
                }
                if (*ppuVar16 == puVar17) {
                  cVar10 = FUN_18001dbc0(2);
                  if (cVar10 != '\0') {
                    uVar12 = FUN_18001db50();
                    local_3c0 = &local_c8;
                    local_3c8 = (int *)CONCAT44(local_3c8._4_4_,0x22c);
                    local_3b8 = iVar24;
                    FUN_180015b40(uVar12,2,"[%s@%d] Ignore binding variable name=%s for module %d",
                                  "CGlobalVarBindingMgr::ReadBindingInfoFromMem");
                  }
                  goto LAB_18009d73b;
                }
              }
              local_300 = 0xf;
              local_308 = 0;
              local_318 = 0;
              uVar19 = uVar11;
              if ((char)local_c8 != '\0') {
                uVar27 = 0xffffffffffffffff;
                do {
                  lVar14 = uVar27 + 1;
                  uVar19 = uVar27 + 1;
                  uVar27 = uVar27 + 1;
                } while (*(char *)((longlong)&local_c8 + lVar14) != '\0');
              }
              FUN_180006300(&local_318,&local_c8,uVar19);
              local_3c8 = piVar26;
              FUN_18009b680(local_368,iVar24,&local_318,iVar3);
              if (0xf < local_300) {
                pvVar13 = (void *)CONCAT71(uStack_317,local_318);
LAB_18009d734:
                operator_delete(pvVar13);
              }
            }
LAB_18009d73b:
            plVar25 = local_390;
            if (plStack_380 != (longlong *)0x0) {
              LOCK();
              plVar1 = plStack_380 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
LAB_18009d74b:
                plVar25 = plStack_380;
                (**(code **)*plStack_380)(plStack_380);
                LOCK();
                piVar26 = (int *)((longlong)plVar25 + 0xc);
                *piVar26 = *piVar26 + -1;
                UNLOCK();
                plVar25 = local_390;
                if (*piVar26 == 0) {
                  (**(code **)(*plStack_380 + 8))();
                  plVar25 = local_390;
                }
              }
            }
          }
LAB_18009d76e:
          uVar19 = (ulonglong)(local_398 + 1);
        }
        if ((DAT_1802b2218 & 1) == 0) {
          DAT_1802b2218 = DAT_1802b2218 | 1;
          _DAT_1802b2230 = 1;
          DAT_1802b2238 = 0;
          DAT_1802b2240 = (longlong *)0x0;
          uRam00000001802b2248 = 0;
          DAT_1802b2250 = 0;
          uRam00000001802b2258 = 0;
          DAT_1802b2260 = 0;
          uRam00000001802b2268 = 0;
          _DAT_1802b2270 = 0;
          atexit(thunk_FUN_18001da80);
        }
        plVar25 = DAT_1802b2240;
        lVar14 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar14 == 0) {
          if (plVar25 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar25 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar25)(plVar25);
              LOCK();
              piVar26 = (int *)((longlong)plVar25 + 0xc);
              *piVar26 = *piVar26 + -1;
              UNLOCK();
              if (*piVar26 == 0) {
                (**(code **)(*plVar25 + 8))(plVar25);
              }
            }
          }
        }
        else {
          iVar4 = *(int *)(lVar14 + 0x40);
          if (plVar25 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar25 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar25)(plVar25);
              LOCK();
              piVar26 = (int *)((longlong)plVar25 + 0xc);
              *piVar26 = *piVar26 + -1;
              UNLOCK();
              if (*piVar26 == 0) {
                (**(code **)(*plVar25 + 8))(plVar25);
              }
            }
          }
          if (iVar4 < 3) {
            if ((DAT_1802b2218 & 1) == 0) {
              DAT_1802b2218 = DAT_1802b2218 | 1;
              _DAT_1802b2230 = 1;
              DAT_1802b2238 = 0;
              DAT_1802b2240 = (longlong *)0x0;
              uRam00000001802b2248 = 0;
              DAT_1802b2250 = 0;
              uRam00000001802b2258 = 0;
              DAT_1802b2260 = 0;
              uRam00000001802b2268 = 0;
              _DAT_1802b2270 = 0;
              atexit(thunk_FUN_18001da80);
            }
            local_3c0 = (undefined8 *)CONCAT44(local_3c0._4_4_,iVar24);
            local_3c8 = (int *)CONCAT44(local_3c8._4_4_,0x235);
            local_3b8 = iVar3;
            FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] [Module %d] loaded %d binding variable(s)",
                          "CGlobalVarBindingMgr::ReadBindingInfoFromMem");
          }
        }
        iVar24 = local_394;
        uVar19 = (ulonglong)(local_378 + 1);
      }
    }
    else {
      cVar10 = FUN_18001dbc0(4);
      if (cVar10 != '\0') {
        uVar12 = FUN_18001db50();
        local_3c0 = (undefined8 *)CONCAT44(local_3c0._4_4_,iVar24);
        local_3c8 = (int *)CONCAT44(local_3c8._4_4_,0x1dd);
        local_3b8 = param_3;
        FUN_180015b40(uVar12,4,"[%s@%d] Data length mismatch, required=%d, actual=%d",
                      "CGlobalVarBindingMgr::ReadBindingInfoFromMem");
      }
      uVar11 = 0xe0000018;
    }
  }
  return uVar11;
}

