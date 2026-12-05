
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1800c44b0(ulonglong param_1,longlong param_2,wchar_t *param_3,ulonglong param_4)

{
  bool bVar1;
  longlong lVar2;
  char cVar3;
  byte bVar4;
  DWORD DVar5;
  int iVar6;
  undefined8 *puVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  longlong lVar10;
  ulonglong uVar11;
  ushort ******ppppppuVar12;
  uint uVar13;
  wchar_t *pwVar14;
  ushort ******ppppppuVar15;
  ulonglong uVar16;
  undefined1 auStack_408 [32];
  undefined4 local_3e8;
  undefined8 *local_3e0;
  undefined8 *local_3d8;
  uint local_3c8;
  ulonglong local_3c0;
  ulonglong local_3b8;
  longlong local_3b0;
  undefined8 *local_3a8;
  ulonglong local_3a0;
  undefined2 local_398 [8];
  undefined8 local_388;
  undefined8 local_380;
  undefined2 local_378 [8];
  undefined8 local_368;
  undefined8 local_360;
  undefined8 local_358;
  undefined1 local_350 [32];
  ushort *****local_330 [2];
  ulonglong local_320;
  ulonglong local_318;
  undefined1 local_310;
  undefined1 uStack_30f;
  undefined6 uStack_30e;
  undefined8 local_300;
  ulonglong local_2f8;
  undefined2 local_2f0;
  undefined6 uStack_2ee;
  ulonglong local_2e0;
  ulonglong local_2d8;
  void *local_2d0 [3];
  ulonglong local_2b8;
  ushort *****local_2b0 [2];
  ulonglong local_2a0;
  ulonglong local_298;
  undefined1 local_290;
  undefined7 uStack_28f;
  undefined8 local_280;
  ulonglong local_278;
  undefined2 local_270;
  undefined6 uStack_26e;
  undefined8 local_260;
  ulonglong local_258;
  char local_248;
  char local_247;
  char local_246;
  int local_48;
  ulonglong local_38;
  
  local_358 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_408;
  local_3c8 = 0;
  if ((*(longlong *)(param_3 + 8) != 0) && (*(longlong *)(param_2 + 0x10) != 0)) {
    local_248 = '\0';
    local_3b8 = param_4;
    local_3b0 = param_2;
    local_3a0 = param_1;
    memset(&local_247,0,0x1ff);
    local_48 = 0;
    local_360 = 7;
    local_368 = 0;
    local_378[0] = 0;
    FUN_18003efa0(local_378,local_3b0,0,0xffffffffffffffff);
    puVar7 = (undefined8 *)FUN_1800dabb0(&local_290,local_378,1);
    if (0xf < (ulonglong)puVar7[3]) {
      puVar7 = (undefined8 *)*puVar7;
    }
    local_3a8 = (undefined8 *)FUN_1800da790(puVar7,&local_248);
    if (0xf < local_278) {
      operator_delete((void *)CONCAT71(uStack_28f,local_290));
    }
    local_278 = 0xf;
    local_280 = 0;
    local_290 = 0;
    if (local_3a8 != (undefined8 *)0x0) {
      FUN_18003f2e0(param_4,&DAT_18021eee0,0);
      FUN_18003ece0(local_2b0,param_3,L".dll");
      param_4 = param_4 & 0xffffffffffffff00;
      local_3c0 = CONCAT44(local_3c0._4_4_,(int)param_4);
      do {
        if (((local_248 != DAT_18021dc78) || (local_247 != DAT_18021dc79)) &&
           ((local_248 != DAT_18021dc74 ||
            ((local_247 != DAT_18021dc75 || (local_246 != DAT_18021dc76)))))) {
          if (local_48 == 2) {
            FUN_1800daac0(local_330,&local_248,DAT_1802a66c4 == 1);
            uVar8 = FUN_18003ece0(&local_270,local_3b0,&DAT_18021dc58);
            FUN_1800ab5d0(&local_2f0,uVar8,local_330);
            if (7 < local_258) {
              operator_delete((void *)CONCAT62(uStack_26e,local_270));
            }
            local_258 = 7;
            local_260 = 0;
            local_270 = 0;
            ppppppuVar12 = local_330;
            if (7 < local_318) {
              ppppppuVar12 = (ushort ******)local_330[0];
            }
            uVar16 = 9;
            if (local_320 < 9) {
              uVar16 = local_320;
            }
            if (uVar16 != 0) {
              pwVar14 = L"IMVSGroup";
              do {
                if (*(wchar_t *)ppppppuVar12 != *pwVar14) {
                  uVar13 = 1;
                  if ((ushort)*(wchar_t *)ppppppuVar12 < (ushort)*pwVar14) {
                    uVar13 = 0xffffffff;
                  }
                  goto LAB_1800c4778;
                }
                ppppppuVar12 = (ushort ******)((longlong)ppppppuVar12 + 2);
                pwVar14 = pwVar14 + 1;
                uVar16 = uVar16 - 1;
              } while (uVar16 != 0);
            }
            uVar13 = 0;
LAB_1800c4778:
            if (uVar13 == 0) {
              if (local_320 < 9) {
                uVar13 = 0xffffffff;
              }
              else {
                uVar13 = (uint)(local_320 != 9);
              }
            }
            if (uVar13 == 0) {
LAB_1800c4837:
              FUN_18003f2e0(local_3b8,&DAT_18021eee0,0);
              FUN_1800c3f20(param_1,param_3,&local_2f0);
              ppppppuVar12 = local_330;
              if (7 < local_318) {
                ppppppuVar12 = (ushort ******)local_330[0];
              }
              uVar16 = *(ulonglong *)(param_3 + 8);
              pwVar14 = param_3;
              if (7 < *(ulonglong *)(param_3 + 0xc)) {
                pwVar14 = *(wchar_t **)param_3;
              }
              uVar11 = local_320;
              if (uVar16 < local_320) {
                uVar11 = uVar16;
              }
              for (; uVar11 != 0; uVar11 = uVar11 - 1) {
                if (*pwVar14 != *(wchar_t *)ppppppuVar12) {
                  uVar13 = 1;
                  if ((ushort)*pwVar14 < (ushort)*(wchar_t *)ppppppuVar12) {
                    uVar13 = 0xffffffff;
                  }
                  goto LAB_1800c48c8;
                }
                pwVar14 = pwVar14 + 1;
                ppppppuVar12 = (ushort ******)((longlong)ppppppuVar12 + 2);
              }
              uVar13 = 0;
LAB_1800c48c8:
              if (uVar13 == 0) {
                if (uVar16 < local_320) {
                  uVar13 = 0xffffffff;
                }
                else {
                  uVar13 = (uint)(uVar16 != local_320);
                }
              }
              if (uVar13 == 0) {
                param_4 = CONCAT71((int7)(param_4 >> 8),1);
                local_3c0 = CONCAT44(local_3c0._4_4_,(int)param_4);
                cVar3 = FUN_18001dbc0();
                if (cVar3 != '\0') {
                  local_380 = 7;
                  local_388 = 0;
                  local_398[0] = 0;
                  FUN_18003efa0(local_398,&local_2f0,0,0xffffffffffffffff);
                  puVar7 = (undefined8 *)FUN_1800dabb0(local_2d0,local_398,1);
                  uVar8 = basic_string<>(local_350,param_3);
                  puVar9 = (undefined8 *)FUN_1800dabb0(&local_310,uVar8,1);
                  if (0xf < (ulonglong)puVar7[3]) {
                    puVar7 = (undefined8 *)*puVar7;
                  }
                  if (0xf < (ulonglong)puVar9[3]) {
                    puVar9 = (undefined8 *)*puVar9;
                  }
                  uVar8 = FUN_18001db50();
                  local_3e8 = 0x102;
                  local_3e0 = puVar9;
                  local_3d8 = puVar7;
                  FUN_180015b40(uVar8,2,"[%s@%d] Insert dir: (%s, %s)",
                                "CModulePathResolver::RecursiveFindModuleByName");
                  if (0xf < local_2f8) {
                    operator_delete((void *)CONCAT62(uStack_30e,CONCAT11(uStack_30f,local_310)));
                  }
                  local_2f8 = 0xf;
                  local_300 = 0;
                  local_310 = 0;
                  if (0xf < local_2b8) {
                    operator_delete(local_2d0[0]);
                  }
                  param_4 = local_3c0 & 0xffffffff;
                }
              }
            }
            else {
              ppppppuVar12 = local_330;
              if (7 < local_318) {
                ppppppuVar12 = (ushort ******)local_330[0];
              }
              uVar16 = 0xf;
              if (local_320 < 0xf) {
                uVar16 = local_320;
              }
              if (uVar16 != 0) {
                pwVar14 = L"IMVSLoopControl";
                do {
                  if (*(wchar_t *)ppppppuVar12 != *pwVar14) {
                    uVar13 = 1;
                    if ((ushort)*(wchar_t *)ppppppuVar12 < (ushort)*pwVar14) {
                      uVar13 = 0xffffffff;
                    }
                    goto LAB_1800c47f8;
                  }
                  ppppppuVar12 = (ushort ******)((longlong)ppppppuVar12 + 2);
                  pwVar14 = pwVar14 + 1;
                  uVar16 = uVar16 - 1;
                } while (uVar16 != 0);
              }
              uVar13 = 0;
LAB_1800c47f8:
              if (uVar13 == 0) {
                if (local_320 < 0xf) {
                  uVar13 = 0xffffffff;
                }
                else {
                  uVar13 = (uint)(local_320 != 0xf);
                }
              }
              if (uVar13 == 0) goto LAB_1800c4837;
              bVar4 = FUN_1800c44b0(param_1,&local_2f0,param_3,local_3b8);
              param_4 = (ulonglong)bVar4;
              local_3c0 = CONCAT44(local_3c0._4_4_,(uint)bVar4);
            }
            if (7 < local_2d8) {
              operator_delete((void *)CONCAT62(uStack_2ee,local_2f0));
            }
            local_2d8 = 7;
            local_2e0 = 0;
            local_2f0 = 0;
            ppppppuVar12 = (ushort ******)local_330[0];
            uVar16 = local_318;
joined_r0x0001800c4ddf:
            if (7 < uVar16) {
              operator_delete(ppppppuVar12);
            }
          }
          else if (local_48 == 1) {
            FUN_1800daac0(&local_2f0,&local_248,DAT_1802a66c4 == 1);
            lVar2 = local_3b0;
            uVar8 = FUN_18003ece0(local_2d0,local_3b0,&DAT_18021dc58);
            uVar16 = FUN_1800ab5d0(&local_310,uVar8,&local_2f0);
            if (local_3b8 != uVar16) {
              FUN_1800790d0(local_3b8,uVar16);
            }
            if (7 < local_2f8) {
              operator_delete((void *)CONCAT62(uStack_30e,CONCAT11(uStack_30f,local_310)));
            }
            local_2f8 = 7;
            local_300 = 0;
            local_310 = 0;
            uStack_30f = 0;
            if (7 < local_2b8) {
              operator_delete(local_2d0[0]);
            }
            lVar10 = FUN_1800936c0(&local_2f0,L".dll");
            if (lVar10 != -1) {
              FUN_18003ee80(&local_2f0,local_330,0,lVar10);
              ppppppuVar12 = local_330;
              if (7 < local_318) {
                ppppppuVar12 = (ushort ******)local_330[0];
              }
              lVar10 = FUN_1800936c0(lVar2,ppppppuVar12);
              if (lVar10 == -1) {
LAB_1800c4bae:
                bVar1 = false;
              }
              else {
                pwVar14 = (wchar_t *)FUN_18003ee80(lVar2,local_2d0,lVar10,0xffffffffffffffff);
                local_3c8 = local_3c8 | 1;
                ppppppuVar12 = local_330;
                if (7 < local_318) {
                  ppppppuVar12 = (ushort ******)local_330[0];
                }
                uVar16 = *(ulonglong *)(pwVar14 + 8);
                if (7 < *(ulonglong *)(pwVar14 + 0xc)) {
                  pwVar14 = *(wchar_t **)pwVar14;
                }
                uVar11 = local_320;
                if (uVar16 < local_320) {
                  uVar11 = uVar16;
                }
                for (; uVar11 != 0; uVar11 = uVar11 - 1) {
                  if (*pwVar14 != *(wchar_t *)ppppppuVar12) {
                    uVar13 = 1;
                    if ((ushort)*pwVar14 < (ushort)*(wchar_t *)ppppppuVar12) {
                      uVar13 = 0xffffffff;
                    }
                    goto LAB_1800c4b88;
                  }
                  pwVar14 = pwVar14 + 1;
                  ppppppuVar12 = (ushort ******)((longlong)ppppppuVar12 + 2);
                }
                uVar13 = 0;
LAB_1800c4b88:
                if (uVar13 == 0) {
                  if (uVar16 < local_320) {
                    uVar13 = 0xffffffff;
                  }
                  else {
                    uVar13 = (uint)(uVar16 != local_320);
                  }
                }
                if (uVar13 != 0) goto LAB_1800c4bae;
                bVar1 = true;
              }
              if (((local_3c8 & 1) != 0) && (local_3c8 = local_3c8 & 0xfffffffe, 7 < local_2b8)) {
                operator_delete(local_2d0[0]);
              }
              if (bVar1) {
                cVar3 = FUN_18001dbc0(0);
                if (cVar3 != '\0') {
                  uVar8 = basic_string<>(local_350,local_3b8);
                  puVar7 = (undefined8 *)FUN_1800dabb0(local_2d0,uVar8,1);
                  local_380 = 7;
                  local_388 = 0;
                  local_398[0] = 0;
                  FUN_18003efa0(local_398,local_330,0,0xffffffffffffffff);
                  puVar9 = (undefined8 *)FUN_1800dabb0(&local_310,local_398,1);
                  if (0xf < (ulonglong)puVar7[3]) {
                    puVar7 = (undefined8 *)*puVar7;
                  }
                  if (0xf < (ulonglong)puVar9[3]) {
                    puVar9 = (undefined8 *)*puVar9;
                  }
                  uVar8 = FUN_18001db50();
                  local_3e8 = 0x112;
                  local_3e0 = puVar9;
                  local_3d8 = puVar7;
                  FUN_180015b40(uVar8,0,"[%s@%d] Insert module path info: (%s, %s)",
                                "CModulePathResolver::RecursiveFindModuleByName");
                  if (0xf < local_2f8) {
                    operator_delete((void *)CONCAT62(uStack_30e,CONCAT11(uStack_30f,local_310)));
                  }
                  local_2f8 = 0xf;
                  local_300 = 0;
                  local_310 = 0;
                  if (0xf < local_2b8) {
                    operator_delete(local_2d0[0]);
                  }
                  param_4 = local_3c0 & 0xffffffff;
                }
                uVar16 = local_3a0;
                local_3c0 = local_3a0;
                iVar6 = _Mtx_lock(local_3a0);
                if (iVar6 != 0) {
                  std::_Throw_C_error(iVar6);
                }
                uVar11 = FUN_1800c57a0(uVar16 + 0x10,local_330);
                if (uVar11 != local_3b8) {
                  FUN_18003efa0(uVar11,local_3b8,0,0xffffffffffffffff);
                }
                iVar6 = _Mtx_unlock(uVar16);
                if (iVar6 != 0) {
                  std::_Throw_C_error(iVar6);
                }
                FUN_1800c3f20(uVar16,param_3,local_3b0);
              }
              if (7 < local_318) {
                operator_delete(local_330[0]);
              }
            }
            ppppppuVar12 = (ushort ******)&local_2f0;
            if (7 < local_2d8) {
              ppppppuVar12 = (ushort ******)CONCAT62(uStack_2ee,local_2f0);
            }
            ppppppuVar15 = local_2b0;
            if (7 < local_298) {
              ppppppuVar15 = (ushort ******)local_2b0[0];
            }
            uVar16 = local_2e0;
            if (local_2a0 < local_2e0) {
              uVar16 = local_2a0;
            }
            for (; uVar16 != 0; uVar16 = uVar16 - 1) {
              if (*(wchar_t *)ppppppuVar15 != *(wchar_t *)ppppppuVar12) {
                uVar13 = 1;
                if ((ushort)*(wchar_t *)ppppppuVar15 < (ushort)*(wchar_t *)ppppppuVar12) {
                  uVar13 = 0xffffffff;
                }
                goto LAB_1800c4db0;
              }
              ppppppuVar15 = (ushort ******)((longlong)ppppppuVar15 + 2);
              ppppppuVar12 = (ushort ******)((longlong)ppppppuVar12 + 2);
            }
            uVar13 = 0;
LAB_1800c4db0:
            if (uVar13 == 0) {
              if (local_2a0 < local_2e0) {
                uVar13 = 0xffffffff;
              }
              else {
                uVar13 = (uint)(local_2a0 != local_2e0);
              }
            }
            param_4 = param_4 & 0xff;
            if (uVar13 == 0) {
              param_4 = 1;
            }
            local_3c0 = CONCAT44(local_3c0._4_4_,(int)param_4);
            ppppppuVar12 = (ushort ******)CONCAT62(uStack_2ee,local_2f0);
            uVar16 = local_2d8;
            goto joined_r0x0001800c4ddf;
          }
          param_1 = local_3a0;
          if ((char)param_4 != '\0') break;
        }
        cVar3 = FUN_1800da950(local_3a8,&local_248);
      } while (cVar3 != '\0');
      puVar7 = local_3a8;
      FindClose((HANDLE)*local_3a8);
      operator_delete(puVar7);
      if (7 < local_298) {
        operator_delete(local_2b0[0]);
      }
      return param_4 & 0xff;
    }
    cVar3 = FUN_18001dbc0(4);
    if (cVar3 != '\0') {
      DVar5 = GetLastError();
      uVar8 = FUN_18001db50();
      local_3e0 = (undefined8 *)CONCAT44(local_3e0._4_4_,DVar5);
      local_3e8 = 0xe2;
      FUN_180015b40(uVar8,4,"[%s@%d] Start find file failed, sys error code=%d",
                    "CModulePathResolver::RecursiveFindModuleByName");
    }
  }
  return 1;
}

