
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_180061de0(longlong *param_1,longlong *param_2,undefined8 param_3)

{
  longlong *plVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  undefined4 *puVar4;
  undefined1 auVar5 [16];
  double dVar6;
  double dVar7;
  bool bVar8;
  char cVar9;
  int iVar10;
  BOOL BVar11;
  DWORD DVar12;
  int iVar13;
  undefined8 uVar14;
  undefined8 *puVar15;
  undefined8 *puVar16;
  wchar_t *_Name;
  HANDLE pvVar17;
  longlong *plVar18;
  longlong *plVar19;
  longlong lVar20;
  __uint64 _Var21;
  int *piVar22;
  HANDLE *ppvVar23;
  undefined8 uVar24;
  undefined4 *puVar25;
  longlong *plVar26;
  longlong lVar27;
  int iVar28;
  longlong *plVar29;
  undefined8 *puVar30;
  int iVar31;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar32;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined4 extraout_XMM0_Da_02;
  undefined4 extraout_XMM0_Da_03;
  undefined4 extraout_XMM0_Da_04;
  undefined4 extraout_XMM0_Da_05;
  undefined4 extraout_XMM0_Da_06;
  undefined4 extraout_XMM0_Da_07;
  undefined4 uVar33;
  undefined4 extraout_XMM0_Da_08;
  undefined4 extraout_XMM0_Da_09;
  undefined4 uVar34;
  undefined4 uVar35;
  undefined1 auStack_618 [32];
  longlong **local_5f8;
  HANDLE *local_5f0;
  HANDLE *local_5e8;
  undefined4 **local_5e0;
  int *local_5d8;
  int *local_5d0;
  undefined4 *local_5c8;
  longlong *local_5b8;
  longlong local_5b0;
  int *local_5a8;
  int local_5a0;
  int local_59c;
  undefined4 local_598;
  undefined4 local_594;
  longlong *local_590;
  longlong local_588;
  longlong *local_580;
  longlong local_578;
  HANDLE local_570;
  HANDLE local_568;
  undefined8 *local_560;
  undefined8 local_558;
  undefined8 *local_550;
  undefined8 local_548;
  longlong *local_540;
  undefined8 local_538;
  longlong *local_530;
  longlong *local_528;
  longlong *local_520;
  undefined8 local_518;
  undefined8 *local_510;
  undefined8 local_508;
  undefined4 local_500 [2];
  longlong *local_4f8;
  undefined4 local_4f0;
  undefined4 local_4ec;
  undefined4 local_4e8 [2];
  longlong *local_4e0;
  longlong local_4d8;
  longlong *local_4d0;
  longlong *local_4c8;
  int *local_4c0;
  longlong *local_4b8;
  LARGE_INTEGER local_4b0;
  LARGE_INTEGER local_4a8;
  LARGE_INTEGER local_4a0;
  longlong *local_498;
  undefined4 *local_490;
  undefined4 *local_488;
  longlong *local_480;
  LARGE_INTEGER local_478;
  undefined4 *local_470;
  undefined1 *local_468;
  undefined2 local_460 [8];
  undefined8 local_450;
  undefined8 local_448;
  undefined8 local_440;
  longlong local_438 [3];
  undefined8 local_420;
  longlong local_418 [3];
  undefined8 local_400;
  longlong local_3f8 [3];
  undefined8 local_3e0;
  undefined1 local_3d8 [16];
  undefined1 local_3c8 [16];
  undefined1 local_3b8 [32];
  undefined1 local_398 [32];
  undefined1 local_378 [32];
  undefined1 local_358 [32];
  longlong *local_338 [4];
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
  undefined2 local_2b8;
  undefined6 uStack_2b6;
  undefined8 local_2a8;
  ulonglong local_2a0;
  undefined2 local_298;
  undefined6 uStack_296;
  undefined8 local_288;
  ulonglong local_280;
  void *local_278 [3];
  ulonglong local_260;
  void *local_258 [3];
  ulonglong local_240;
  undefined1 local_238 [32];
  _stat64i32 local_218;
  undefined1 local_1e8 [48];
  undefined1 local_1b8 [8];
  undefined1 local_1b0 [104];
  undefined1 local_148 [8];
  undefined1 local_140 [104];
  undefined1 local_d8 [8];
  undefined1 local_d0 [104];
  ulonglong local_68;
  
  local_440 = 0xfffffffffffffffe;
  local_68 = DAT_1802a6230 ^ (ulonglong)auStack_618;
  *(undefined1 *)(param_1 + 0x94) = 1;
  *(undefined4 *)(param_1 + 0x95) = 0;
  local_530 = param_1;
  local_4b8 = param_1;
  local_480 = param_2;
  cVar9 = FUN_18001dbc0(2);
  uVar32 = extraout_XMM0_Da;
  if (cVar9 != '\0') {
    uVar14 = FUN_18001db50();
    local_5f8 = (longlong **)CONCAT44(local_5f8._4_4_,0x1879);
    uVar32 = FUN_180015b40(uVar14,2,"[%s@%d] [Import Procedure][Async Begin]",
                           "CControlDelegate::AsyncImportProcedureDataFromFile");
  }
  local_5a8 = (int *)0x0;
  local_4c0 = (int *)0x0;
  local_508 = 0;
  puVar15 = (undefined8 *)FUN_18001f150(uVar32,0,0);
  local_510 = puVar15;
  uVar14 = FUN_18008f4e0(&local_2b8);
  FUN_18003e9c0(local_338,uVar14,L"/ImportProcedureDataFile");
  if (7 < local_2a0) {
    operator_delete((void *)CONCAT62(uStack_2b6,local_2b8));
  }
  local_2a0 = 7;
  local_2a8 = 0;
  local_2b8 = 0;
  FUN_18004de50(param_1,local_338);
  local_448 = 7;
  local_450 = 0;
  local_460[0] = 0;
  FUN_18003efa0(local_460,param_3,0,0xffffffffffffffff);
  puVar16 = (undefined8 *)FUN_1800dabb0(local_258,local_460,1);
  if (0xf < (ulonglong)puVar16[3]) {
    puVar16 = (undefined8 *)*puVar16;
  }
  _Name = (wchar_t *)FUN_1800daac0(&local_298,puVar16,DAT_1802a66c4 == 1);
  if (7 < *(ulonglong *)(_Name + 0xc)) {
    _Name = *(wchar_t **)_Name;
  }
  iVar10 = _wstat64i32(_Name,&local_218);
  uVar32 = extraout_XMM0_Da_00;
  if (7 < local_280) {
    operator_delete((void *)CONCAT62(uStack_296,local_298));
    uVar32 = extraout_XMM0_Da_01;
  }
  local_280 = 7;
  local_288 = 0;
  local_298 = 0;
  if ((iVar10 == 0) && ((local_218.st_mode & 0x8000) != 0)) {
    bVar8 = true;
  }
  else {
    bVar8 = false;
  }
  if (0xf < local_240) {
    operator_delete(local_258[0]);
    uVar32 = extraout_XMM0_Da_02;
  }
  if (bVar8) {
    local_59c = FUN_18004dcc0(uVar32,local_338,param_3);
  }
  else {
    local_59c = FUN_180053930(param_1,param_3,2);
  }
  iVar10 = local_59c;
  if (local_59c == 0) {
    dVar7 = 0.0;
    BVar11 = QueryPerformanceFrequency(&local_478);
    if ((BVar11 == 0) || (BVar11 = QueryPerformanceCounter(&local_4a8), BVar11 == 0)) {
      uVar32 = SUB84(DAT_18023a738,0);
      uVar35 = (undefined4)((ulonglong)DAT_18023a738 >> 0x20);
    }
    else {
      uVar32 = SUB84(DAT_18023a738,0);
      uVar35 = (undefined4)((ulonglong)DAT_18023a738 >> 0x20);
      dVar7 = ((double)local_4a8.QuadPart / (double)local_478.QuadPart) * DAT_18023a738;
    }
    pvVar17 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
    local_568 = pvVar17;
    local_570 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
    if ((pvVar17 == (HANDLE)0x0) || (local_570 == (HANDLE)0x0)) {
      cVar9 = FUN_18001dbc0(4);
      piVar22 = (int *)0x0;
      iVar10 = -0x1ffffffe;
      if (cVar9 != '\0') {
        DVar12 = GetLastError();
        if ((DAT_1802b2218 & 1) == 0) {
          DAT_1802b2218 = DAT_1802b2218 | 1;
          _DAT_1802b2230 = 1;
          DAT_1802b2238 = 0;
          DAT_1802b2240 = 0;
          uRam00000001802b2248 = 0;
          DAT_1802b2250 = 0;
          uRam00000001802b2258 = 0;
          DAT_1802b2260 = 0;
          uRam00000001802b2268 = 0;
          _DAT_1802b2270 = 0;
          atexit(thunk_FUN_18001da80);
        }
        local_5f0 = (HANDLE *)CONCAT44(local_5f0._4_4_,DVar12);
        local_5f8 = (longlong **)CONCAT44(local_5f8._4_4_,0x189d);
        FUN_180015b40(&DAT_1802b2230,4,
                      "[%s@%d] [Import Procedure] Create event failed, sys error code=%d",
                      "CControlDelegate::AsyncImportProcedureDataFromFile");
        piVar22 = (int *)0x0;
      }
    }
    else {
      local_5b0 = 0;
      plVar18 = (longlong *)FUN_18001f150(extraout_XMM0_Da_03,0,0);
      local_578 = 0;
      local_5b8 = plVar18;
      plVar19 = (longlong *)FUN_18001f150(extraout_XMM0_Da_04,0,0);
      local_588 = 0;
      local_580 = plVar19;
      local_590 = (longlong *)FUN_18001f150(extraout_XMM0_Da_05,0,0);
      param_2 = (longlong *)*param_2;
      plVar26 = (longlong *)*param_2;
      local_4f8 = param_2;
      if (plVar26 != param_2) {
LAB_180062170:
        uVar34 = *(undefined4 *)((longlong)plVar26 + 0x1c);
        local_4ec = uVar34;
        DVar12 = WaitForSingleObject((HANDLE)local_4b8[0x90],0);
        puVar15 = local_510;
        if (((DVar12 & 0xffffff7f) != 0) &&
           ((uVar33 = extraout_XMM0_Da_06, DVar12 == 0x102 ||
            (DVar12 = GetLastError(), puVar15 = local_510, uVar33 = extraout_XMM0_Da_07, DVar12 != 0
            )))) {
          local_558 = 0;
          local_560 = (undefined8 *)FUN_18001f150(uVar33,0,0);
          local_548 = 0;
          local_550 = (undefined8 *)FUN_18001f150(extraout_XMM0_Da_08,0,0);
          local_538 = 0;
          local_540 = (longlong *)FUN_18001f150(extraout_XMM0_Da_09,0,0);
          if ((DAT_1802b2888 & 1) == 0) {
            DAT_1802b2888 = DAT_1802b2888 | 1;
            FUN_180108350();
            atexit(thunk_FUN_180108610);
          }
          local_5f8 = &local_540;
          local_59c = FUN_180115850(&DAT_1802b2890,uVar34,&local_560,&local_550);
          plVar29 = local_540;
          if (local_59c == 0) goto code_r0x00018006225e;
          cVar9 = FUN_18001dbc0(4);
          if (cVar9 != '\0') {
            uVar14 = FUN_18001db50();
            local_5f0 = (HANDLE *)CONCAT44(local_5f0._4_4_,uVar34);
            local_5f8 = (longlong **)CONCAT44(local_5f8._4_4_,0x18b7);
            FUN_180015b40(uVar14,4,
                          "[%s@%d] [Import Procedure] Error occured get module list from procedure, procedureId=%d"
                          ,"CControlDelegate::AsyncImportProcedureDataFromFile");
          }
          plVar26 = (longlong *)*local_540;
          *local_540 = (longlong)local_540;
          local_540[1] = (longlong)local_540;
          plVar19 = local_540;
          if (plVar26 != local_540) {
            do {
              plVar29 = (longlong *)*plVar26;
              plVar18 = (longlong *)plVar26[3];
              if (plVar18 != (longlong *)0x0) {
                LOCK();
                plVar2 = plVar18 + 1;
                *(int *)plVar2 = (int)*plVar2 + -1;
                UNLOCK();
                plVar19 = local_540;
                if ((int)*plVar2 == 0) {
                  (**(code **)*plVar18)(plVar18);
                  LOCK();
                  piVar22 = (int *)((longlong)plVar18 + 0xc);
                  *piVar22 = *piVar22 + -1;
                  UNLOCK();
                  plVar19 = local_540;
                  if (*piVar22 == 0) {
                    (**(code **)(*plVar18 + 8))(plVar18);
                    plVar19 = local_540;
                  }
                }
              }
              operator_delete(plVar26);
              plVar26 = plVar29;
              plVar18 = local_5b8;
            } while (plVar29 != plVar19);
          }
          operator_delete(plVar19);
          puVar15 = (undefined8 *)*local_550;
          *local_550 = local_550;
          local_550[1] = local_550;
          puVar16 = local_550;
          if (puVar15 != local_550) {
            do {
              puVar30 = (undefined8 *)*puVar15;
              plVar26 = (longlong *)puVar15[3];
              if (plVar26 != (longlong *)0x0) {
                LOCK();
                plVar18 = plVar26 + 1;
                *(int *)plVar18 = (int)*plVar18 + -1;
                UNLOCK();
                puVar16 = local_550;
                if ((int)*plVar18 == 0) {
                  (**(code **)*plVar26)(plVar26);
                  LOCK();
                  piVar22 = (int *)((longlong)plVar26 + 0xc);
                  *piVar22 = *piVar22 + -1;
                  UNLOCK();
                  puVar16 = local_550;
                  if (*piVar22 == 0) {
                    (**(code **)(*plVar26 + 8))(plVar26);
                    puVar16 = local_550;
                  }
                }
              }
              operator_delete(puVar15);
              puVar15 = puVar30;
              plVar18 = local_5b8;
            } while (puVar30 != puVar16);
          }
          operator_delete(puVar16);
          puVar15 = (undefined8 *)*local_560;
          *local_560 = local_560;
          local_560[1] = local_560;
          puVar16 = local_560;
          if (puVar15 != local_560) {
            do {
              puVar30 = (undefined8 *)*puVar15;
              plVar26 = (longlong *)puVar15[3];
              if (plVar26 != (longlong *)0x0) {
                LOCK();
                plVar18 = plVar26 + 1;
                *(int *)plVar18 = (int)*plVar18 + -1;
                UNLOCK();
                puVar16 = local_560;
                if ((int)*plVar18 == 0) {
                  (**(code **)*plVar26)(plVar26);
                  LOCK();
                  piVar22 = (int *)((longlong)plVar26 + 0xc);
                  *piVar22 = *piVar22 + -1;
                  UNLOCK();
                  puVar16 = local_560;
                  if (*piVar22 == 0) {
                    (**(code **)(*plVar26 + 8))(plVar26);
                    puVar16 = local_560;
                  }
                }
              }
              operator_delete(puVar15);
              puVar15 = puVar30;
              plVar18 = local_5b8;
            } while (puVar30 != puVar16);
          }
          operator_delete(puVar16);
          puVar15 = local_510;
        }
      }
LAB_1800626db:
      iVar10 = 0;
      FUN_180071e70(&local_5b8,plVar18,*puVar15,puVar15);
      param_1 = local_4b8;
      puVar4 = (undefined4 *)local_4b8[0x7d];
      for (puVar25 = (undefined4 *)local_4b8[0x7c]; puVar25 != puVar4; puVar25 = puVar25 + 10) {
        uVar34 = *puVar25;
        if ((DAT_1802b2888 & 1) == 0) {
          DAT_1802b2888 = DAT_1802b2888 | 1;
          FUN_180108350();
          atexit(thunk_FUN_180108610);
        }
        uVar34 = FUN_18010aa90(&DAT_1802b2890,&local_4d8,uVar34);
        plVar26 = local_5b8;
        if (local_4d8 != 0) {
          lVar20 = FUN_18001f260(uVar34,local_5b8,local_5b8[1],&local_4d8);
          if (local_5b0 == 0x7fffffffffffffe) {
            std::_Xlength_error("list<T> too long");
            puVar15 = local_510;
            break;
          }
          local_5b0 = local_5b0 + 1;
          plVar26[1] = lVar20;
          **(longlong **)(lVar20 + 8) = lVar20;
        }
        plVar26 = local_4d0;
        if (local_4d0 != (longlong *)0x0) {
          LOCK();
          plVar18 = local_4d0 + 1;
          *(int *)plVar18 = (int)*plVar18 + -1;
          UNLOCK();
          if ((int)*plVar18 == 0) {
            (**(code **)*local_4d0)(local_4d0);
            LOCK();
            piVar22 = (int *)((longlong)plVar26 + 0xc);
            *piVar22 = *piVar22 + -1;
            UNLOCK();
            if (*piVar22 == 0) {
              (**(code **)(*local_4d0 + 8))();
            }
          }
        }
        puVar15 = local_510;
      }
      if (((local_5b0 == 0) && (local_578 == 0)) && (local_588 == 0)) {
        cVar9 = FUN_18001dbc0(4);
        if (cVar9 != '\0') {
          uVar14 = FUN_18001db50();
          local_5f8 = (longlong **)CONCAT44(local_5f8._4_4_,0x18d6);
          FUN_180015b40(uVar14,4,"[%s@%d] [Import Procedure] Module node list is empty",
                        "CControlDelegate::AsyncImportProcedureDataFromFile");
        }
        FUN_18001ee90(&local_590);
        operator_delete(local_590);
        FUN_18001ee90(&local_580);
        operator_delete(local_580);
        FUN_18001ee90(&local_5b8);
        operator_delete(local_5b8);
      }
      else {
        LOCK();
        local_598 = 0;
        UNLOCK();
        iVar28 = (int)local_5b0 + (int)local_578 + (int)local_588;
        auVar5._8_8_ = 0;
        auVar5._0_8_ = (longlong)iVar28;
        _Var21 = SUB168(ZEXT816(4) * auVar5,0);
        if (SUB168(ZEXT816(4) * auVar5,8) != 0) {
          _Var21 = 0xffffffffffffffff;
        }
        local_5a0 = iVar28;
        piVar22 = operator_new(_Var21);
        local_5a8 = piVar22;
        local_4c0 = piVar22;
        memset(piVar22,0,(longlong)iVar28 * 4);
        FUN_1800650f0(param_1);
        plVar18 = local_5b8;
        plVar26 = (longlong *)*local_5b8;
        iVar31 = iVar10;
        if (plVar26 != local_5b8) {
          local_528 = (longlong *)local_3b8;
          local_4e8[0] = 2;
          local_470 = &local_598;
          local_498 = param_1;
          local_530 = local_438;
          do {
            local_5d0 = piVar22 + iVar31;
            iVar31 = iVar31 + 1;
            local_5c8 = local_4e8;
            local_5d8 = &local_5a0;
            local_5e0 = &local_470;
            local_5e8 = &local_570;
            local_5f0 = &local_568;
            local_5f8 = local_338;
            uVar14 = FUN_180070e00(local_1b8);
            plVar19 = (longlong *)FUN_180070f00(local_3b8,uVar14);
            local_4e0 = plVar19;
            if ((DAT_1802b3980 & 1) == 0) {
              DAT_1802b3980 = DAT_1802b3980 | 1;
              FUN_18015adb0();
              atexit(FUN_180202e30);
            }
            local_420 = 0;
            FUN_1800f3f70(local_438,plVar19);
            FUN_1800fbd60(&DAT_1802b3a10,local_438);
            plVar29 = (longlong *)plVar19[3];
            if (plVar29 != (longlong *)0x0) {
              (**(code **)(*plVar29 + 0x20))(plVar29,plVar29 != plVar19);
              plVar19[3] = 0;
            }
            plVar29 = (longlong *)plVar19[3];
            if (plVar29 != (longlong *)0x0) {
              (**(code **)(*plVar29 + 0x20))(plVar29,plVar29 != plVar19);
              plVar19[3] = 0;
            }
            FUN_180049380(local_1b0);
            plVar26 = (longlong *)*plVar26;
            piVar22 = local_5a8;
          } while (plVar26 != plVar18);
        }
        plVar18 = local_580;
        plVar26 = (longlong *)*local_580;
        if (plVar26 != local_580) {
          local_528 = (longlong *)local_378;
          local_500[0] = 2;
          local_490 = &local_598;
          local_4c8 = param_1;
          local_530 = local_3f8;
          do {
            local_5d0 = piVar22 + iVar31;
            iVar31 = iVar31 + 1;
            local_5c8 = local_500;
            local_5d8 = &local_5a0;
            local_5e0 = &local_490;
            local_5e8 = &local_570;
            local_5f0 = &local_568;
            local_5f8 = local_338;
            uVar14 = FUN_180070f90(local_148);
            plVar19 = (longlong *)FUN_180071090(local_378,uVar14);
            local_4e0 = plVar19;
            if ((DAT_1802b3980 & 1) == 0) {
              DAT_1802b3980 = DAT_1802b3980 | 1;
              FUN_18015adb0();
              atexit(FUN_180202e30);
            }
            local_3e0 = 0;
            FUN_1800f3f70(local_3f8,plVar19);
            FUN_1800fbd60(&DAT_1802b3a10,local_3f8);
            plVar29 = (longlong *)plVar19[3];
            if (plVar29 != (longlong *)0x0) {
              (**(code **)(*plVar29 + 0x20))(plVar29,plVar29 != plVar19);
              plVar19[3] = 0;
            }
            plVar29 = (longlong *)plVar19[3];
            if (plVar29 != (longlong *)0x0) {
              (**(code **)(*plVar29 + 0x20))(plVar29,plVar29 != plVar19);
              plVar19[3] = 0;
            }
            FUN_180049380(local_140);
            plVar26 = (longlong *)*plVar26;
            piVar22 = local_5a8;
          } while (plVar26 != plVar18);
        }
        plVar18 = local_590;
        plVar26 = (longlong *)*local_590;
        if (plVar26 != local_590) {
          local_528 = (longlong *)local_358;
          local_4f0 = 2;
          local_488 = &local_598;
          local_4e0 = param_1;
          local_530 = local_418;
          do {
            local_5d0 = local_5a8 + iVar31;
            iVar31 = iVar31 + 1;
            local_5c8 = &local_4f0;
            local_5d8 = &local_5a0;
            local_5e0 = &local_488;
            local_5e8 = &local_570;
            local_5f0 = &local_568;
            local_5f8 = local_338;
            uVar14 = FUN_180071120(local_d8);
            plVar19 = (longlong *)FUN_180071220(local_358,uVar14);
            local_4c8 = plVar19;
            if ((DAT_1802b3980 & 1) == 0) {
              DAT_1802b3980 = DAT_1802b3980 | 1;
              FUN_18015adb0();
              atexit(FUN_180202e30);
            }
            local_400 = 0;
            FUN_1800f3f70(local_418,plVar19);
            FUN_1800fbd60(&DAT_1802b3a10,local_418);
            plVar29 = (longlong *)plVar19[3];
            if (plVar29 != (longlong *)0x0) {
              (**(code **)(*plVar29 + 0x20))(plVar29,plVar29 != plVar19);
              plVar19[3] = 0;
            }
            plVar29 = (longlong *)plVar19[3];
            if (plVar29 != (longlong *)0x0) {
              (**(code **)(*plVar29 + 0x20))(plVar29,plVar29 != plVar19);
              plVar19[3] = 0;
            }
            FUN_180049380(local_d0);
            plVar26 = (longlong *)*plVar26;
          } while (plVar26 != plVar18);
        }
        iVar31 = FUN_1800da550(local_568,0xffffffff);
        if ((iVar31 != 0) && (cVar9 = FUN_18001dbc0(4), cVar9 != '\0')) {
          ppvVar23 = (HANDLE *)FUN_18008f870(local_278,iVar31);
          if ((HANDLE)0xf < ppvVar23[3]) {
            ppvVar23 = *ppvVar23;
          }
          uVar14 = FUN_18001db50();
          local_5f8 = (longlong **)CONCAT44(local_5f8._4_4_,0x1906);
          local_5f0 = ppvVar23;
          FUN_180015b40(uVar14,4,
                        "[%s@%d] [Import Procedure] Wait for load threads to finish failed, error code=%s"
                        ,"CControlDelegate::AsyncImportProcedureDataFromFile");
          if (0xf < local_260) {
            operator_delete(local_278[0]);
          }
        }
        iVar13 = FUN_1800da550(local_570,0);
        iVar31 = local_59c;
        if ((iVar13 == 0) && (piVar22 = local_5a8, 0 < iVar28)) {
          do {
            iVar31 = *piVar22;
            if (*piVar22 != 0) break;
            iVar10 = iVar10 + 1;
            piVar22 = piVar22 + 1;
            iVar31 = local_59c;
          } while (iVar10 < iVar28);
        }
        local_59c = iVar31;
        BVar11 = QueryPerformanceFrequency(&local_4b0);
        dVar6 = 0.0;
        if ((BVar11 != 0) &&
           (BVar11 = QueryPerformanceCounter(&local_4a0), dVar6 = 0.0, BVar11 != 0)) {
          dVar6 = ((double)local_4a0.QuadPart / (double)local_4b0.QuadPart) *
                  (double)CONCAT44(uVar35,uVar32);
        }
        cVar9 = FUN_18001dbc0(2);
        if (cVar9 != '\0') {
          uVar14 = FUN_18001db50();
          local_5f8 = (longlong **)CONCAT44(local_5f8._4_4_,0x1917);
          local_5f0 = (HANDLE *)(dVar6 - dVar7);
          FUN_180015b40(uVar14,2,"[%s@%d] [Import Procedure] Loading procedure data used %.3f ms",
                        "CControlDelegate::AsyncImportProcedureDataFromFile");
        }
        FUN_18001ee90(&local_590);
        operator_delete(local_590);
        FUN_18001ee90(&local_580);
        operator_delete(local_580);
        FUN_18001ee90(&local_5b8);
        operator_delete(local_5b8);
        puVar15 = local_510;
      }
      piVar22 = local_5a8;
      iVar10 = local_59c;
      if (local_59c == 0) {
        local_520 = (longlong *)0x0;
        local_518 = 0;
        local_520 = (longlong *)FUN_180079120(&local_520);
        lVar20 = param_1[0x7d];
        for (lVar27 = param_1[0x7c]; lVar27 != lVar20; lVar27 = lVar27 + 0x28) {
          local_5f8._1_7_ = (undefined7)((ulonglong)local_5f8 >> 8);
          local_5f8 = (longlong **)CONCAT71(local_5f8._1_7_,DAT_1802b2205);
          FUN_180071bb0(&local_520,local_3d8,0,lVar27);
        }
        for (puVar16 = (undefined8 *)*puVar15; puVar16 != puVar15; puVar16 = (undefined8 *)*puVar16)
        {
          local_594 = *(undefined4 *)(puVar16[2] + 0x2c);
          local_5f8._1_7_ = (undefined7)((ulonglong)local_5f8 >> 8);
          local_5f8 = (longlong **)CONCAT71(local_5f8._1_7_,DAT_1802b2205);
          FUN_180071bb0(&local_520,local_3c8,0,&local_594);
        }
        local_2e0 = 0xf;
        local_2e8 = 0;
        local_2f8 = 0;
        FUN_180006300(&local_2f8,&DAT_18021cf35,0);
        local_5f8 = &local_520;
        iVar10 = FUN_180060cb0(param_1,&local_2f8,param_1 + 0x95);
        if (0xf < local_2e0) {
          operator_delete((void *)CONCAT71(uStack_2f7,local_2f8));
        }
        FUN_18006f0c0(&local_520,&local_468,*local_520,local_520);
        operator_delete(local_520);
        piVar22 = local_5a8;
        if (iVar10 == 0) {
          local_300 = 0xf;
          local_308 = 0;
          local_318 = 0;
          FUN_180006300(&local_318,&DAT_18021cf35,0);
          local_5f8 = (longlong **)CONCAT44(local_5f8._4_4_,2);
          FUN_18006aa60(param_1,&local_318,local_480,param_1 + 0x95);
          if (0xf < local_300) {
            operator_delete((void *)CONCAT71(uStack_317,local_318));
          }
          local_2c0 = 0xf;
          local_2c8 = 0;
          local_2d8 = 0;
          FUN_180006300(&local_2d8,&DAT_18021cf35,0);
          FUN_18006b930(param_1,&local_2d8,param_1 + 0x95);
          piVar22 = local_5a8;
          if (0xf < local_2c0) {
            operator_delete((void *)CONCAT71(uStack_2d7,local_2d8));
            piVar22 = local_5a8;
          }
        }
      }
    }
    if ((local_568 != (HANDLE)0x0) && (BVar11 = CloseHandle(local_568), BVar11 == 0)) {
      GetLastError();
    }
    if ((local_570 != (HANDLE)0x0) && (BVar11 = CloseHandle(local_570), BVar11 == 0)) {
      GetLastError();
    }
    if (piVar22 != (int *)0x0) {
      operator_delete__(piVar22);
    }
  }
  plVar26 = param_1 + 0x96;
  FUN_18006e690(plVar26,*(undefined8 *)(*plVar26 + 8));
  *(longlong *)(*plVar26 + 8) = *plVar26;
  *(longlong *)*plVar26 = *plVar26;
  *(longlong *)(*plVar26 + 0x10) = *plVar26;
  param_1[0x97] = 0;
  cVar9 = FUN_18001dbc0(2);
  if (cVar9 != '\0') {
    uVar14 = FUN_18008f870(local_238,iVar10);
    ppvVar23 = (HANDLE *)FUN_180006450(uVar14);
    uVar14 = FUN_18001db50();
    local_5f8 = (longlong **)CONCAT44(local_5f8._4_4_,0x1945);
    local_5f0 = ppvVar23;
    FUN_180015b40(uVar14,2,
                  "[%s@%d] [Import Procedure][Async End] Loading procedure data finished, error code=%s"
                  ,"CControlDelegate::AsyncImportProcedureDataFromFile");
    FUN_1800062c0(local_238);
  }
  uVar32 = FUN_1800da600(param_1[0x91]);
  FUN_180064f50(uVar32,iVar10);
  *(undefined1 *)(param_1 + 0x94) = 0;
  FUN_18006e390(param_1 + 0xa0);
  local_468 = local_398;
  local_528 = param_1;
  uVar14 = FUN_1800712b0(local_1e8);
  uVar14 = FUN_180071320(local_398,uVar14);
  uVar24 = FUN_18008e730();
  FUN_18015aed0(uVar24,uVar14,1);
  FUN_180045b00(local_1e8);
  FUN_18003eec0(local_338);
  FUN_18001ede0(&local_510);
  return iVar10;
code_r0x00018006225e:
  for (plVar2 = (longlong *)*local_540; plVar2 != plVar29; plVar2 = (longlong *)*plVar2) {
    uVar34 = *(undefined4 *)(plVar2[2] + 0x2c);
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_180119ec0(&DAT_1802b2890,uVar34,&local_510,1);
    uVar34 = local_4ec;
  }
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180119ec0(&DAT_1802b2890,uVar34,&local_510,3);
  puVar15 = local_560;
  FUN_180071e70(&local_5b8,plVar18,*local_560,local_560);
  puVar16 = local_550;
  FUN_180071e70(&local_580,plVar19,*local_550,local_550);
  FUN_18001f1b0(&local_590,local_590,*plVar29,plVar29);
  plVar18 = (longlong *)*plVar29;
  *plVar29 = (longlong)plVar29;
  plVar29[1] = (longlong)plVar29;
  local_538 = 0;
  if (plVar18 != plVar29) {
    do {
      plVar19 = (longlong *)*plVar18;
      plVar2 = (longlong *)plVar18[3];
      if (plVar2 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar2 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        plVar29 = local_540;
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar2)(plVar2);
          LOCK();
          piVar22 = (int *)((longlong)plVar2 + 0xc);
          *piVar22 = *piVar22 + -1;
          UNLOCK();
          plVar29 = local_540;
          if (*piVar22 == 0) {
            (**(code **)(*plVar2 + 8))(plVar2);
            plVar29 = local_540;
          }
        }
      }
      operator_delete(plVar18);
      param_2 = local_4f8;
      puVar16 = local_550;
      plVar18 = plVar19;
      puVar15 = local_560;
    } while (plVar19 != plVar29);
  }
  operator_delete(plVar29);
  puVar30 = (undefined8 *)*puVar16;
  *puVar16 = puVar16;
  puVar16[1] = puVar16;
  local_548 = 0;
  if (puVar30 != puVar16) {
    do {
      puVar3 = (undefined8 *)*puVar30;
      plVar18 = (longlong *)puVar30[3];
      if (plVar18 != (longlong *)0x0) {
        LOCK();
        plVar19 = plVar18 + 1;
        *(int *)plVar19 = (int)*plVar19 + -1;
        UNLOCK();
        puVar16 = local_550;
        if ((int)*plVar19 == 0) {
          (**(code **)*plVar18)(plVar18);
          LOCK();
          piVar22 = (int *)((longlong)plVar18 + 0xc);
          *piVar22 = *piVar22 + -1;
          UNLOCK();
          puVar16 = local_550;
          if (*piVar22 == 0) {
            (**(code **)(*plVar18 + 8))(plVar18);
            puVar16 = local_550;
          }
        }
      }
      operator_delete(puVar30);
      param_2 = local_4f8;
      puVar30 = puVar3;
      puVar15 = local_560;
    } while (puVar3 != puVar16);
  }
  operator_delete(puVar16);
  puVar16 = (undefined8 *)*puVar15;
  *puVar15 = puVar15;
  puVar15[1] = puVar15;
  local_558 = 0;
  if (puVar16 != puVar15) {
    do {
      puVar30 = (undefined8 *)*puVar16;
      plVar18 = (longlong *)puVar16[3];
      if (plVar18 != (longlong *)0x0) {
        LOCK();
        plVar19 = plVar18 + 1;
        *(int *)plVar19 = (int)*plVar19 + -1;
        UNLOCK();
        puVar15 = local_560;
        if ((int)*plVar19 == 0) {
          (**(code **)*plVar18)(plVar18);
          LOCK();
          piVar22 = (int *)((longlong)plVar18 + 0xc);
          *piVar22 = *piVar22 + -1;
          UNLOCK();
          puVar15 = local_560;
          if (*piVar22 == 0) {
            (**(code **)(*plVar18 + 8))(plVar18);
            puVar15 = local_560;
          }
        }
      }
      operator_delete(puVar16);
      param_2 = local_4f8;
      puVar16 = puVar30;
    } while (puVar30 != puVar15);
  }
  operator_delete(puVar15);
  if (*(char *)((longlong)plVar26 + 0x19) == '\0') {
    plVar18 = (longlong *)plVar26[2];
    if (*(char *)((longlong)plVar18 + 0x19) == '\0') {
      cVar9 = *(char *)(*plVar18 + 0x19);
      plVar26 = plVar18;
      plVar18 = (longlong *)*plVar18;
      while (cVar9 == '\0') {
        cVar9 = *(char *)(*plVar18 + 0x19);
        plVar26 = plVar18;
        plVar18 = (longlong *)*plVar18;
      }
    }
    else {
      cVar9 = *(char *)(plVar26[1] + 0x19);
      plVar19 = (longlong *)plVar26[1];
      plVar18 = plVar26;
      while ((plVar26 = plVar19, cVar9 == '\0' && (plVar18 == (longlong *)plVar26[2]))) {
        cVar9 = *(char *)(plVar26[1] + 0x19);
        plVar19 = (longlong *)plVar26[1];
        plVar18 = plVar26;
      }
    }
  }
  plVar18 = local_5b8;
  plVar19 = local_580;
  puVar15 = local_510;
  if (plVar26 == param_2) goto LAB_1800626db;
  goto LAB_180062170;
}

