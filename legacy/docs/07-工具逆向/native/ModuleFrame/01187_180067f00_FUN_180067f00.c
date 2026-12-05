
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

ulonglong FUN_180067f00(undefined8 param_1,undefined8 param_2,int param_3,int *param_4)

{
  int *piVar1;
  longlong *plVar2;
  int *piVar3;
  longlong *plVar4;
  longlong *plVar5;
  undefined8 *puVar6;
  code *pcVar7;
  double dVar8;
  bool bVar9;
  char cVar10;
  BOOL BVar11;
  uint uVar12;
  int iVar13;
  int *piVar14;
  longlong lVar15;
  undefined8 *puVar16;
  longlong lVar17;
  void *pvVar18;
  undefined8 uVar19;
  undefined8 uVar20;
  undefined8 *puVar21;
  longlong *plVar22;
  int *piVar23;
  undefined8 *puVar24;
  char *pcVar25;
  uint uVar26;
  longlong *plVar27;
  char *pcVar28;
  ulonglong uVar29;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 uVar30;
  undefined4 extraout_XMM0_Da_01;
  undefined4 extraout_XMM0_Da_02;
  undefined4 extraout_XMM0_Da_03;
  undefined4 extraout_XMM0_Da_04;
  undefined4 extraout_XMM0_Da_05;
  undefined4 extraout_XMM0_Da_06;
  undefined4 extraout_XMM0_Da_07;
  undefined4 extraout_XMM0_Da_08;
  undefined4 extraout_XMM0_Da_09;
  undefined4 extraout_XMM0_Da_10;
  undefined4 extraout_XMM0_Da_11;
  undefined4 extraout_XMM0_Da_12;
  undefined4 extraout_XMM0_Da_13;
  undefined4 extraout_XMM0_Da_14;
  undefined1 auStack_378 [32];
  longlong **local_358;
  int *local_350;
  undefined8 *local_348;
  uint local_338;
  undefined1 local_334;
  int *local_330;
  undefined8 *local_328;
  longlong local_320;
  int local_318 [2];
  int *local_310;
  longlong local_308;
  int local_300;
  void *local_2f8;
  undefined8 local_2f0;
  int local_2e8;
  void *local_2e0;
  undefined8 local_2d8;
  void *local_2d0;
  undefined8 local_2c8;
  undefined8 *local_2c0;
  undefined8 local_2b8;
  undefined8 *local_2b0;
  undefined8 local_2a8;
  longlong *local_2a0;
  undefined8 local_298;
  undefined8 local_290;
  longlong *plStack_288;
  undefined8 local_280;
  int *local_278;
  undefined8 local_270;
  longlong *plStack_268;
  undefined8 *local_260;
  undefined8 local_258;
  undefined8 local_250;
  longlong *local_248;
  undefined8 local_240;
  undefined8 *local_238;
  double local_230;
  int *local_228;
  LARGE_INTEGER local_220;
  LARGE_INTEGER local_218;
  undefined2 local_210 [8];
  undefined8 local_200;
  undefined8 local_1f8;
  undefined8 local_1f0;
  undefined1 local_1e8 [32];
  undefined **local_1c8;
  undefined8 local_1c0;
  undefined8 local_1b8;
  undefined8 local_1b0;
  undefined8 local_1a8;
  undefined8 local_1a0;
  undefined1 local_198;
  undefined7 uStack_197;
  undefined8 local_188;
  ulonglong local_180;
  undefined2 local_178;
  undefined6 uStack_176;
  undefined8 local_168;
  ulonglong local_160;
  undefined1 local_158;
  undefined7 uStack_157;
  undefined8 local_148;
  ulonglong local_140;
  void *local_138 [3];
  ulonglong local_120;
  void *local_118 [3];
  ulonglong local_100;
  void *local_f8 [3];
  ulonglong local_e0;
  void *local_d8 [3];
  ulonglong local_c0;
  void *local_b8 [3];
  ulonglong local_a0;
  void *local_98 [3];
  ulonglong local_80;
  void *local_78 [3];
  ulonglong local_60;
  ulonglong local_58;
  
  local_1f0 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_378;
  uVar29 = 0;
  local_338 = 0;
  local_278 = (int *)0x0;
  local_300 = param_3;
  local_2e8 = param_3;
  local_280 = param_1;
  local_250 = param_1;
  local_240 = param_2;
  local_228 = param_4;
  BVar11 = QueryPerformanceFrequency(&local_218);
  uVar30 = extraout_XMM0_Da;
  local_230 = 0.0;
  if ((BVar11 != 0) &&
     (BVar11 = QueryPerformanceCounter(&local_220), uVar30 = extraout_XMM0_Da_00, local_230 = 0.0,
     BVar11 != 0)) {
    uVar30 = SUB84((double)local_218.QuadPart,0);
    local_230 = ((double)local_220.QuadPart / (double)local_218.QuadPart) * DAT_18023a738;
  }
  local_308 = 0;
  piVar14 = (int *)FUN_18001f150(uVar30,0,0);
  local_310 = piVar14;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  piVar23 = *(int **)piVar14;
  *(int **)piVar14 = piVar14;
  plVar27 = (longlong *)(piVar14 + 2);
  *plVar27 = (longlong)piVar14;
  local_308 = 0;
  if (piVar23 != piVar14) {
    do {
      piVar3 = *(int **)piVar23;
      plVar22 = *(longlong **)(piVar23 + 6);
      if (plVar22 != (longlong *)0x0) {
        LOCK();
        plVar4 = plVar22 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        piVar14 = local_310;
        if ((int)*plVar4 == 0) {
          (**(code **)*plVar22)(plVar22);
          LOCK();
          piVar1 = (int *)((longlong)plVar22 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          piVar14 = local_310;
          if (*piVar1 == 0) {
            (**(code **)(*plVar22 + 8))(plVar22);
            piVar14 = local_310;
          }
        }
      }
      operator_delete(piVar23);
      piVar23 = piVar3;
    } while (piVar3 != piVar14);
  }
  plVar22 = (longlong *)*DAT_1802b2890;
  if (plVar22 != DAT_1802b2890) {
    do {
      lVar17 = local_308;
      lVar15 = FUN_18001f260();
      if (lVar17 == 0x7fffffffffffffe) {
        std::_Xlength_error("list<T> too long");
        pcVar7 = (code *)swi(3);
        uVar29 = (*pcVar7)();
        return uVar29;
      }
      local_308 = lVar17 + 1;
      *plVar27 = lVar15;
      **(longlong **)(lVar15 + 8) = lVar15;
      if (*(char *)((longlong)plVar22 + 0x19) == '\0') {
        plVar4 = (longlong *)plVar22[2];
        if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
          cVar10 = *(char *)(*plVar4 + 0x19);
          plVar22 = plVar4;
          plVar4 = (longlong *)*plVar4;
          while (cVar10 == '\0') {
            cVar10 = *(char *)(*plVar4 + 0x19);
            plVar22 = plVar4;
            plVar4 = (longlong *)*plVar4;
          }
        }
        else {
          cVar10 = *(char *)(plVar22[1] + 0x19);
          plVar5 = (longlong *)plVar22[1];
          plVar4 = plVar22;
          while ((plVar22 = plVar5, cVar10 == '\0' && (plVar4 == (longlong *)plVar22[2]))) {
            cVar10 = *(char *)(plVar22[1] + 0x19);
            plVar5 = (longlong *)plVar22[1];
            plVar4 = plVar22;
          }
        }
      }
    } while (plVar22 != DAT_1802b2890);
  }
  local_2d8 = 0;
  local_2e0 = (void *)FUN_18001f150();
  local_2c8 = 0;
  local_2d0 = (void *)FUN_18001f150(extraout_XMM0_Da_01,0,0);
  local_2f0 = 0;
  local_2f8 = (void *)FUN_18001f150(extraout_XMM0_Da_02,0,0);
  local_320 = 0;
  puVar16 = (undefined8 *)FUN_18001f150(extraout_XMM0_Da_03,0,0);
  piVar23 = *(int **)piVar14;
  uVar30 = extraout_XMM0_Da_04;
  local_328 = puVar16;
  if (piVar23 == piVar14) {
LAB_180069247:
    cVar10 = FUN_18001dbc0(4);
    if (cVar10 != '\0') {
      uVar20 = FUN_18001db50();
      local_358 = (longlong **)CONCAT44(local_358._4_4_,0x1c83);
      FUN_180015b40(uVar20,4,"[%s@%d] Module node list is empty",
                    "CControlDelegate::GetCurrentConfigOfSolution");
    }
    FUN_18001ee90(&local_328);
    operator_delete(local_328);
    FUN_18001ee90(&local_2f8);
    operator_delete(local_2f8);
    FUN_18001ee90(&local_2d0);
    operator_delete(local_2d0);
    FUN_18001ee90(&local_2e0);
    operator_delete(local_2e0);
    FUN_18001ee90(&local_310);
    piVar14 = local_310;
LAB_1800692f7:
    operator_delete(piVar14);
    return uVar29;
  }
LAB_1800681a0:
  if (*(int *)(*(longlong *)(piVar23 + 4) + 0x50) == 100000) goto LAB_180068308;
  local_2a8 = 0;
  local_2b0 = (undefined8 *)FUN_18001f150(uVar30,0,0);
  local_2b8 = 0;
  local_2c0 = (undefined8 *)FUN_18001f150(extraout_XMM0_Da_05,0,0);
  local_298 = 0;
  local_2a0 = (longlong *)FUN_18001f150(extraout_XMM0_Da_06,0,0);
  uVar30 = *(undefined4 *)(*(longlong *)(piVar23 + 4) + 0x50);
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  local_358 = &local_2a0;
  uVar12 = FUN_180115850(&DAT_1802b2890,uVar30,&local_2b0,&local_2c0);
  uVar29 = (ulonglong)uVar12;
  if (uVar12 == 0) {
    FUN_18001f1b0(&local_328,puVar16,*local_2b0);
    FUN_18001f1b0(&local_328,local_328,*local_2c0);
    FUN_18001f1b0(&local_328);
    FUN_18001ee90(&local_2a0);
    operator_delete(local_2a0);
    FUN_18001ee90(&local_2c0);
    operator_delete(local_2c0);
    FUN_18001ee90(&local_2b0);
    operator_delete(local_2b0);
    puVar16 = local_328;
    uVar30 = extraout_XMM0_Da_07;
    goto LAB_180068308;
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
  plVar27 = DAT_1802b2240;
  lVar17 = DAT_1802b2238;
  if (DAT_1802b2240 != (longlong *)0x0) {
    LOCK();
    *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
    UNLOCK();
    puVar16 = local_328;
  }
  if (lVar17 == 0) {
    if (plVar27 != (longlong *)0x0) {
      LOCK();
      plVar22 = plVar27 + 1;
      *(int *)plVar22 = (int)*plVar22 + -1;
      UNLOCK();
      puVar16 = local_328;
      if ((int)*plVar22 == 0) {
        (**(code **)*plVar27)(plVar27);
        LOCK();
        piVar14 = (int *)((longlong)plVar27 + 0xc);
        *piVar14 = *piVar14 + -1;
        UNLOCK();
        puVar16 = local_328;
        if (*piVar14 == 0) {
          (**(code **)(*plVar27 + 8))(plVar27);
          puVar16 = local_328;
        }
      }
    }
  }
  else {
    iVar13 = *(int *)(lVar17 + 0x40);
    if (plVar27 != (longlong *)0x0) {
      LOCK();
      plVar22 = plVar27 + 1;
      *(int *)plVar22 = (int)*plVar22 + -1;
      UNLOCK();
      if ((int)*plVar22 == 0) {
        (**(code **)*plVar27)(plVar27);
        LOCK();
        piVar14 = (int *)((longlong)plVar27 + 0xc);
        *piVar14 = *piVar14 + -1;
        UNLOCK();
        if (*piVar14 == 0) {
          (**(code **)(*plVar27 + 8))(plVar27);
        }
      }
    }
    puVar16 = local_328;
    if (iVar13 < 5) {
      uVar30 = *(undefined4 *)(*(longlong *)(piVar23 + 4) + 0x50);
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
      local_350 = (int *)CONCAT44(local_350._4_4_,uVar30);
      local_358 = (longlong **)CONCAT44(local_358._4_4_,0x1c78);
      FUN_180015b40(&DAT_1802b2230,4,
                    "[%s@%d] Error occured when get module list from procedure, procedureId=%d",
                    "CControlDelegate::GetCurrentConfigOfSolution");
      puVar16 = local_328;
    }
  }
  plVar27 = (longlong *)*local_2a0;
  *local_2a0 = (longlong)local_2a0;
  local_2a0[1] = (longlong)local_2a0;
  plVar22 = local_2a0;
  if (plVar27 != local_2a0) {
    do {
      plVar4 = (longlong *)*plVar27;
      plVar5 = (longlong *)plVar27[3];
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar5 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        plVar22 = local_2a0;
        if ((int)*plVar2 == 0) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar14 = (int *)((longlong)plVar5 + 0xc);
          *piVar14 = *piVar14 + -1;
          UNLOCK();
          plVar22 = local_2a0;
          if (*piVar14 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
            plVar22 = local_2a0;
          }
        }
      }
      operator_delete(plVar27);
      puVar16 = local_328;
      plVar27 = plVar4;
    } while (plVar4 != plVar22);
  }
  operator_delete(plVar22);
  puVar24 = (undefined8 *)*local_2c0;
  *local_2c0 = local_2c0;
  local_2c0[1] = local_2c0;
  puVar21 = local_2c0;
  if (puVar24 != local_2c0) {
    do {
      puVar6 = (undefined8 *)*puVar24;
      plVar27 = (longlong *)puVar24[3];
      if (plVar27 != (longlong *)0x0) {
        LOCK();
        plVar22 = plVar27 + 1;
        *(int *)plVar22 = (int)*plVar22 + -1;
        UNLOCK();
        puVar21 = local_2c0;
        if ((int)*plVar22 == 0) {
          (**(code **)*plVar27)(plVar27);
          LOCK();
          piVar14 = (int *)((longlong)plVar27 + 0xc);
          *piVar14 = *piVar14 + -1;
          UNLOCK();
          puVar21 = local_2c0;
          if (*piVar14 == 0) {
            (**(code **)(*plVar27 + 8))(plVar27);
            puVar21 = local_2c0;
          }
        }
      }
      operator_delete(puVar24);
      puVar16 = local_328;
      puVar24 = puVar6;
    } while (puVar6 != puVar21);
  }
  operator_delete(puVar21);
  puVar24 = (undefined8 *)*local_2b0;
  *local_2b0 = local_2b0;
  local_2b0[1] = local_2b0;
  puVar21 = local_2b0;
  if (puVar24 != local_2b0) {
    do {
      puVar6 = (undefined8 *)*puVar24;
      plVar27 = (longlong *)puVar24[3];
      if (plVar27 != (longlong *)0x0) {
        LOCK();
        plVar22 = plVar27 + 1;
        *(int *)plVar22 = (int)*plVar22 + -1;
        UNLOCK();
        puVar21 = local_2b0;
        if ((int)*plVar22 == 0) {
          (**(code **)*plVar27)(plVar27);
          LOCK();
          piVar14 = (int *)((longlong)plVar27 + 0xc);
          *piVar14 = *piVar14 + -1;
          UNLOCK();
          puVar21 = local_2b0;
          if (*piVar14 == 0) {
            (**(code **)(*plVar27 + 8))(plVar27);
            puVar21 = local_2b0;
          }
        }
      }
      operator_delete(puVar24);
      puVar16 = local_328;
      puVar24 = puVar6;
    } while (puVar6 != puVar21);
  }
  operator_delete(puVar21);
LAB_1800685d0:
  if (local_320 != 0) {
    piVar14 = operator_new(0x58484);
    local_330 = piVar14;
    local_278 = piVar14;
    memset(piVar14,0,0x58484);
    local_1c8 = framework::SolutionConfig::vftable;
    local_1c0 = 0;
    local_1b0 = 0;
    local_1a8 = 0;
    local_1a0 = 0;
    local_1b8 = 0;
    puVar24 = (undefined8 *)*puVar16;
    local_238 = puVar16;
    do {
      uVar29 = 0;
      local_260 = puVar24;
      if (puVar24 == puVar16) {
        iVar13 = FUN_180003bb0(&local_1c8);
        *local_228 = iVar13;
        if (local_2e8 < iVar13) {
          uVar29 = 0xe0000012;
          local_1c8 = framework::SolutionConfig::vftable;
          FUN_180006b00(&local_1b0);
          FUN_180001b70(&local_1c0);
          local_1c8 = google::protobuf::MessageLite::vftable;
          FUN_18001ee90(&local_328);
          operator_delete(local_328);
          FUN_18001ee90(&local_2f8);
          operator_delete(local_2f8);
          FUN_18001ee90(&local_2d0);
          operator_delete(local_2d0);
          FUN_18001ee90(&local_2e0);
          operator_delete(local_2e0);
          FUN_18001ee90(&local_310);
          operator_delete(local_310);
        }
        else {
          cVar10 = FUN_1801a4930(&local_1c8,local_240,local_2e8);
          if (cVar10 == '\0') {
            uVar29 = 0xe0000018;
            cVar10 = FUN_18001dbc0(4);
            if (cVar10 != '\0') {
              uVar20 = FUN_18001db50();
              local_358 = (longlong **)CONCAT44(local_358._4_4_,0x1d0a);
              FUN_180015b40(uVar20,4,"[%s@%d] SerializeToArray failed",
                            "CControlDelegate::GetCurrentConfigOfSolution");
            }
            local_1c8 = framework::SolutionConfig::vftable;
            FUN_180006b00(&local_1b0);
            FUN_180001b70(&local_1c0);
            local_1c8 = google::protobuf::MessageLite::vftable;
            FUN_18001ee90(&local_328);
            operator_delete(local_328);
            FUN_18001ee90(&local_2f8);
            operator_delete(local_2f8);
            FUN_18001ee90(&local_2d0);
            operator_delete(local_2d0);
            FUN_18001ee90(&local_2e0);
            operator_delete(local_2e0);
            FUN_18001ee90(&local_310);
            operator_delete(local_310);
          }
          else {
            dVar8 = (double)FUN_18008f940();
            cVar10 = FUN_18001dbc0(2);
            if (cVar10 != '\0') {
              piVar23 = (int *)(dVar8 - local_230);
              uVar20 = FUN_18001db50();
              local_348 = (undefined8 *)CONCAT44(local_348._4_4_,iVar13);
              local_358 = (longlong **)CONCAT44(local_358._4_4_,0x1d10);
              local_350 = piVar23;
              FUN_180015b40(uVar20,2,
                            "[%s@%d] [time]Get solution configuration data used %.3f ms, total data len is: %d"
                            ,"CControlDelegate::GetCurrentConfigOfSolution");
            }
            local_1c8 = framework::SolutionConfig::vftable;
            FUN_180006b00(&local_1b0);
            FUN_180001b70(&local_1c0);
            local_1c8 = google::protobuf::MessageLite::vftable;
            FUN_18001ee90(&local_328);
            operator_delete(local_328);
            thunk_FUN_18001ee90(&local_2f8);
            FUN_18001f000(&local_2f8);
            FUN_18001ede0(&local_2d0);
            FUN_18001ede0(&local_2e0);
            FUN_18001ede0(&local_310);
          }
        }
        if (piVar14 == (int *)0x0) {
          return uVar29;
        }
        goto LAB_1800692f7;
      }
      plVar27 = puVar24 + 2;
      local_248 = plVar27;
      lVar17 = FUN_18001ec50(*plVar27,local_d8);
      uVar12 = local_338;
      uVar26 = local_338 | 1;
      local_358 = (longlong **)0x14;
      local_338 = uVar26;
      iVar13 = FUN_1800209c0(lVar17,0,*(undefined8 *)(lVar17 + 0x10),"GlobalVariableModule");
      uVar30 = extraout_XMM0_Da_08;
      if (iVar13 == 0) {
LAB_180068728:
        bVar9 = true;
      }
      else {
        lVar17 = FUN_18001ec50(*plVar27,&local_158);
        uVar26 = uVar12 | 3;
        local_358 = (longlong **)0x13;
        local_338 = uVar26;
        iVar13 = FUN_1800209c0(lVar17,0,*(undefined8 *)(lVar17 + 0x10),"LocalVariableModule");
        uVar30 = extraout_XMM0_Da_09;
        if (iVar13 == 0) goto LAB_180068728;
        lVar17 = FUN_18001ec50(*plVar27,&local_198);
        uVar26 = uVar12 | 7;
        local_358 = (longlong **)0xd;
        local_338 = uVar26;
        iVar13 = FUN_1800209c0(lVar17,0,*(undefined8 *)(lVar17 + 0x10),"ProcedureComm");
        uVar30 = extraout_XMM0_Da_10;
        if (iVar13 == 0) goto LAB_180068728;
        bVar9 = false;
      }
      if ((uVar26 & 4) != 0) {
        uVar26 = uVar26 & 0xfffffffb;
        local_338 = uVar26;
        if (0xf < local_180) {
          operator_delete((void *)CONCAT71(uStack_197,local_198));
          uVar30 = extraout_XMM0_Da_11;
        }
        local_180 = 0xf;
        local_188 = 0;
        local_198 = 0;
      }
      if ((uVar26 & 2) != 0) {
        uVar26 = uVar26 & 0xfffffffd;
        local_338 = uVar26;
        if (0xf < local_140) {
          operator_delete((void *)CONCAT71(uStack_157,local_158));
          uVar30 = extraout_XMM0_Da_12;
        }
        local_140 = 0xf;
        local_148 = 0;
        local_158 = 0;
      }
      if (((uVar26 & 1) != 0) && (local_338 = uVar26 & 0xfffffffe, 0xf < local_c0)) {
        operator_delete(local_d8[0]);
        uVar30 = extraout_XMM0_Da_13;
      }
      piVar14 = local_330;
      if (bVar9) {
        pcVar28 = "GlobalValueList-str";
        pcVar25 = "GlobalValueList-str";
        lVar17 = FUN_18001ec50(*plVar27,local_b8);
        local_358 = (longlong **)0xd;
        iVar13 = FUN_1800209c0(lVar17,0,*(undefined8 *)(lVar17 + 0x10),"ProcedureComm");
        if (0xf < local_a0) {
          operator_delete(local_b8[0]);
        }
        if (iVar13 == 0) {
          pcVar28 = "##ExportModuleData##";
          pcVar25 = "##ImportModuleData##";
        }
        local_318[0] = 0;
        pvVar18 = operator_new(0x40000);
        local_290 = 0;
        plStack_288 = (longlong *)0x0;
        FUN_180071f20(&local_290,pvVar18,local_334);
        uVar20 = local_290;
        local_350 = local_318;
        local_358 = (longlong **)CONCAT44(local_358._4_4_,0x40000);
        iVar13 = FUN_1800434c0(local_280,*(undefined4 *)(*plVar27 + 0x2c),pcVar28,local_290);
        if (iVar13 == -0x1fffffee) {
          pvVar18 = operator_new((longlong)local_318[0]);
          local_270 = 0;
          plStack_268 = (longlong *)0x0;
          FUN_180071f20(&local_270,pvVar18,local_334);
          FUN_18001d870(&local_290,&local_270);
          plVar22 = plStack_268;
          if (plStack_268 != (longlong *)0x0) {
            LOCK();
            plVar4 = plStack_268 + 1;
            *(int *)plVar4 = (int)*plVar4 + -1;
            UNLOCK();
            if ((int)*plVar4 == 0) {
              (**(code **)*plStack_268)(plStack_268);
              LOCK();
              piVar14 = (int *)((longlong)plVar22 + 0xc);
              *piVar14 = *piVar14 + -1;
              UNLOCK();
              if (*piVar14 == 0) {
                (**(code **)(*plStack_268 + 8))();
              }
            }
          }
          uVar20 = local_290;
          local_350 = local_318;
          local_358 = (longlong **)CONCAT44(local_358._4_4_,local_318[0]);
          iVar13 = FUN_1800434c0(local_280,*(undefined4 *)(*plVar27 + 0x2c),pcVar28,local_290);
        }
        if (iVar13 == 0) {
          lVar17 = FUN_180006940(&local_1b0);
          uVar30 = *(undefined4 *)(*plVar27 + 0x2c);
          *(uint *)(lVar17 + 0x10) = *(uint *)(lVar17 + 0x10) | 1;
          *(undefined4 *)(lVar17 + 0x30) = uVar30;
          uVar19 = FUN_180001ce0();
          FUN_18003fbe0(uVar19,pcVar25);
          iVar13 = local_318[0];
          FUN_18003fd60(uVar19,uVar20,(longlong)local_318[0]);
          cVar10 = FUN_18001dbc0(2);
          if (cVar10 != '\0') {
            uVar30 = *(undefined4 *)(*plVar27 + 0x2c);
            uVar20 = FUN_18001db50();
            local_348 = (undefined8 *)CONCAT44(local_348._4_4_,iVar13);
            local_350 = (int *)CONCAT44(local_350._4_4_,uVar30);
            local_358 = (longlong **)CONCAT44(local_358._4_4_,0x1cba);
            FUN_180015b40(uVar20,2,"[%s@%d] Module %d value data  size is %d",
                          "CControlDelegate::GetCurrentConfigOfSolution");
          }
        }
        else {
          cVar10 = FUN_18001dbc0(4);
          if (cVar10 != '\0') {
            puVar21 = (undefined8 *)FUN_18008f870(local_78,iVar13);
            if (0xf < (ulonglong)puVar21[3]) {
              puVar21 = (undefined8 *)*puVar21;
            }
            uVar30 = *(undefined4 *)(*plVar27 + 0x2c);
            uVar20 = FUN_18001db50();
            local_350 = (int *)CONCAT44(local_350._4_4_,uVar30);
            local_358 = (longlong **)CONCAT44(local_358._4_4_,0x1cbe);
            local_348 = puVar21;
            FUN_180015b40(uVar20,4,"[%s@%d] Get module %d value list failed, error code=%s",
                          "CControlDelegate::GetCurrentConfigOfSolution");
            if (0xf < local_60) {
              operator_delete(local_78[0]);
            }
          }
        }
        plVar27 = plStack_288;
        piVar14 = local_330;
        if (plStack_288 != (longlong *)0x0) {
          LOCK();
          plVar22 = plStack_288 + 1;
          *(int *)plVar22 = (int)*plVar22 + -1;
          UNLOCK();
          if ((int)*plVar22 == 0) {
            (**(code **)*plStack_288)(plStack_288);
            LOCK();
            piVar23 = (int *)((longlong)plVar27 + 0xc);
            *piVar23 = *piVar23 + -1;
            UNLOCK();
            piVar14 = local_330;
            if (*piVar23 == 0) {
              (**(code **)(*plStack_288 + 8))();
              piVar14 = local_330;
            }
          }
        }
      }
      else {
        lVar17 = *plVar27;
        if (*(int *)(lVar17 + 0x30) == 3) {
          local_258 = 0;
          if ((DAT_1802b3b28 & 1) == 0) {
            DAT_1802b3b28 = DAT_1802b3b28 | 1;
            atexit((_func_5014 *)&DAT_180202e90);
          }
          iVar13 = FUN_180125070();
          if (iVar13 == 0) {
            uVar20 = FUN_18001ec50(*plVar27,local_1e8);
            uVar20 = FUN_1800daaf0(&local_178,uVar20,DAT_1802a66c4 == 1);
            FUN_1800e6d50(extraout_XMM0_Da_14,local_138,uVar20);
            if (7 < local_160) {
              operator_delete((void *)CONCAT62(uStack_176,local_178));
            }
            local_160 = 7;
            local_168 = 0;
            local_178 = 0;
            local_1f8 = 7;
            local_200 = 0;
            local_210[0] = 0;
            FUN_18003efa0(local_210,local_138,0,0xffffffffffffffff);
            FUN_1800dabb0(local_118,local_210,1);
            if ((DAT_1802b3b28 & 1) == 0) {
              DAT_1802b3b28 = DAT_1802b3b28 | 1;
              atexit((_func_5014 *)&DAT_180202e90);
            }
            iVar13 = FUN_180125bb0();
            if (0xf < local_100) {
              operator_delete(local_118[0]);
            }
            pvVar18 = local_138[0];
            piVar14 = local_330;
            if (7 < local_120) {
LAB_180068d59:
              operator_delete(pvVar18);
              piVar14 = local_330;
            }
          }
          else {
            cVar10 = FUN_18001dbc0(4);
            piVar14 = local_330;
            if (cVar10 != '\0') {
              puVar21 = (undefined8 *)FUN_18008f870(local_98,iVar13);
              if (0xf < (ulonglong)puVar21[3]) {
                puVar21 = (undefined8 *)*puVar21;
              }
              uVar30 = *(undefined4 *)(*plVar27 + 0x2c);
              uVar20 = FUN_18001db50();
              local_350 = (int *)CONCAT44(local_350._4_4_,uVar30);
              local_358 = (longlong **)CONCAT44(local_358._4_4_,0x1cd5);
              local_348 = puVar21;
              FUN_180015b40(uVar20,4,"[%s@%d] Get handle for module[%d] failed, error code=%s",
                            "CControlDelegate::GetCurrentConfigOfSolution");
              pvVar18 = local_98[0];
              piVar14 = local_330;
              if (0xf < local_80) goto LAB_180068d59;
            }
          }
LAB_180068d64:
          if (iVar13 == 0) {
            lVar17 = FUN_180006940(&local_1b0);
            uVar30 = *(undefined4 *)(puVar24[2] + 0x2c);
            *(uint *)(lVar17 + 0x10) = *(uint *)(lVar17 + 0x10) | 1;
            *(undefined4 *)(lVar17 + 0x30) = uVar30;
            if (0 < *piVar14) {
              do {
                iVar13 = (int)uVar29;
                uVar20 = FUN_180001ce0(lVar17);
                FUN_18003fbe0(uVar20,piVar14 + (longlong)iVar13 * 0x161 + 1);
                FUN_18003fca0(uVar20,piVar14 + (longlong)iVar13 * 0x161 + 0x42);
                uVar29 = (ulonglong)(iVar13 + 1U);
                piVar14 = local_330;
              } while ((int)(iVar13 + 1U) < *local_330);
            }
            goto LAB_180068eae;
          }
        }
        else {
          if (*(int *)(lVar17 + 0x30) == 5) {
            iVar13 = FUN_180057e50(uVar30,*(undefined4 *)(lVar17 + 0x2c),local_330);
            goto LAB_180068d64;
          }
          if (*(int *)(lVar17 + 0x30) == 4) {
            iVar13 = FUN_180057960(uVar30,*(undefined4 *)(lVar17 + 0x2c),local_330);
            goto LAB_180068d64;
          }
          iVar13 = -0x1fffffe8;
          cVar10 = FUN_18001dbc0(4);
          if (cVar10 != '\0') {
            uVar30 = *(undefined4 *)(*plVar27 + 0x30);
            uVar20 = FUN_18001db50();
            local_350 = (int *)CONCAT44(local_350._4_4_,uVar30);
            local_358 = (longlong **)CONCAT44(local_358._4_4_,0x1ce3);
            FUN_180015b40(uVar20,4,"[%s@%d] Unknown module type %d",
                          "CControlDelegate::GetCurrentConfigOfSolution");
          }
        }
        cVar10 = FUN_18001dbc0(4);
        piVar14 = local_330;
        if (cVar10 != '\0') {
          puVar21 = (undefined8 *)FUN_18008f870(local_f8,iVar13);
          if (0xf < (ulonglong)puVar21[3]) {
            puVar21 = (undefined8 *)*puVar21;
          }
          uVar30 = *(undefined4 *)(*plVar27 + 0x2c);
          uVar20 = FUN_18001db50();
          local_350 = (int *)CONCAT44(local_350._4_4_,uVar30);
          local_358 = (longlong **)CONCAT44(local_358._4_4_,0x1cf5);
          local_348 = puVar21;
          FUN_180015b40(uVar20,4,
                        "[%s@%d] Get current alg config for module[%d] failed, error code=%s",
                        "CControlDelegate::GetCurrentConfigOfSolution");
          piVar14 = local_330;
          if (0xf < local_e0) {
            operator_delete(local_f8[0]);
            piVar14 = local_330;
          }
        }
      }
LAB_180068eae:
      puVar24 = (undefined8 *)*puVar24;
    } while( true );
  }
  goto LAB_180069247;
LAB_180068308:
  piVar23 = *(int **)piVar23;
  if (piVar23 == piVar14) goto LAB_1800685d0;
  goto LAB_1800681a0;
}

