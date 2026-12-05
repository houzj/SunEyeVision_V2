
/* WARNING: Type propagation algorithm not settling */

ulonglong FUN_1800fe080(longlong *param_1,int param_2,undefined8 param_3,undefined8 *param_4,
                       longlong *param_5)

{
  int *piVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong *plVar6;
  code *pcVar7;
  double dVar8;
  double dVar9;
  bool bVar10;
  bool bVar11;
  bool bVar12;
  bool bVar13;
  bool bVar14;
  bool bVar15;
  bool bVar16;
  char cVar17;
  int iVar18;
  uint uVar19;
  DWORD DVar20;
  undefined8 *puVar21;
  void *pvVar22;
  undefined8 uVar23;
  undefined8 uVar24;
  ulonglong uVar25;
  longlong lVar26;
  void *pvVar27;
  ulonglong uVar28;
  longlong *plVar29;
  longlong lVar30;
  longlong lVar31;
  undefined8 *puVar32;
  undefined8 **ppuVar33;
  undefined8 *puVar34;
  ulonglong uVar35;
  undefined4 extraout_XMM0_Da;
  int local_res10 [2];
  undefined8 local_res18;
  undefined8 *local_res20;
  undefined8 in_stack_fffffffffffffd18;
  undefined4 uVar36;
  ulonglong local_2b8;
  undefined8 local_2a8;
  void *local_2a0;
  longlong *local_298;
  longlong local_290;
  undefined8 local_288;
  longlong *plStack_280;
  undefined8 local_278;
  longlong *plStack_270;
  undefined8 local_268;
  longlong *plStack_260;
  undefined8 local_258;
  longlong *plStack_250;
  undefined8 local_248;
  longlong *plStack_240;
  undefined8 local_238;
  longlong *plStack_230;
  undefined8 local_228;
  longlong *plStack_220;
  undefined8 local_218;
  longlong *plStack_210;
  void *local_208;
  undefined8 local_200;
  undefined8 local_1f8;
  longlong *plStack_1f0;
  undefined8 local_1e8;
  longlong *plStack_1e0;
  longlong local_1d8;
  undefined8 *local_1d0;
  undefined8 *local_1c8;
  longlong local_1c0 [2];
  longlong *plStack_1b0;
  void *local_1a8;
  undefined8 local_1a0;
  undefined **local_198 [3];
  undefined ***local_180;
  undefined8 local_178;
  longlong local_170;
  longlong *local_168;
  undefined1 local_160 [32];
  undefined1 local_140 [32];
  undefined1 local_120 [32];
  undefined1 local_100 [32];
  undefined1 local_e0 [32];
  undefined1 local_c0 [32];
  undefined1 local_a0 [96];
  
  uVar36 = (undefined4)((ulonglong)in_stack_fffffffffffffd18 >> 0x20);
  local_178 = 0xfffffffffffffffe;
  uVar28 = 0;
  bVar16 = false;
  bVar15 = false;
  bVar14 = false;
  bVar13 = false;
  bVar12 = false;
  bVar11 = false;
  bVar10 = false;
  local_res10[0] = param_2;
  local_res18 = param_3;
  local_res20 = param_4;
  puVar21 = (undefined8 *)FUN_1800854d0(param_1 + 4,local_res10);
  uVar23 = *puVar21;
  local_200 = uVar23;
  iVar18 = _Mtx_lock(uVar23);
  if (iVar18 != 0) {
    std::_Throw_C_error(iVar18);
  }
  puVar21 = (undefined8 *)*param_1;
  cVar17 = *(char *)((longlong)puVar21[1] + 0x19);
  puVar3 = puVar21;
  puVar34 = (undefined8 *)puVar21[1];
  while (cVar17 == '\0') {
    if (*(int *)(puVar34 + 4) < local_res10[0]) {
      puVar32 = (undefined8 *)puVar34[2];
      puVar34 = puVar3;
    }
    else {
      puVar32 = (undefined8 *)*puVar34;
    }
    puVar3 = puVar34;
    puVar34 = puVar32;
    cVar17 = *(char *)((longlong)puVar32 + 0x19);
  }
  if ((puVar3 == puVar21) || (local_res10[0] < *(int *)(puVar3 + 4))) {
    local_1d0 = puVar21;
    ppuVar33 = &local_1d0;
  }
  else {
    local_1c8 = puVar3;
    ppuVar33 = &local_1c8;
  }
  puVar3 = *ppuVar33;
  if (puVar3 == puVar21) {
    local_2b8 = 0xe0000302;
  }
  else {
    uVar35 = 0;
    local_2b8 = 0;
    plVar4 = (longlong *)puVar3[6];
    lVar31 = puVar3[5];
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      *(int *)(plVar4 + 1) = (int)plVar4[1] + 1;
      UNLOCK();
    }
    local_170 = lVar31;
    local_168 = plVar4;
    if (*(int *)(lVar31 + 0x20) == 0) {
      pvVar22 = operator_new(0x58);
      uVar25 = uVar28;
      if (pvVar22 != (void *)0x0) {
        local_258 = 0;
        plStack_250 = (longlong *)0x0;
        if (plVar4 != (longlong *)0x0) {
          LOCK();
          *(int *)(plVar4 + 1) = (int)plVar4[1] + 1;
          UNLOCK();
        }
        FUN_180015c40(&local_258,lVar31,plVar4);
        uVar23 = FUN_1800feb80(local_120,&local_258);
        local_1f8 = 0;
        plStack_1f0 = (longlong *)0x0;
        if (plVar4 != (longlong *)0x0) {
          LOCK();
          *(int *)(plVar4 + 1) = (int)plVar4[1] + 1;
          UNLOCK();
        }
        FUN_180015c40(&local_1f8,lVar31,plVar4);
        bVar11 = true;
        bVar10 = true;
        uVar24 = FUN_1800feaf0(local_100,&local_1f8);
        uVar25 = FUN_1800ffbf0(pvVar22,0,*(undefined8 *)(lVar31 + 8),uVar24,uVar23);
      }
      local_228 = 0;
      plStack_220 = (longlong *)0x0;
      FUN_1800ff020(&local_228,uVar25);
      FUN_18001d870(param_5,&local_228);
      plVar29 = plStack_220;
      if (plStack_220 != (longlong *)0x0) {
        LOCK();
        plVar5 = plStack_220 + 1;
        *(int *)plVar5 = (int)*plVar5 + -1;
        UNLOCK();
        if ((int)*plVar5 == 0) {
          (**(code **)*plStack_220)(plStack_220);
          LOCK();
          piVar1 = (int *)((longlong)plVar29 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plStack_220 + 8))();
          }
        }
      }
      plVar29 = plStack_1f0;
      if ((bVar10) && (plStack_1f0 != (longlong *)0x0)) {
        LOCK();
        plVar5 = plStack_1f0 + 1;
        *(int *)plVar5 = (int)*plVar5 + -1;
        UNLOCK();
        if ((int)*plVar5 == 0) {
          (**(code **)*plStack_1f0)(plStack_1f0);
          LOCK();
          piVar1 = (int *)((longlong)plVar29 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plStack_1f0 + 8))();
          }
        }
      }
      plVar29 = plStack_250;
      local_2b8 = uVar28;
      if ((bVar11) && (local_2b8 = uVar35, plStack_250 != (longlong *)0x0)) {
        LOCK();
        plVar5 = plStack_250 + 1;
        *(int *)plVar5 = (int)*plVar5 + -1;
        UNLOCK();
        if ((int)*plVar5 == 0) {
          (**(code **)*plStack_250)(plStack_250);
          LOCK();
          piVar1 = (int *)((longlong)plVar29 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plStack_250 + 8))();
          }
        }
      }
    }
    else {
      lVar30 = param_1[6];
      lVar26 = FUN_1800202d0(param_1 + 6,local_res20);
      if ((lVar26 == param_1[6]) || (iVar18 = FUN_180020a60(local_res20,lVar26 + 0x20), iVar18 < 0))
      {
        local_1d8 = param_1[6];
        plVar29 = &local_1d8;
      }
      else {
        local_1c0[0] = lVar26;
        plVar29 = local_1c0;
      }
      if (*plVar29 == lVar30) {
        param_1 = param_1 + 2;
        uVar23 = FUN_1800eb600(param_1,local_res10);
        FUN_18006e540(&local_298,uVar23);
        if (local_290 != 0) {
          for (plVar29 = (longlong *)*local_298; plVar29 != local_298;
              plVar29 = (longlong *)*plVar29) {
            lVar30 = plVar29[2];
            if (*(char *)(lVar30 + 0x50) != '\0') {
              *(undefined1 *)(lVar30 + 0x50) = 0;
              *(undefined8 *)(*(longlong *)(plVar29[2] + 8) + 0x10) = local_res18;
              FUN_18007dd70(param_5);
              goto LAB_1800fe82b;
            }
          }
        }
        local_2a0 = (void *)0x0;
        local_2a8 = 0;
        dVar9 = (double)FUN_18008f940();
        uVar19 = FUN_1800fd8e0(lVar31,&local_2a0,&local_2a8);
        local_2b8 = (ulonglong)uVar19;
        dVar8 = (double)FUN_18008f940();
        pvVar22 = local_2a0;
        *(undefined8 *)((longlong)local_2a0 + 0x10) = local_res18;
        if (uVar19 == 0) {
          pvVar27 = operator_new(0x58);
          local_208 = pvVar27;
          if (pvVar27 != (void *)0x0) {
            local_1c0[1] = 0;
            plStack_1b0 = (longlong *)0x0;
            if (plVar4 != (longlong *)0x0) {
              LOCK();
              *(int *)(plVar4 + 1) = (int)plVar4[1] + 1;
              UNLOCK();
              pvVar22 = local_2a0;
            }
            FUN_180015c40(local_1c0 + 1,lVar31,plVar4);
            uVar23 = local_2a8;
            local_1a0 = local_2a8;
            bVar12 = true;
            local_1a8 = pvVar22;
            uVar24 = FUN_1800fec10(local_c0,local_1c0 + 1);
            local_198[0] = std::
                           _Func_impl<std::_Callable_obj<<lambda_73935974f58b64ced768675553bb6595>,0>,std::allocator<std::_Func_class<int>_>,int>
                           ::vftable;
            local_180 = local_198;
            uVar28 = FUN_1800ffbf0(pvVar27,pvVar22,uVar23,local_198,uVar24);
            uVar36 = (undefined4)((ulonglong)uVar24 >> 0x20);
          }
          local_288 = 0;
          plStack_280 = (longlong *)0x0;
          FUN_1800ff020(&local_288,uVar28);
          FUN_18001d870(param_5,&local_288);
          plVar29 = plStack_280;
          if (plStack_280 != (longlong *)0x0) {
            LOCK();
            plVar5 = plStack_280 + 1;
            *(int *)plVar5 = (int)*plVar5 + -1;
            UNLOCK();
            if ((int)*plVar5 == 0) {
              (**(code **)*plStack_280)(plStack_280);
              LOCK();
              piVar1 = (int *)((longlong)plVar29 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plStack_280 + 8))();
              }
            }
          }
          plVar29 = plStack_1b0;
          if ((bVar12) && (plStack_1b0 != (longlong *)0x0)) {
            LOCK();
            plVar5 = plStack_1b0 + 1;
            *(int *)plVar5 = (int)*plVar5 + -1;
            UNLOCK();
            if ((int)*plVar5 == 0) {
              (**(code **)*plStack_1b0)(plStack_1b0);
              LOCK();
              piVar1 = (int *)((longlong)plVar29 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plStack_1b0 + 8))();
              }
            }
          }
          *(undefined1 *)(*param_5 + 0x50) = 0;
          plVar29 = (longlong *)FUN_1800eb600(param_1,local_res10);
          lVar31 = *plVar29;
          lVar30 = FUN_18001f260(extraout_XMM0_Da,lVar31,*(undefined8 *)(lVar31 + 8),param_5);
          if (plVar29[1] == 0x7fffffffffffffe) {
            std::_Xlength_error("list<T> too long");
            pcVar7 = (code *)swi(3);
            uVar28 = (*pcVar7)();
            return uVar28;
          }
          plVar29[1] = plVar29[1] + 1;
          *(longlong *)(lVar31 + 8) = lVar30;
          **(longlong **)(lVar30 + 8) = lVar30;
        }
        else {
          cVar17 = FUN_18001dbc0(4);
          if (cVar17 != '\0') {
            uVar23 = FUN_18001db50();
            uVar24 = CONCAT44(uVar36,0x58);
            FUN_180015b40(uVar23,4,
                          "[%s@%d] CUserModuleImplData clone fail, wait free module, nRet = %d",
                          "CUserModuleImplMgr::GetUserModuleImpl",uVar24,uVar19);
            uVar36 = (undefined4)((ulonglong)uVar24 >> 0x20);
          }
          (**(code **)(lVar31 + 0x18))(pvVar22,local_2a8);
          operator_delete(pvVar22);
          DVar20 = WaitForSingleObject(*(HANDLE *)(lVar31 + 0x48),0xffffffff);
          if (((DVar20 != 0) && (DVar20 != 0x80)) && (DVar20 != 0x102)) {
            GetLastError();
          }
          pvVar22 = operator_new(0x58);
          local_208 = pvVar22;
          if (pvVar22 != (void *)0x0) {
            local_278 = 0;
            plStack_270 = (longlong *)0x0;
            if (plVar4 != (longlong *)0x0) {
              LOCK();
              *(int *)(plVar4 + 1) = (int)plVar4[1] + 1;
              UNLOCK();
            }
            FUN_180015c40(&local_278,lVar31,plVar4);
            uVar23 = FUN_1800fed50(local_140,&local_278);
            local_218 = 0;
            plStack_210 = (longlong *)0x0;
            if (plVar4 != (longlong *)0x0) {
              LOCK();
              *(int *)(plVar4 + 1) = (int)plVar4[1] + 1;
              UNLOCK();
            }
            FUN_180015c40(&local_218,lVar31,plVar4);
            bVar14 = true;
            bVar13 = true;
            uVar24 = FUN_1800fecc0(local_e0,&local_218);
            uVar28 = FUN_1800ffbf0(pvVar22,0,*(undefined8 *)(lVar31 + 8),uVar24,uVar23);
            uVar36 = (undefined4)((ulonglong)uVar23 >> 0x20);
          }
          local_238 = 0;
          plStack_230 = (longlong *)0x0;
          FUN_1800ff020(&local_238,uVar28);
          FUN_18001d870(param_5,&local_238);
          plVar29 = plStack_230;
          if (plStack_230 != (longlong *)0x0) {
            LOCK();
            plVar5 = plStack_230 + 1;
            *(int *)plVar5 = (int)*plVar5 + -1;
            UNLOCK();
            if ((int)*plVar5 == 0) {
              (**(code **)*plStack_230)(plStack_230);
              LOCK();
              piVar1 = (int *)((longlong)plVar29 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plStack_230 + 8))();
              }
            }
          }
          plVar29 = plStack_210;
          if ((bVar13) && (plStack_210 != (longlong *)0x0)) {
            LOCK();
            plVar5 = plStack_210 + 1;
            *(int *)plVar5 = (int)*plVar5 + -1;
            UNLOCK();
            if ((int)*plVar5 == 0) {
              (**(code **)*plStack_210)(plStack_210);
              LOCK();
              piVar1 = (int *)((longlong)plVar29 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plStack_210 + 8))();
              }
            }
          }
          plVar29 = plStack_270;
          if ((bVar14) && (plStack_270 != (longlong *)0x0)) {
            LOCK();
            plVar5 = plStack_270 + 1;
            *(int *)plVar5 = (int)*plVar5 + -1;
            UNLOCK();
            if ((int)*plVar5 == 0) {
              (**(code **)*plStack_270)(plStack_270);
              LOCK();
              piVar1 = (int *)((longlong)plVar29 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plStack_270 + 8))();
              }
            }
          }
        }
        cVar17 = FUN_18001dbc0(2);
        if (cVar17 != '\0') {
          lVar31 = FUN_1800eb600(param_1,local_res10);
          uVar23 = *(undefined8 *)(lVar31 + 8);
          puVar21 = local_res20;
          if (0xf < (ulonglong)local_res20[3]) {
            puVar21 = (undefined8 *)*local_res20;
          }
          uVar24 = FUN_18001db50();
          FUN_180015b40(uVar24,2,
                        "[%s@%d] Duplicate module[%d, %s] used %.3f ms, current exist %d copys",
                        "CUserModuleImplMgr::GetUserModuleImpl",CONCAT44(uVar36,100),local_res10[0],
                        puVar21,dVar8 - dVar9,uVar23);
        }
LAB_1800fe82b:
        plVar29 = (longlong *)*local_298;
        *local_298 = (longlong)local_298;
        local_298[1] = (longlong)local_298;
        local_290 = 0;
        if (plVar29 != local_298) {
          do {
            plVar5 = (longlong *)*plVar29;
            plVar6 = (longlong *)plVar29[3];
            if (plVar6 != (longlong *)0x0) {
              LOCK();
              plVar2 = plVar6 + 1;
              *(int *)plVar2 = (int)*plVar2 + -1;
              UNLOCK();
              if ((int)*plVar2 == 0) {
                (**(code **)*plVar6)(plVar6);
                LOCK();
                piVar1 = (int *)((longlong)plVar6 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (*piVar1 == 0) {
                  (**(code **)(*plVar6 + 8))(plVar6);
                }
              }
            }
            operator_delete(plVar29);
            plVar29 = plVar5;
          } while (plVar5 != local_298);
        }
        operator_delete(local_298);
      }
      else {
        DVar20 = WaitForSingleObject(*(HANDLE *)(lVar31 + 0x48),0xffffffff);
        if (((DVar20 != 0) && (DVar20 != 0x80)) && (DVar20 != 0x102)) {
          GetLastError();
        }
        pvVar22 = operator_new(0x58);
        local_208 = pvVar22;
        if (pvVar22 != (void *)0x0) {
          local_248 = 0;
          plStack_240 = (longlong *)0x0;
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            *(int *)(plVar4 + 1) = (int)plVar4[1] + 1;
            UNLOCK();
          }
          FUN_180015c40(&local_248,lVar31,plVar4);
          uVar23 = FUN_1800fee70(local_160,&local_248);
          local_1e8 = 0;
          plStack_1e0 = (longlong *)0x0;
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            *(int *)(plVar4 + 1) = (int)plVar4[1] + 1;
            UNLOCK();
          }
          FUN_180015c40(&local_1e8,lVar31,plVar4);
          bVar16 = true;
          bVar15 = true;
          uVar24 = FUN_1800fede0(local_a0,&local_1e8);
          uVar28 = FUN_1800ffbf0(pvVar22,0,*(undefined8 *)(lVar31 + 8),uVar24,uVar23);
        }
        local_268 = 0;
        plStack_260 = (longlong *)0x0;
        FUN_1800ff020(&local_268,uVar28);
        FUN_18001d870(param_5,&local_268);
        plVar29 = plStack_260;
        if (plStack_260 != (longlong *)0x0) {
          LOCK();
          plVar5 = plStack_260 + 1;
          *(int *)plVar5 = (int)*plVar5 + -1;
          UNLOCK();
          if ((int)*plVar5 == 0) {
            (**(code **)*plStack_260)(plStack_260);
            LOCK();
            piVar1 = (int *)((longlong)plVar29 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plStack_260 + 8))();
            }
          }
        }
        plVar29 = plStack_1e0;
        if ((bVar15) && (plStack_1e0 != (longlong *)0x0)) {
          LOCK();
          plVar5 = plStack_1e0 + 1;
          *(int *)plVar5 = (int)*plVar5 + -1;
          UNLOCK();
          if ((int)*plVar5 == 0) {
            (**(code **)*plStack_1e0)(plStack_1e0);
            LOCK();
            piVar1 = (int *)((longlong)plVar29 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plStack_1e0 + 8))();
            }
          }
        }
        plVar29 = plStack_240;
        if ((bVar16) && (plStack_240 != (longlong *)0x0)) {
          LOCK();
          plVar5 = plStack_240 + 1;
          *(int *)plVar5 = (int)*plVar5 + -1;
          UNLOCK();
          if ((int)*plVar5 == 0) {
            (**(code **)*plStack_240)(plStack_240);
            LOCK();
            piVar1 = (int *)((longlong)plVar29 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plStack_240 + 8))();
            }
          }
        }
      }
    }
    uVar23 = local_200;
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar29 = plVar4 + 1;
      lVar31 = *plVar29;
      *(int *)plVar29 = (int)*plVar29 + -1;
      UNLOCK();
      if ((int)lVar31 == 1) {
        (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar1 = (int *)((longlong)plVar4 + 0xc);
        iVar18 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        uVar23 = local_200;
        if (iVar18 == 1) {
          (**(code **)(*plVar4 + 8))(plVar4);
          uVar23 = local_200;
        }
      }
    }
  }
  iVar18 = _Mtx_unlock(uVar23);
  if (iVar18 != 0) {
    std::_Throw_C_error(iVar18);
  }
  return local_2b8;
}

