
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_180047a20(undefined8 *param_1,undefined8 **param_2)

{
  int *piVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  longlong lVar4;
  ulonglong uVar5;
  undefined1 auVar6 [16];
  double dVar7;
  double dVar8;
  bool bVar9;
  ulonglong uVar10;
  ulonglong uVar11;
  char cVar12;
  int iVar13;
  BOOL BVar14;
  DWORD DVar15;
  int iVar16;
  int iVar17;
  undefined8 uVar18;
  undefined8 *puVar19;
  wchar_t *_Name;
  HANDLE pvVar20;
  longlong *plVar21;
  longlong *plVar22;
  __uint64 _Var23;
  longlong *plVar24;
  longlong *plVar25;
  longlong lVar26;
  HANDLE *ppvVar27;
  undefined8 uVar28;
  uint uVar29;
  undefined1 *_Buf1;
  undefined8 *puVar31;
  ulonglong _Size;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined4 extraout_XMM0_Da_02;
  undefined4 extraout_XMM0_Da_03;
  undefined4 extraout_XMM0_Da_04;
  undefined4 extraout_XMM0_Da_05;
  undefined4 extraout_XMM0_Da_06;
  undefined4 extraout_XMM0_Da_07;
  undefined4 extraout_XMM0_Da_08;
  undefined4 extraout_XMM0_Da_09;
  undefined4 uVar32;
  undefined1 auStack_6a8 [32];
  undefined8 **local_688;
  HANDLE *local_680;
  HANDLE *local_678;
  undefined4 **local_670;
  int *local_668;
  int *local_660;
  int *local_658;
  int local_648;
  undefined8 *local_640;
  undefined4 local_638;
  int local_634 [3];
  undefined8 *local_628;
  longlong local_620;
  longlong *local_618;
  longlong local_610;
  longlong *local_608;
  undefined8 local_600;
  longlong *local_5f8;
  longlong local_5f0;
  HANDLE local_5e8;
  longlong *local_5e0;
  HANDLE local_5d8;
  longlong *local_5d0;
  undefined8 *local_5c8;
  undefined8 local_5c0;
  undefined8 *local_5b8;
  undefined8 *local_5b0;
  undefined8 local_5a8;
  undefined8 local_5a0;
  undefined8 local_598;
  undefined8 *local_590;
  undefined8 local_588;
  undefined4 local_580;
  int local_57c [3];
  longlong *local_570;
  undefined4 local_568;
  undefined4 local_564;
  undefined4 local_560 [2];
  undefined8 local_558;
  undefined8 local_550;
  undefined8 *local_548;
  undefined4 *local_540;
  undefined8 *local_538;
  undefined4 *local_530;
  longlong local_528;
  undefined4 *local_520;
  longlong local_518;
  LARGE_INTEGER local_510;
  undefined8 *local_508;
  undefined8 *local_500;
  LARGE_INTEGER local_4f8;
  longlong local_4f0;
  longlong *local_4e8;
  undefined2 local_4e0 [8];
  undefined8 local_4d0;
  undefined8 local_4c8;
  undefined8 local_4c0;
  longlong local_4b8 [3];
  undefined8 local_4a0;
  undefined8 local_498 [3];
  undefined8 local_480;
  undefined8 local_478 [3];
  undefined8 local_460;
  undefined1 local_458 [16];
  undefined1 local_448 [16];
  undefined1 local_438 [32];
  undefined1 local_418 [16];
  undefined1 local_408 [16];
  longlong local_3f8 [4];
  undefined1 local_3d8 [16];
  longlong local_3c8 [4];
  undefined8 local_3a8 [4];
  undefined1 local_388;
  undefined7 uStack_387;
  ulonglong local_378;
  ulonglong local_370;
  undefined8 *local_368 [4];
  undefined1 local_348;
  undefined7 uStack_347;
  undefined8 local_338;
  ulonglong local_330;
  undefined1 local_328;
  undefined7 uStack_327;
  undefined8 local_318;
  ulonglong local_310;
  undefined2 local_308;
  undefined6 uStack_306;
  undefined8 local_2f8;
  ulonglong local_2f0;
  undefined1 local_2e8 [16];
  undefined8 local_2d8;
  undefined8 local_2d0;
  undefined2 local_2c8;
  undefined6 uStack_2c6;
  undefined8 local_2b8;
  ulonglong local_2b0;
  void *local_2a8 [3];
  ulonglong local_290;
  undefined1 local_288 [32];
  void *local_268 [3];
  ulonglong local_250;
  undefined1 local_248 [32];
  undefined1 local_228 [32];
  _stat64i32 local_208;
  undefined1 local_1d8 [48];
  undefined1 local_1a8 [8];
  undefined1 local_1a0 [104];
  undefined1 local_138 [8];
  undefined1 local_130 [104];
  undefined1 local_c8 [8];
  undefined1 local_c0 [104];
  ulonglong local_58;
  longlong *plVar30;
  
  local_4c0 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_6a8;
  local_640 = param_1;
  local_5b8 = param_1;
  cVar12 = FUN_18001dbc0(2);
  if (cVar12 != '\0') {
    uVar18 = FUN_18001db50();
    local_688 = (undefined8 **)CONCAT44(local_688._4_4_,0x76f);
    FUN_180015b40(uVar18,2,"[%s@%d] [Load Solution][Async Begin]",
                  "CControlDelegate::AsyncLoadSolutionFromFile");
  }
  *(undefined1 *)(param_1 + 4) = 1;
  plVar30 = (longlong *)0x0;
  *(undefined4 *)(param_1 + 0xc) = 0;
  local_5e0 = (longlong *)0x0;
  uVar18 = FUN_18008f4e0(&local_2c8);
  FUN_18003e9c0(local_368,uVar18,L"/LoadSolutionFile");
  if (7 < local_2b0) {
    operator_delete((void *)CONCAT62(uStack_2c6,local_2c8));
  }
  local_2b0 = 7;
  local_2b8 = 0;
  local_2c8 = 0;
  FUN_18004de50(param_1,local_368);
  local_558 = 0;
  local_550 = 0;
  local_558 = FUN_180079120(&local_558);
  local_5a0 = 0;
  local_598 = 0;
  local_5a0 = FUN_180079120(&local_5a0);
  local_4c8 = 7;
  local_4d0 = 0;
  local_4e0[0] = 0;
  FUN_18003efa0(local_4e0,param_2,0,0xffffffffffffffff);
  puVar19 = (undefined8 *)FUN_1800dabb0(local_268,local_4e0,1);
  if (0xf < (ulonglong)puVar19[3]) {
    puVar19 = (undefined8 *)*puVar19;
  }
  _Name = (wchar_t *)FUN_1800daac0(&local_308,puVar19,DAT_1802a66c4 == 1);
  if (7 < *(ulonglong *)(_Name + 0xc)) {
    _Name = *(wchar_t **)_Name;
  }
  iVar13 = _wstat64i32(_Name,&local_208);
  uVar32 = extraout_XMM0_Da;
  if (7 < local_2f0) {
    operator_delete((void *)CONCAT62(uStack_306,local_308));
    uVar32 = extraout_XMM0_Da_00;
  }
  local_2f0 = 7;
  local_2f8 = 0;
  local_308 = 0;
  if ((iVar13 == 0) && ((local_208.st_mode & 0x4000) != 0)) {
    bVar9 = true;
  }
  else {
    bVar9 = false;
  }
  if (0xf < local_250) {
    operator_delete(local_268[0]);
    uVar32 = extraout_XMM0_Da_01;
  }
  if (bVar9) {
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
    lVar4 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar4 == 0) {
      if (plVar25 != (longlong *)0x0) {
        LOCK();
        plVar22 = plVar25 + 1;
        *(int *)plVar22 = (int)*plVar22 + -1;
        UNLOCK();
        if ((int)*plVar22 == 0) {
          (**(code **)*plVar25)(plVar25);
          LOCK();
          piVar1 = (int *)((longlong)plVar25 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar25 + 8))(plVar25);
          }
        }
      }
    }
    else {
      iVar13 = *(int *)(lVar4 + 0x40);
      if (plVar25 != (longlong *)0x0) {
        LOCK();
        plVar22 = plVar25 + 1;
        *(int *)plVar22 = (int)*plVar22 + -1;
        UNLOCK();
        if ((int)*plVar22 == 0) {
          (**(code **)*plVar25)(plVar25);
          LOCK();
          piVar1 = (int *)((longlong)plVar25 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar25 + 8))(plVar25);
          }
        }
      }
      if (iVar13 < 3) {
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
        local_680 = (HANDLE *)FUN_18003ee00(param_2);
        local_688 = (undefined8 **)CONCAT44(local_688._4_4_,0x784);
        FUN_180015b40(&DAT_1802b2230,2,
                      "[%s@%d] [Load Solution]Load from directory, read file directly from: %s",
                      "CControlDelegate::AsyncLoadSolutionFromFile");
      }
    }
    if (local_368 != param_2) {
      FUN_18003efa0(local_368,param_2,0,0xffffffffffffffff);
    }
  }
  else {
    cVar12 = FUN_1800580f0(uVar32,param_2);
    if (cVar12 == '\0') {
      iVar13 = FUN_180053930(param_1,param_2,0);
    }
    else {
      iVar13 = FUN_18004dcc0(extraout_XMM0_Da_02,local_368,param_2);
    }
    local_648 = iVar13;
    if (iVar13 != 0) goto LAB_18004909f;
  }
  BVar14 = QueryPerformanceFrequency(&local_510);
  dVar8 = 0.0;
  if ((BVar14 != 0) && (BVar14 = QueryPerformanceCounter(&local_4f8), dVar8 = 0.0, BVar14 != 0)) {
    dVar8 = ((double)local_4f8.QuadPart / (double)local_510.QuadPart) * DAT_18023a738;
  }
  pvVar20 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
  local_5e8 = pvVar20;
  local_5d8 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
  if ((pvVar20 == (HANDLE)0x0) || (local_5d8 == (HANDLE)0x0)) {
    iVar13 = -0x1ffffffe;
    local_648 = -0x1ffffffe;
    cVar12 = FUN_18001dbc0(4);
    if (cVar12 != '\0') {
      DVar15 = GetLastError();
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
      local_680 = (HANDLE *)CONCAT44(local_680._4_4_,DVar15);
      local_688 = (undefined8 **)CONCAT44(local_688._4_4_,0x79d);
      FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] [Load Solution]Create event failed, sys error code=%d"
                    ,"CControlDelegate::AsyncLoadSolutionFromFile");
    }
  }
  else {
    local_600 = 0;
    local_608 = (longlong *)FUN_18001f150(extraout_XMM0_Da_03,0,0);
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    iVar13 = FUN_180115740(&DAT_1802b2890,&local_608);
    local_648 = iVar13;
    if (iVar13 == 0) {
      local_5f0 = 0;
      plVar21 = (longlong *)FUN_18001f150(extraout_XMM0_Da_04,0,0);
      local_610 = 0;
      local_5f8 = plVar21;
      plVar22 = (longlong *)FUN_18001f150(extraout_XMM0_Da_05,0,0);
      local_620 = 0;
      local_618 = plVar22;
      local_628 = (undefined8 *)FUN_18001f150(extraout_XMM0_Da_06,0,0);
      plVar25 = (longlong *)*local_608;
      plVar24 = local_608;
      if (plVar25 != local_608) {
LAB_180048040:
        DVar15 = WaitForSingleObject((HANDLE)*param_1,0);
        if (((DVar15 & 0xffffff7f) != 0) &&
           ((DVar15 == 0x102 || (DVar15 = GetLastError(), DVar15 != 0)))) {
          if (*(int *)(plVar25[2] + 0x50) == 100000) goto LAB_1800482b1;
          local_568 = *(undefined4 *)(plVar25[2] + 0x50);
          local_688._0_1_ = DAT_1802b2205;
          FUN_180071bb0(&local_558,local_448,0,&local_568);
          local_580 = *(undefined4 *)(plVar25[2] + 0x50);
          local_688 = (undefined8 **)CONCAT71(local_688._1_7_,DAT_1802b2205);
          uVar32 = FUN_180071bb0(&local_5a0,local_458,0,&local_580);
          local_588 = 0;
          local_590 = (undefined8 *)FUN_18001f150(uVar32,0,0);
          local_5a8 = 0;
          local_5b0 = (undefined8 *)FUN_18001f150(extraout_XMM0_Da_07,0,0);
          local_5c0 = 0;
          local_5c8 = (undefined8 *)FUN_18001f150(extraout_XMM0_Da_08,0,0);
          uVar32 = *(undefined4 *)(plVar25[2] + 0x50);
          if ((DAT_1802b2888 & 1) == 0) {
            DAT_1802b2888 = DAT_1802b2888 | 1;
            FUN_180108350();
            atexit(thunk_FUN_180108610);
          }
          local_688 = &local_5c8;
          local_648 = FUN_180115850(&DAT_1802b2890,uVar32,&local_590,&local_5b0);
          if (local_648 == 0) {
            FUN_180071e70(&local_5f8,plVar21,*local_590);
            FUN_180071e70(&local_618,plVar22,*local_5b0);
            puVar31 = local_5c8;
            FUN_18001f1b0(&local_628,*local_628,*local_5c8,local_5c8);
            puVar19 = (undefined8 *)*puVar31;
            *puVar31 = puVar31;
            puVar31[1] = puVar31;
            local_5c0 = 0;
            if (puVar19 != puVar31) {
              do {
                puVar2 = (undefined8 *)*puVar19;
                plVar22 = (longlong *)puVar19[3];
                if (plVar22 != (longlong *)0x0) {
                  LOCK();
                  plVar21 = plVar22 + 1;
                  *(int *)plVar21 = (int)*plVar21 + -1;
                  UNLOCK();
                  puVar31 = local_5c8;
                  if ((int)*plVar21 == 0) {
                    (**(code **)*plVar22)(plVar22);
                    LOCK();
                    piVar1 = (int *)((longlong)plVar22 + 0xc);
                    *piVar1 = *piVar1 + -1;
                    UNLOCK();
                    puVar31 = local_5c8;
                    if (*piVar1 == 0) {
                      (**(code **)(*plVar22 + 8))(plVar22);
                      puVar31 = local_5c8;
                    }
                  }
                }
                operator_delete(puVar19);
                plVar24 = local_608;
                puVar19 = puVar2;
              } while (puVar2 != puVar31);
            }
            operator_delete(puVar31);
            FUN_18001ee90(&local_5b0);
            operator_delete(local_5b0);
            FUN_18001ee90(&local_590);
            operator_delete(local_590);
            plVar22 = local_618;
            plVar21 = local_5f8;
            param_1 = local_640;
            goto LAB_1800482b1;
          }
          cVar12 = FUN_18001dbc0(4);
          if (cVar12 != '\0') {
            uVar32 = *(undefined4 *)(plVar25[2] + 0x50);
            uVar18 = FUN_18001db50();
            local_680 = (HANDLE *)CONCAT44(local_680._4_4_,uVar32);
            local_688 = (undefined8 **)CONCAT44(local_688._4_4_,0x7c5);
            FUN_180015b40(uVar18,4,
                          "[%s@%d] [Load Solution]Error occured get module list from procedure, procedureId=%d"
                          ,"CControlDelegate::AsyncLoadSolutionFromFile");
          }
          puVar19 = (undefined8 *)*local_5c8;
          *local_5c8 = local_5c8;
          local_5c8[1] = local_5c8;
          puVar31 = local_5c8;
          if (puVar19 != local_5c8) {
            do {
              puVar2 = (undefined8 *)*puVar19;
              plVar25 = (longlong *)puVar19[3];
              if (plVar25 != (longlong *)0x0) {
                LOCK();
                plVar22 = plVar25 + 1;
                *(int *)plVar22 = (int)*plVar22 + -1;
                UNLOCK();
                puVar31 = local_5c8;
                if ((int)*plVar22 == 0) {
                  (**(code **)*plVar25)(plVar25);
                  LOCK();
                  piVar1 = (int *)((longlong)plVar25 + 0xc);
                  *piVar1 = *piVar1 + -1;
                  UNLOCK();
                  puVar31 = local_5c8;
                  if (*piVar1 == 0) {
                    (**(code **)(*plVar25 + 8))(plVar25);
                    puVar31 = local_5c8;
                  }
                }
              }
              operator_delete(puVar19);
              puVar19 = puVar2;
            } while (puVar2 != puVar31);
          }
          operator_delete(puVar31);
          puVar19 = (undefined8 *)*local_5b0;
          *local_5b0 = local_5b0;
          local_5b0[1] = local_5b0;
          puVar31 = local_5b0;
          if (puVar19 != local_5b0) {
            do {
              puVar2 = (undefined8 *)*puVar19;
              plVar25 = (longlong *)puVar19[3];
              if (plVar25 != (longlong *)0x0) {
                LOCK();
                plVar22 = plVar25 + 1;
                *(int *)plVar22 = (int)*plVar22 + -1;
                UNLOCK();
                puVar31 = local_5b0;
                if ((int)*plVar22 == 0) {
                  (**(code **)*plVar25)(plVar25);
                  LOCK();
                  piVar1 = (int *)((longlong)plVar25 + 0xc);
                  *piVar1 = *piVar1 + -1;
                  UNLOCK();
                  puVar31 = local_5b0;
                  if (*piVar1 == 0) {
                    (**(code **)(*plVar25 + 8))(plVar25);
                    puVar31 = local_5b0;
                  }
                }
              }
              operator_delete(puVar19);
              puVar19 = puVar2;
            } while (puVar2 != puVar31);
          }
          operator_delete(puVar31);
          puVar19 = (undefined8 *)*local_590;
          *local_590 = local_590;
          local_590[1] = local_590;
          puVar31 = local_590;
          if (puVar19 != local_590) {
            do {
              puVar2 = (undefined8 *)*puVar19;
              plVar25 = (longlong *)puVar19[3];
              if (plVar25 != (longlong *)0x0) {
                LOCK();
                plVar22 = plVar25 + 1;
                *(int *)plVar22 = (int)*plVar22 + -1;
                UNLOCK();
                puVar31 = local_590;
                if ((int)*plVar22 == 0) {
                  (**(code **)*plVar25)(plVar25);
                  LOCK();
                  piVar1 = (int *)((longlong)plVar25 + 0xc);
                  *piVar1 = *piVar1 + -1;
                  UNLOCK();
                  puVar31 = local_590;
                  if (*piVar1 == 0) {
                    (**(code **)(*plVar25 + 8))(plVar25);
                    puVar31 = local_590;
                  }
                }
              }
              operator_delete(puVar19);
              puVar19 = puVar2;
            } while (puVar2 != puVar31);
          }
          operator_delete(puVar31);
        }
        goto LAB_18004843b;
      }
LAB_180048ef9:
      cVar12 = FUN_18001dbc0(4);
      if (cVar12 != '\0') {
        uVar18 = FUN_18001db50();
        local_688 = (undefined8 **)CONCAT44(local_688._4_4_,2000);
        FUN_180015b40(uVar18,4,"[%s@%d] [Load Solution]Module node list is empty",
                      "CControlDelegate::AsyncLoadSolutionFromFile");
      }
      FUN_18001ee90(&local_628);
      operator_delete(local_628);
      FUN_18001ee90(&local_618);
      operator_delete(local_618);
      FUN_18001ee90(&local_5f8);
      operator_delete(local_5f8);
      FUN_18001ee90(&local_608);
      operator_delete(local_608);
      iVar13 = local_648;
    }
    else {
      cVar12 = FUN_18001dbc0(4);
      if (cVar12 != '\0') {
        uVar18 = FUN_18001db50();
        local_688 = (undefined8 **)CONCAT44(local_688._4_4_,0x7a6);
        FUN_180015b40(uVar18,4,"[%s@%d] [Load Solution]Get procedure list failed",
                      "CControlDelegate::AsyncLoadSolutionFromFile");
      }
      plVar25 = (longlong *)*local_608;
      *local_608 = (longlong)local_608;
      local_608[1] = (longlong)local_608;
      plVar22 = local_608;
      if (plVar25 != local_608) {
        do {
          plVar21 = (longlong *)*plVar25;
          plVar24 = (longlong *)plVar25[3];
          if (plVar24 != (longlong *)0x0) {
            LOCK();
            plVar3 = plVar24 + 1;
            *(int *)plVar3 = (int)*plVar3 + -1;
            UNLOCK();
            plVar22 = local_608;
            if ((int)*plVar3 == 0) {
              (**(code **)*plVar24)(plVar24);
              LOCK();
              piVar1 = (int *)((longlong)plVar24 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              plVar22 = local_608;
              if (*piVar1 == 0) {
                (**(code **)(*plVar24 + 8))(plVar24);
                plVar22 = local_608;
              }
            }
          }
          operator_delete(plVar25);
          plVar25 = plVar21;
          param_1 = local_640;
        } while (plVar21 != plVar22);
      }
      operator_delete(plVar22);
    }
  }
LAB_180049051:
  if ((local_5e8 != (HANDLE)0x0) && (BVar14 = CloseHandle(local_5e8), BVar14 == 0)) {
    GetLastError();
  }
  if ((local_5d8 != (HANDLE)0x0) && (BVar14 = CloseHandle(local_5d8), BVar14 == 0)) {
    GetLastError();
  }
  if (plVar30 != (longlong *)0x0) {
    operator_delete__(plVar30);
  }
LAB_18004909f:
  iVar17 = local_648;
  if ((2 < DAT_1802a66bc) && (iVar13 == 0)) {
    local_310 = 0xf;
    local_318 = 0;
    local_328 = 0;
    uVar32 = FUN_180006300(&local_328,&DAT_18021cf35,0);
    iVar17 = FUN_18005feb0(uVar32,&local_328,param_1 + 0xc);
    if (0xf < local_310) {
      operator_delete((void *)CONCAT71(uStack_327,local_328));
    }
    if (iVar17 == 0) {
      local_2d8 = 0;
      local_2d0 = 0xf;
      FUN_1800065a0(local_2e8,0);
      FUN_180006430(local_2e8,&DAT_18021cf35);
      local_688 = (undefined8 **)0x0;
      iVar17 = FUN_180060cb0(param_1,local_2e8,param_1 + 0xc);
      FUN_1800062c0(local_2e8);
      if (iVar17 == 0) {
        FUN_180006280(local_248,&DAT_18021cf35);
        local_688 = (undefined8 **)((ulonglong)local_688 & 0xffffffff00000000);
        FUN_18006aa60(param_1,local_248,&local_558,param_1 + 0xc);
        FUN_1800062c0(local_248);
        FUN_180006280(local_288,&DAT_18021cf35);
        FUN_18006b930(param_1,local_288,param_1 + 0xc);
        FUN_1800062c0(local_288);
      }
    }
  }
  FUN_18006e150(param_1 + 0xd);
  FUN_180069330(param_1);
  (**(code **)(param_1[0xa2] + 0x30))();
  cVar12 = FUN_18001dbc0(2);
  if (cVar12 != '\0') {
    uVar18 = FUN_18008f870(local_228,iVar17);
    ppvVar27 = (HANDLE *)FUN_180006450(uVar18);
    uVar18 = FUN_18001db50();
    local_688 = (undefined8 **)CONCAT44(local_688._4_4_,0x852);
    local_680 = ppvVar27;
    FUN_180015b40(uVar18,2,
                  "[%s@%d] [Load Solution][Async End] Loading solution data finished, error code=%s"
                  ,"CControlDelegate::AsyncLoadSolutionFromFile");
    FUN_1800062c0(local_228);
  }
  uVar32 = FUN_1800da600(param_1[1]);
  *(undefined1 *)(param_1 + 4) = 0;
  FUN_18004efe0(uVar32,iVar17);
  local_570 = (longlong *)local_438;
  local_548 = param_1;
  uVar18 = FUN_1800712b0(local_1d8);
  uVar18 = FUN_180071320(local_438,uVar18);
  uVar28 = FUN_18008e730();
  FUN_18015aed0(uVar28,uVar18,1);
  FUN_180045b00(local_1d8);
  FUN_180061590(&local_5a0);
  FUN_180061590(&local_558);
  FUN_18003eec0(local_368);
  return iVar17;
LAB_1800482b1:
  plVar25 = (longlong *)*plVar25;
  if (plVar25 == plVar24) goto LAB_18004843b;
  goto LAB_180048040;
LAB_18004843b:
  if (((local_5f0 == 0) && (local_610 == 0)) && (param_1 = local_640, local_620 == 0))
  goto LAB_180048ef9;
  LOCK();
  local_638 = 0;
  UNLOCK();
  iVar13 = (int)local_5f0 + (int)local_610 + (int)local_620;
  auVar6._8_8_ = 0;
  auVar6._0_8_ = (longlong)iVar13;
  _Var23 = SUB168(ZEXT816(4) * auVar6,0);
  if (SUB168(ZEXT816(4) * auVar6,8) != 0) {
    _Var23 = 0xffffffffffffffff;
  }
  local_634[0] = iVar13;
  local_5e0 = operator_new(_Var23);
  local_5d0 = local_5e0;
  memset(local_5e0,0,(longlong)iVar13 * 4);
  cVar12 = FUN_18001dbc0(2);
  if (cVar12 != '\0') {
    uVar18 = FUN_18001db50();
    local_688 = (undefined8 **)CONCAT44(local_688._4_4_,0x7e4);
    FUN_180015b40(uVar18,2,"[%s@%d] [Load Solution] Load module data",
                  "CControlDelegate::AsyncLoadSolutionFromFile");
  }
  plVar22 = local_5f8;
  plVar25 = (longlong *)*local_5f8;
  plVar21 = plVar30;
  if (plVar25 != local_5f8) {
    local_5b8 = local_3a8;
    local_57c[0] = 0;
    local_530 = &local_638;
    local_508 = local_640;
    local_5e0 = local_4b8;
    do {
      local_560[0] = *(undefined4 *)(plVar25[2] + 0x2c);
      local_688 = (undefined8 **)CONCAT71(local_688._1_7_,DAT_1802b2205);
      FUN_180071bb0(&local_5a0,local_418,0,local_560);
      local_660 = (int *)((longlong)local_5d0 + (longlong)(int)plVar21 * 4);
      plVar21 = (longlong *)(ulonglong)((int)plVar21 + 1);
      local_658 = local_57c;
      local_668 = local_634;
      local_670 = &local_530;
      local_678 = &local_5d8;
      local_680 = &local_5e8;
      local_688 = local_368;
      uVar18 = FUN_180070e00(local_1a8);
      plVar24 = (longlong *)FUN_180070f00(local_3a8,uVar18);
      local_570 = plVar24;
      if ((DAT_1802b3980 & 1) == 0) {
        DAT_1802b3980 = DAT_1802b3980 | 1;
        FUN_18015adb0();
        atexit(FUN_180202e30);
      }
      local_4a0 = 0;
      FUN_1800f3f70(local_4b8,plVar24);
      FUN_1800fbd60(&DAT_1802b3a10,local_4b8);
      plVar3 = (longlong *)plVar24[3];
      if (plVar3 != (longlong *)0x0) {
        (**(code **)(*plVar3 + 0x20))(plVar3,plVar3 != plVar24);
        plVar24[3] = 0;
      }
      plVar3 = (longlong *)plVar24[3];
      if (plVar3 != (longlong *)0x0) {
        (**(code **)(*plVar3 + 0x20))(plVar3,plVar3 != plVar24);
        plVar24[3] = 0;
      }
      FUN_180049380(local_1a0);
      plVar25 = (longlong *)*plVar25;
    } while (plVar25 != plVar22);
  }
  plVar22 = local_618;
  plVar25 = (longlong *)*local_618;
  if (plVar25 != local_618) {
    local_570 = local_3c8;
    local_57c[1] = 0;
    local_520 = &local_638;
    local_500 = local_640;
    local_5b8 = local_478;
    do {
      local_57c[2] = *(undefined4 *)(plVar25[2] + 0x2c);
      local_688 = (undefined8 **)CONCAT71(local_688._1_7_,DAT_1802b2205);
      FUN_180071bb0(&local_5a0,local_3d8,0,local_57c + 2);
      local_660 = (int *)((longlong)local_5d0 + (longlong)(int)plVar21 * 4);
      plVar21 = (longlong *)(ulonglong)((int)plVar21 + 1);
      local_658 = local_57c + 1;
      local_668 = local_634;
      local_670 = &local_520;
      local_678 = &local_5d8;
      local_680 = &local_5e8;
      local_688 = local_368;
      uVar18 = FUN_180070f90(local_138);
      plVar24 = (longlong *)FUN_180071090(local_3c8,uVar18);
      local_5e0 = plVar24;
      if ((DAT_1802b3980 & 1) == 0) {
        DAT_1802b3980 = DAT_1802b3980 | 1;
        FUN_18015adb0();
        atexit(FUN_180202e30);
      }
      local_460 = 0;
      FUN_1800f3f70(local_478,plVar24);
      FUN_1800fbd60(&DAT_1802b3a10,local_478);
      plVar3 = (longlong *)plVar24[3];
      if (plVar3 != (longlong *)0x0) {
        (**(code **)(*plVar3 + 0x20))(plVar3,plVar3 != plVar24);
        plVar24[3] = 0;
      }
      plVar3 = (longlong *)plVar24[3];
      if (plVar3 != (longlong *)0x0) {
        (**(code **)(*plVar3 + 0x20))(plVar3,plVar3 != plVar24);
        plVar24[3] = 0;
      }
      FUN_180049380(local_130);
      plVar25 = (longlong *)*plVar25;
    } while (plVar25 != plVar22);
  }
  puVar31 = local_628;
  puVar19 = (undefined8 *)*local_628;
  if (puVar19 != local_628) {
    local_570 = local_3f8;
    local_634[1] = 0;
    local_540 = &local_638;
    local_538 = local_640;
    local_5b8 = local_498;
    do {
      local_564 = *(undefined4 *)(puVar19[2] + 0x2c);
      local_688 = (undefined8 **)CONCAT71(local_688._1_7_,DAT_1802b2205);
      FUN_180071bb0(&local_5a0,local_408,0,&local_564);
      local_660 = (int *)((longlong)local_5d0 + (longlong)(int)plVar21 * 4);
      plVar21 = (longlong *)(ulonglong)((int)plVar21 + 1);
      local_658 = local_634 + 1;
      local_668 = local_634;
      local_670 = &local_540;
      local_678 = &local_5d8;
      local_680 = &local_5e8;
      local_688 = local_368;
      uVar18 = FUN_180071120(local_c8);
      plVar25 = (longlong *)FUN_180071220(local_3f8,uVar18);
      local_5e0 = plVar25;
      if ((DAT_1802b3980 & 1) == 0) {
        DAT_1802b3980 = DAT_1802b3980 | 1;
        FUN_18015adb0();
        atexit(FUN_180202e30);
      }
      local_480 = 0;
      FUN_1800f3f70(local_498,plVar25);
      FUN_1800fbd60(&DAT_1802b3a10,local_498);
      plVar22 = (longlong *)plVar25[3];
      if (plVar22 != (longlong *)0x0) {
        (**(code **)(*plVar22 + 0x20))(plVar22,plVar22 != plVar25);
        plVar25[3] = 0;
      }
      plVar22 = (longlong *)plVar25[3];
      if (plVar22 != (longlong *)0x0) {
        (**(code **)(*plVar22 + 0x20))(plVar22,plVar22 != plVar25);
        plVar25[3] = 0;
      }
      FUN_180049380(local_c0);
      puVar19 = (undefined8 *)*puVar19;
    } while (puVar19 != puVar31);
  }
  iVar17 = FUN_1800da550(local_5e8,0xffffffff);
  if ((iVar17 != 0) && (cVar12 = FUN_18001dbc0(4), cVar12 != '\0')) {
    ppvVar27 = (HANDLE *)FUN_18008f870(local_2a8,iVar17);
    if ((HANDLE)0xf < ppvVar27[3]) {
      ppvVar27 = *ppvVar27;
    }
    uVar18 = FUN_18001db50();
    local_688 = (undefined8 **)CONCAT44(local_688._4_4_,0x801);
    local_680 = ppvVar27;
    FUN_180015b40(uVar18,4,
                  "[%s@%d] [Load Solution] Wait for load threads to finish failed, error code=%s",
                  "CControlDelegate::AsyncLoadSolutionFromFile");
    if (0xf < local_290) {
      operator_delete(local_2a8[0]);
    }
  }
  iVar16 = FUN_1800da550(local_5d8,0);
  iVar17 = local_648;
  if ((iVar16 == 0) && (plVar25 = local_5d0, 0 < iVar13)) {
    do {
      iVar17 = (int)*plVar25;
      if ((int)*plVar25 != 0) break;
      uVar29 = (int)plVar30 + 1;
      plVar30 = (longlong *)(ulonglong)uVar29;
      plVar25 = (longlong *)((longlong)plVar25 + 4);
      iVar17 = local_648;
    } while ((int)uVar29 < iVar13);
  }
  local_648 = iVar17;
  param_1 = local_640;
  iVar13 = local_648;
  if (local_648 == 0) {
    local_370 = 0xf;
    local_378 = 0;
    local_388 = 0;
    FUN_180006300(&local_388,"GlobalVarData",0xd);
    puVar19 = local_640;
    lVar26 = FUN_1800202d0(local_640 + 0xd,&local_388);
    uVar11 = local_370;
    uVar10 = local_378;
    lVar4 = puVar19[0xd];
    if (lVar26 == lVar4) {
LAB_180048c09:
      local_518 = lVar4;
      plVar30 = &local_518;
    }
    else {
      puVar19 = (undefined8 *)(lVar26 + 0x20);
      uVar5 = *(ulonglong *)(lVar26 + 0x30);
      if (0xf < *(ulonglong *)(lVar26 + 0x38)) {
        puVar19 = (undefined8 *)*puVar19;
      }
      _Buf1 = &local_388;
      if (0xf < local_370) {
        _Buf1 = (undefined1 *)CONCAT71(uStack_387,local_388);
      }
      _Size = uVar5;
      if (local_378 < uVar5) {
        _Size = local_378;
      }
      if (_Size == 0) {
        uVar29 = 0;
      }
      else {
        uVar29 = memcmp(_Buf1,puVar19,_Size);
      }
      if (uVar29 == 0) {
        if (uVar10 < uVar5) {
          uVar29 = 0xffffffff;
        }
        else {
          uVar29 = (uint)(uVar10 != uVar5);
        }
      }
      if ((int)uVar29 < 0) goto LAB_180048c09;
      local_528 = lVar26;
      plVar30 = &local_528;
    }
    lVar4 = *plVar30;
    if (0xf < uVar11) {
      operator_delete((void *)CONCAT71(uStack_387,local_388));
    }
    param_1 = local_640;
    local_370 = 0xf;
    local_378 = 0;
    local_388 = 0;
    iVar13 = local_648;
    if (lVar4 != local_640[0xd]) {
      local_330 = 0xf;
      local_338 = 0;
      local_348 = 0;
      FUN_180006300(&local_348,"GlobalVariableModule",0x14);
      if ((DAT_1802b2888 & 1) == 0) {
        DAT_1802b2888 = DAT_1802b2888 | 1;
        FUN_180108350();
        atexit(thunk_FUN_180108610);
      }
      uVar32 = FUN_1801185c0(&DAT_1802b2890,&local_4f0,&local_348);
      if (0xf < local_330) {
        operator_delete((void *)CONCAT71(uStack_347,local_348));
        uVar32 = extraout_XMM0_Da_09;
      }
      local_330 = 0xf;
      local_338 = 0;
      local_348 = 0;
      if (local_4f0 == 0) {
        cVar12 = FUN_18001dbc0(2);
        if (cVar12 != '\0') {
          uVar18 = FUN_18001db50();
          local_688 = (undefined8 **)CONCAT44(local_688._4_4_,0x81f);
          FUN_180015b40(uVar18,2,"[%s@%d] [Load Solution] Global variable module does not exist",
                        "CControlDelegate::AsyncLoadSolutionFromFile");
        }
      }
      else {
        local_648 = FUN_18005d4c0(uVar32,*(undefined4 *)(local_4f0 + 0x2c),
                                  *(undefined8 *)(lVar4 + 0x40));
      }
      iVar13 = local_648;
      if (local_4e8 != (longlong *)0x0) {
        LOCK();
        plVar30 = local_4e8 + 1;
        *(int *)plVar30 = (int)*plVar30 + -1;
        UNLOCK();
        if ((int)*plVar30 == 0) {
          (**(code **)*local_4e8)(local_4e8);
          LOCK();
          piVar1 = (int *)((longlong)local_4e8 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_4e8 + 8))(local_4e8);
          }
        }
      }
    }
  }
  dVar7 = (double)FUN_18008f940();
  cVar12 = FUN_18001dbc0(2);
  if (cVar12 != '\0') {
    uVar18 = FUN_18001db50();
    local_688 = (undefined8 **)CONCAT44(local_688._4_4_,0x826);
    local_680 = (HANDLE *)(dVar7 - dVar8);
    FUN_180015b40(uVar18,2,"[%s@%d] [Load Solution] Loading solution data used %.3f ms",
                  "CControlDelegate::AsyncLoadSolutionFromFile");
  }
  FUN_18001ee90(&local_628);
  operator_delete(local_628);
  FUN_18001ee90(&local_618);
  operator_delete(local_618);
  FUN_18001ee90(&local_5f8);
  operator_delete(local_5f8);
  FUN_18001ee90(&local_608);
  operator_delete(local_608);
  plVar30 = local_5d0;
  goto LAB_180049051;
}

