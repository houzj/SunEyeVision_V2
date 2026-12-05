
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

ulonglong FUN_1800bfb90(undefined8 param_1,undefined8 param_2,int param_3,longlong *param_4)

{
  longlong *plVar1;
  undefined ***pppuVar2;
  undefined **ppuVar3;
  undefined8 *****pppppuVar4;
  code *pcVar5;
  longlong lVar6;
  undefined4 uVar7;
  char cVar8;
  ulonglong uVar9;
  undefined8 *puVar10;
  undefined8 uVar11;
  uint uVar12;
  uint uVar13;
  undefined8 *puVar14;
  undefined8 **ppuVar15;
  undefined8 *puVar16;
  undefined8 *puVar17;
  undefined8 *****pppppuVar18;
  undefined8 *****pppppuVar19;
  undefined8 *****pppppuVar20;
  undefined8 *puVar21;
  undefined8 *****pppppuVar22;
  longlong *plVar23;
  int *piVar24;
  int iVar25;
  undefined1 *puVar26;
  ulonglong uVar27;
  int iVar28;
  undefined1 auStack_3c8 [32];
  int *local_3a8;
  undefined8 *local_3a0;
  int local_398;
  undefined1 *local_390;
  undefined8 *local_388;
  int local_378;
  longlong *local_370;
  undefined8 local_368;
  undefined8 ****local_360;
  undefined8 *local_358;
  undefined8 *local_350;
  undefined8 ****local_348;
  undefined8 *local_340;
  undefined4 local_338;
  undefined8 *local_330;
  longlong local_328;
  undefined **local_320;
  code *local_318;
  undefined1 local_310;
  undefined8 local_308;
  undefined **local_300;
  ulonglong local_2f8;
  undefined8 local_2f0;
  int *local_2e8;
  undefined8 local_2e0;
  int *local_2d8;
  undefined1 local_2d0;
  undefined7 uStack_2cf;
  undefined8 local_2c0;
  ulonglong local_2b8;
  undefined **local_2b0;
  ulonglong local_2a8 [3];
  undefined8 local_290;
  longlong local_288;
  undefined4 local_280;
  void *local_278 [3];
  ulonglong local_260;
  void *local_258 [3];
  ulonglong local_240;
  void *local_238 [3];
  ulonglong local_220;
  undefined1 local_218 [464];
  ulonglong local_48;
  
  local_308 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_3c8;
  uVar9 = 0;
  local_338 = 0;
  if (param_3 < 1) {
    uVar9 = 0xe0000001;
  }
  else {
    local_2b0 = framework::RunParamBindingConfig::vftable;
    local_2a8[0] = 0;
    local_2a8[2] = 0;
    local_290 = 0;
    local_288 = 0;
    local_2a8[1] = 0;
    local_280 = 0;
    local_370 = param_4;
    local_368 = param_1;
    cVar8 = FUN_1801a47e0(&local_2b0);
    if (cVar8 == '\0') {
      cVar8 = FUN_18001dbc0(4);
      if (cVar8 != '\0') {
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
        local_3a8 = (int *)CONCAT44(local_3a8._4_4_,0x22a);
        FUN_180015b40(&DAT_1802b2230,4,
                      "[%s@%d] Parse param binding config data failed, maybe data error",
                      "CModuleParamBindingMgr::ImportBindingData");
      }
      uVar9 = 0xe0000018;
      local_2b0 = framework::RunParamBindingConfig::vftable;
      FUN_180006b00(local_2a8 + 2);
      if ((((local_2a8[0] & 1) != 0) &&
          (plVar23 = (longlong *)(local_2a8[0] & 0xfffffffffffffffe), plVar23[1] == 0)) &&
         (plVar23 != (longlong *)0x0)) {
        if (*plVar23 != 0) {
          FUN_1801a50f0(plVar23);
        }
        operator_delete(plVar23);
      }
    }
    else {
      local_378 = 0;
      local_328 = (longlong)(int)local_290;
      uVar27 = uVar9;
      if (0 < local_328) {
        do {
          pppuVar2 = *(undefined ****)(local_288 + 8 + uVar27 * 8);
          local_300 = framework::SingleRunParamBinding::vftable;
          local_2f8 = 0;
          if (DAT_1802b15f0 != 2) {
            local_320 = google::protobuf::internal::FunctionClosure0::vftable;
            local_318 = FUN_18019ddf0;
            local_310 = 0;
            FUN_18016e380(&DAT_1802b15f0,&local_320);
            FUN_180193c30();
          }
          local_2f0 = 0;
          local_2e0 = 0;
          local_2e8 = DAT_1802b15e8;
          local_2d8 = DAT_1802b15e8;
          local_2f0._0_4_ = 0;
          if (pppuVar2 == &local_300) {
            FUN_18019de30("..\\..\\..\\public\\include\\AlgorithmPlatformProto\\Framework.pb.cc",
                          0xaa7);
          }
          if (*(char *)(pppuVar2 + 2) != '\0') {
            uVar12 = (uint)local_2f0;
            if (((ulonglong)pppuVar2[2] & 1) != 0) {
              uVar12 = (uint)local_2f0 | 1;
              local_2f0 = CONCAT44(local_2f0._4_4_,(uint)local_2f0) | 1;
              local_2e0 = CONCAT44(local_2e0._4_4_,*(undefined4 *)(pppuVar2 + 4));
            }
            if ((*(uint *)(pppuVar2 + 2) >> 1 & 1) != 0) {
              local_2f0 = CONCAT44(local_2f0._4_4_,uVar12) | 2;
              FUN_180194800(&local_2e8,DAT_1802b15e8,pppuVar2[3]);
              uVar12 = (uint)local_2f0;
            }
            uVar13 = uVar12;
            if ((*(uint *)(pppuVar2 + 2) >> 2 & 1) != 0) {
              uVar13 = uVar12 | 4;
              local_2f0 = CONCAT44(local_2f0._4_4_,uVar12) | 4;
              local_2e0 = CONCAT44(*(undefined4 *)((longlong)pppuVar2 + 0x24),(int)local_2e0);
            }
            if ((*(uint *)(pppuVar2 + 2) >> 3 & 1) != 0) {
              local_2f0 = CONCAT44(local_2f0._4_4_,uVar13) | 8;
              FUN_180194800(&local_2d8,DAT_1802b15e8,pppuVar2[5]);
            }
          }
          if (((ulonglong)pppuVar2[1] & 1) != 0) {
            ppuVar3 = pppuVar2[1];
            if ((local_2f8 & 1) == 0) {
              uVar9 = FUN_180001be0(&local_2f8);
            }
            else {
              uVar9 = local_2f8 & 0xfffffffffffffffe;
            }
            FUN_1801a5460(uVar9,(ulonglong)ppuVar3 & 0xfffffffffffffffe);
          }
          iVar28 = (int)local_2e0;
          local_2b8 = 0xf;
          local_2c0 = 0;
          local_2d0 = 0;
          FUN_180006470(&local_2d0,local_2e8,0,0xffffffffffffffff);
          uVar7 = local_2e0._4_4_;
          piVar24 = local_2d8;
          if (0xf < *(ulonglong *)(local_2d8 + 6)) {
            piVar24 = *(int **)local_2d8;
          }
          if ((piVar24 == (int *)0x0) || (*(longlong *)(local_2d8 + 4) != 0x110)) {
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
            plVar23 = DAT_1802b2240;
            lVar6 = DAT_1802b2238;
            if (DAT_1802b2240 != (longlong *)0x0) {
              LOCK();
              *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
              UNLOCK();
            }
            if (lVar6 == 0) {
              if (plVar23 != (longlong *)0x0) {
                LOCK();
                plVar1 = plVar23 + 1;
                *(int *)plVar1 = (int)*plVar1 + -1;
                UNLOCK();
                if ((int)*plVar1 == 0) {
                  (**(code **)*plVar23)(plVar23);
                  LOCK();
                  piVar24 = (int *)((longlong)plVar23 + 0xc);
                  *piVar24 = *piVar24 + -1;
                  UNLOCK();
                  if (*piVar24 == 0) {
                    (**(code **)(*plVar23 + 8))(plVar23);
                  }
                }
              }
            }
            else {
              iVar28 = *(int *)(lVar6 + 0x40);
              if (plVar23 != (longlong *)0x0) {
                LOCK();
                plVar1 = plVar23 + 1;
                *(int *)plVar1 = (int)*plVar1 + -1;
                UNLOCK();
                if ((int)*plVar1 == 0) {
                  (**(code **)*plVar23)(plVar23);
                  LOCK();
                  piVar24 = (int *)((longlong)plVar23 + 0xc);
                  *piVar24 = *piVar24 + -1;
                  UNLOCK();
                  if (*piVar24 == 0) {
                    (**(code **)(*plVar23 + 8))(plVar23);
                  }
                }
              }
              if (iVar28 < 5) {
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
                local_3a8 = (int *)CONCAT44(local_3a8._4_4_,0x23a);
                FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] Module param binding data error",
                              "CModuleParamBindingMgr::ImportBindingData");
              }
            }
            uVar9 = 0xe0000018;
            if (0xf < local_2b8) {
              operator_delete((void *)CONCAT71(uStack_2cf,local_2d0));
            }
            piVar24 = local_2e8;
            local_2b8 = 0xf;
            local_2c0 = 0;
            local_2d0 = 0;
            local_300 = framework::SingleRunParamBinding::vftable;
            if ((local_2e8 != DAT_1802b15e8) && (local_2e8 != (int *)0x0)) {
              if (0xf < *(ulonglong *)(local_2e8 + 6)) {
                operator_delete(*(void **)local_2e8);
              }
              piVar24[6] = 0xf;
              piVar24[7] = 0;
              piVar24[4] = 0;
              piVar24[5] = 0;
              *(undefined1 *)piVar24 = 0;
              operator_delete(piVar24);
            }
            piVar24 = local_2d8;
            local_2e8 = (int *)0x0;
            if ((local_2d8 != DAT_1802b15e8) && (local_2d8 != (int *)0x0)) {
              if (0xf < *(ulonglong *)(local_2d8 + 6)) {
                operator_delete(*(void **)local_2d8);
              }
              piVar24[6] = 0xf;
              piVar24[7] = 0;
              piVar24[4] = 0;
              piVar24[5] = 0;
              *(undefined1 *)piVar24 = 0;
              operator_delete(piVar24);
            }
            local_2d8 = (int *)0x0;
            if ((((local_2f8 & 1) != 0) &&
                (plVar23 = (longlong *)(local_2f8 & 0xfffffffffffffffe), plVar23[1] == 0)) &&
               (plVar23 != (longlong *)0x0)) {
              if (*plVar23 != 0) {
                FUN_1801a50f0(plVar23);
              }
              operator_delete(plVar23);
            }
            break;
          }
          if (*piVar24 == 3) {
            if (piVar24[1] == 3) {
              puVar10 = (undefined8 *)*local_370;
              puVar21 = (undefined8 *)puVar10[1];
              puVar17 = puVar10;
              if (*(char *)((longlong)puVar21 + 0x19) == '\0') {
                puVar16 = puVar21;
                do {
                  if (*(int *)((longlong)puVar16 + 0x1c) < piVar24[2]) {
                    puVar14 = (undefined8 *)puVar16[2];
                  }
                  else {
                    puVar14 = (undefined8 *)*puVar16;
                    puVar17 = puVar16;
                  }
                  puVar16 = puVar14;
                } while (*(char *)((longlong)puVar14 + 0x19) == '\0');
              }
              if ((puVar17 == puVar10) || (piVar24[2] < *(int *)((longlong)puVar17 + 0x1c))) {
                local_358 = puVar10;
                ppuVar15 = &local_358;
              }
              else {
                local_350 = puVar17;
                ppuVar15 = &local_350;
              }
              if (*ppuVar15 != puVar10) {
                puVar17 = puVar10;
                if (*(char *)((longlong)puVar21 + 0x19) == '\0') {
                  puVar16 = puVar10;
                  do {
                    puVar17 = puVar21;
                    if (*(int *)((longlong)puVar17 + 0x1c) < piVar24[2]) {
                      puVar21 = (undefined8 *)puVar17[2];
                      puVar17 = puVar16;
                    }
                    else {
                      puVar21 = (undefined8 *)*puVar17;
                    }
                    puVar16 = puVar17;
                  } while (*(char *)((longlong)puVar21 + 0x19) == '\0');
                }
                if ((puVar17 == puVar10) || (piVar24[2] < *(int *)((longlong)puVar17 + 0x1c))) {
                  std::_Xout_of_range("invalid map<K, T> key");
                  pcVar5 = (code *)swi(3);
                  uVar9 = (*pcVar5)();
                  return uVar9;
                }
                piVar24[2] = *(int *)(puVar17 + 4);
              }
            }
            puVar10 = (undefined8 *)*local_370;
            puVar21 = (undefined8 *)puVar10[1];
            puVar17 = puVar10;
            if (*(char *)((longlong)puVar21 + 0x19) == '\0') {
              puVar16 = puVar21;
              do {
                if (*(int *)((longlong)puVar16 + 0x1c) < piVar24[0x23]) {
                  puVar14 = (undefined8 *)puVar16[2];
                }
                else {
                  puVar14 = (undefined8 *)*puVar16;
                  puVar17 = puVar16;
                }
                puVar16 = puVar14;
              } while (*(char *)((longlong)puVar14 + 0x19) == '\0');
            }
            if ((puVar17 == puVar10) || (piVar24[0x23] < *(int *)((longlong)puVar17 + 0x1c))) {
              local_340 = puVar10;
              ppuVar15 = &local_340;
            }
            else {
              local_330 = puVar17;
              ppuVar15 = &local_330;
            }
            if (*ppuVar15 != puVar10) {
              puVar17 = puVar10;
              if (*(char *)((longlong)puVar21 + 0x19) == '\0') {
                puVar16 = puVar10;
                do {
                  puVar17 = puVar21;
                  if (*(int *)((longlong)puVar17 + 0x1c) < piVar24[0x23]) {
                    puVar21 = (undefined8 *)puVar17[2];
                    puVar17 = puVar16;
                  }
                  else {
                    puVar21 = (undefined8 *)*puVar17;
                  }
                  puVar16 = puVar17;
                } while (*(char *)((longlong)puVar21 + 0x19) == '\0');
              }
              if ((puVar17 == puVar10) || (piVar24[0x23] < *(int *)((longlong)puVar17 + 0x1c))) {
                std::_Xout_of_range("invalid map<K, T> key");
                pcVar5 = (code *)swi(3);
                uVar9 = (*pcVar5)();
                return uVar9;
              }
              piVar24[0x23] = *(int *)(puVar17 + 4);
            }
          }
          pppppuVar4 = (undefined8 *****)*local_370;
          pppppuVar19 = (undefined8 *****)pppppuVar4[1];
          cVar8 = *(char *)((longlong)pppppuVar19 + 0x19);
          pppppuVar20 = pppppuVar4;
          pppppuVar22 = pppppuVar19;
          while (cVar8 == '\0') {
            if (*(int *)((longlong)pppppuVar22 + 0x1c) < iVar28) {
              pppppuVar18 = (undefined8 *****)pppppuVar22[2];
              pppppuVar22 = pppppuVar20;
            }
            else {
              pppppuVar18 = (undefined8 *****)*pppppuVar22;
            }
            pppppuVar20 = pppppuVar22;
            pppppuVar22 = pppppuVar18;
            cVar8 = *(char *)((longlong)pppppuVar18 + 0x19);
          }
          if ((pppppuVar20 == pppppuVar4) || (iVar28 < *(int *)((longlong)pppppuVar20 + 0x1c))) {
            local_348 = pppppuVar4;
            pppppuVar20 = &local_348;
          }
          else {
            local_360 = pppppuVar20;
            pppppuVar20 = &local_360;
          }
          if ((undefined8 *****)*pppppuVar20 != pppppuVar4) {
            cVar8 = *(char *)((longlong)pppppuVar19 + 0x19);
            pppppuVar20 = pppppuVar4;
            while (cVar8 == '\0') {
              if (*(int *)((longlong)pppppuVar19 + 0x1c) < iVar28) {
                pppppuVar22 = (undefined8 *****)pppppuVar19[2];
                pppppuVar19 = pppppuVar20;
              }
              else {
                pppppuVar22 = (undefined8 *****)*pppppuVar19;
              }
              pppppuVar20 = pppppuVar19;
              pppppuVar19 = pppppuVar22;
              cVar8 = *(char *)((longlong)pppppuVar22 + 0x19);
            }
            if ((pppppuVar20 == pppppuVar4) || (iVar28 < *(int *)((longlong)pppppuVar20 + 0x1c))) {
              std::_Xout_of_range("invalid map<K, T> key");
              pcVar5 = (code *)swi(3);
              uVar9 = (*pcVar5)();
              return uVar9;
            }
            iVar28 = *(int *)(pppppuVar20 + 4);
          }
          FUN_18007d820(pppppuVar20,piVar24,local_218);
          cVar8 = FUN_18001dbc0(2);
          iVar25 = local_378;
          if (cVar8 != '\0') {
            puVar10 = (undefined8 *)FUN_180107710(local_258,uVar7);
            if (0xf < (ulonglong)puVar10[3]) {
              puVar10 = (undefined8 *)*puVar10;
            }
            puVar26 = &local_2d0;
            if (0xf < local_2b8) {
              puVar26 = (undefined1 *)CONCAT71(uStack_2cf,local_2d0);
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
            iVar25 = local_378;
            local_3a0 = (undefined8 *)CONCAT44(local_3a0._4_4_,local_378);
            local_3a8 = (int *)CONCAT44(local_3a8._4_4_,600);
            local_398 = iVar28;
            local_390 = puVar26;
            local_388 = puVar10;
            FUN_180015b40(&DAT_1802b2230,2,
                          "[%s@%d] [%d] --> moduleId=%d, paramName=%s, dstValueType=%s",
                          "CModuleParamBindingMgr::ImportBindingData");
            if (0xf < local_240) {
              operator_delete(local_258[0]);
            }
          }
          cVar8 = FUN_18001dbc0(2);
          if (cVar8 != '\0') {
            puVar10 = (undefined8 *)FUN_180107500(local_238,local_218);
            if (0xf < (ulonglong)puVar10[3]) {
              puVar10 = (undefined8 *)*puVar10;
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
            local_3a8 = (int *)CONCAT44(local_3a8._4_4_,0x259);
            local_3a0 = puVar10;
            FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s","CModuleParamBindingMgr::ImportBindingData")
            ;
            if (0xf < local_220) {
              operator_delete(local_238[0]);
            }
          }
          local_3a8 = piVar24;
          uVar12 = FUN_1800bd4a0(local_368,iVar28,&local_2d0,uVar7);
          uVar9 = (ulonglong)uVar12;
          if (uVar12 != 0) {
            cVar8 = FUN_18001dbc0(4);
            if (cVar8 != '\0') {
              puVar10 = (undefined8 *)FUN_18008f870(local_278,uVar9);
              if (0xf < (ulonglong)puVar10[3]) {
                puVar10 = (undefined8 *)*puVar10;
              }
              uVar11 = FUN_18001db50();
              local_3a8 = (int *)CONCAT44(local_3a8._4_4_,0x25e);
              local_3a0 = puVar10;
              FUN_180015b40(uVar11,4,"[%s@%d] Set module param binding failed, error code=%s",
                            "CModuleParamBindingMgr::ImportBindingData");
              if (0xf < local_260) {
                operator_delete(local_278[0]);
              }
            }
            if (0xf < local_2b8) {
              operator_delete((void *)CONCAT71(uStack_2cf,local_2d0));
            }
            piVar24 = local_2e8;
            local_2b8 = 0xf;
            local_2c0 = 0;
            local_2d0 = 0;
            local_300 = framework::SingleRunParamBinding::vftable;
            if ((local_2e8 != DAT_1802b15e8) && (local_2e8 != (int *)0x0)) {
              if (0xf < *(ulonglong *)(local_2e8 + 6)) {
                operator_delete(*(void **)local_2e8);
              }
              piVar24[6] = 0xf;
              piVar24[7] = 0;
              piVar24[4] = 0;
              piVar24[5] = 0;
              *(undefined1 *)piVar24 = 0;
              operator_delete(piVar24);
            }
            piVar24 = local_2d8;
            local_2e8 = (int *)0x0;
            if ((local_2d8 != DAT_1802b15e8) && (local_2d8 != (int *)0x0)) {
              if (0xf < *(ulonglong *)(local_2d8 + 6)) {
                operator_delete(*(void **)local_2d8);
              }
              piVar24[6] = 0xf;
              piVar24[7] = 0;
              piVar24[4] = 0;
              piVar24[5] = 0;
              *(undefined1 *)piVar24 = 0;
              operator_delete(piVar24);
            }
            local_2d8 = (int *)0x0;
            FUN_180001b70(&local_2f8);
            break;
          }
          if (0xf < local_2b8) {
            operator_delete((void *)CONCAT71(uStack_2cf,local_2d0));
          }
          piVar24 = local_2e8;
          local_2b8 = 0xf;
          local_2c0 = 0;
          local_2d0 = 0;
          local_300 = framework::SingleRunParamBinding::vftable;
          if ((local_2e8 != DAT_1802b15e8) && (local_2e8 != (int *)0x0)) {
            if (0xf < *(ulonglong *)(local_2e8 + 6)) {
              operator_delete(*(void **)local_2e8);
            }
            piVar24[6] = 0xf;
            piVar24[7] = 0;
            piVar24[4] = 0;
            piVar24[5] = 0;
            *(undefined1 *)piVar24 = 0;
            operator_delete(piVar24);
          }
          piVar24 = local_2d8;
          local_2e8 = (int *)0x0;
          if ((local_2d8 != DAT_1802b15e8) && (local_2d8 != (int *)0x0)) {
            if (0xf < *(ulonglong *)(local_2d8 + 6)) {
              operator_delete(*(void **)local_2d8);
            }
            piVar24[6] = 0xf;
            piVar24[7] = 0;
            piVar24[4] = 0;
            piVar24[5] = 0;
            *(undefined1 *)piVar24 = 0;
            operator_delete(piVar24);
          }
          local_2d8 = (int *)0x0;
          FUN_180001b70(&local_2f8);
          local_378 = iVar25 + 1;
          uVar27 = uVar27 + 1;
        } while ((longlong)uVar27 < local_328);
      }
      local_2b0 = framework::RunParamBindingConfig::vftable;
      FUN_180006b00(local_2a8 + 2);
      FUN_180001b70(local_2a8);
    }
  }
  return uVar9;
}

