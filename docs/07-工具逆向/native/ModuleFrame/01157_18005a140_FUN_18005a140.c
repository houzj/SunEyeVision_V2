
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x00018005afa3) */
/* WARNING: Removing unreachable block (ram,0x00018005afa8) */
/* WARNING: Removing unreachable block (ram,0x00018005afb0) */
/* WARNING: Removing unreachable block (ram,0x00018005afb9) */
/* WARNING: Removing unreachable block (ram,0x00018005afde) */
/* WARNING: Removing unreachable block (ram,0x00018005afe8) */
/* WARNING: Removing unreachable block (ram,0x00018005afee) */
/* WARNING: Removing unreachable block (ram,0x00018005affb) */
/* WARNING: Removing unreachable block (ram,0x00018005afc3) */
/* WARNING: Removing unreachable block (ram,0x00018005afd0) */
/* WARNING: Removing unreachable block (ram,0x00018005afdc) */
/* WARNING: Removing unreachable block (ram,0x00018005affe) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_18005a140(longlong *param_1,undefined4 param_2,undefined8 param_3)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  undefined1 auVar5 [16];
  double dVar6;
  double dVar7;
  bool bVar8;
  longlong *plVar9;
  char cVar10;
  BOOL BVar11;
  int iVar12;
  errno_t eVar13;
  int iVar14;
  DWORD DVar15;
  undefined8 uVar16;
  undefined8 *puVar17;
  wchar_t *pwVar18;
  undefined2 *puVar19;
  HANDLE pvVar20;
  longlong lVar21;
  __uint64 _Var22;
  longlong *plVar23;
  int *piVar24;
  int *piVar25;
  HANDLE *ppvVar26;
  undefined8 uVar27;
  undefined4 *puVar28;
  longlong *plVar29;
  uint uVar30;
  int iVar31;
  int *piVar32;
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
  undefined4 extraout_XMM0_Da_10;
  undefined4 extraout_XMM0_Da_11;
  undefined4 extraout_XMM0_Da_12;
  undefined4 uVar33;
  undefined1 auStack_7c8 [32];
  longlong **local_7a8;
  HANDLE *local_7a0;
  HANDLE *local_798;
  undefined4 **local_790;
  int *local_788;
  int *local_780;
  char *local_778;
  undefined4 *local_770;
  char local_768 [8];
  undefined4 local_760 [2];
  int local_758;
  undefined4 local_754;
  int local_750;
  longlong *local_748;
  longlong local_740;
  longlong *local_738;
  longlong local_730;
  longlong *local_728;
  longlong local_720;
  undefined4 local_718;
  undefined4 local_714;
  int *local_710;
  longlong *local_708;
  undefined8 local_700;
  longlong *local_6f8;
  longlong local_6f0;
  undefined8 local_6e8;
  HANDLE local_6e0;
  HANDLE local_6d8;
  longlong *local_6d0;
  undefined4 local_6c8;
  undefined4 local_6c4;
  undefined8 local_6c0;
  undefined8 local_6b8;
  undefined1 local_6b0 [8];
  longlong *local_6a8;
  undefined8 local_6a0;
  longlong *local_698;
  undefined8 local_690;
  undefined1 *local_688;
  undefined4 local_680;
  undefined4 local_67c;
  undefined4 local_678 [2];
  undefined8 *local_670;
  undefined8 local_668;
  undefined4 local_660;
  undefined4 local_65c;
  undefined4 local_658 [2];
  longlong local_650;
  longlong *local_648;
  undefined1 *local_640;
  int *local_638;
  undefined1 local_630 [8];
  longlong *local_628;
  undefined8 local_620;
  longlong *local_618;
  longlong *local_610;
  longlong *local_608;
  undefined1 *local_600;
  longlong *local_5f8;
  longlong *local_5f0;
  undefined4 *local_5e8;
  LARGE_INTEGER local_5e0;
  undefined4 *local_5d8;
  LARGE_INTEGER local_5d0;
  undefined4 *local_5c8;
  undefined1 local_5c0 [16];
  undefined2 local_5b0 [8];
  undefined8 local_5a0;
  undefined8 local_598;
  undefined2 local_590 [8];
  undefined8 local_580;
  undefined8 local_578;
  undefined2 local_570 [8];
  undefined8 local_560;
  undefined8 local_558;
  undefined1 local_550 [8];
  longlong *local_548;
  undefined1 local_538 [8];
  longlong *local_530;
  undefined8 local_528;
  undefined1 local_520 [24];
  undefined8 local_508;
  undefined1 local_500 [8];
  longlong *local_4f8;
  undefined1 local_4f0 [24];
  undefined8 local_4d8;
  undefined1 local_4d0 [32];
  undefined1 local_4b0 [16];
  undefined1 local_4a0 [16];
  undefined1 local_490 [32];
  undefined1 local_470 [32];
  undefined1 local_450 [16];
  undefined1 local_440 [16];
  undefined1 local_430 [16];
  undefined1 local_420 [16];
  undefined1 local_410 [32];
  undefined1 local_3f0 [16];
  undefined1 local_3e0 [32];
  undefined2 local_3c0;
  undefined6 uStack_3be;
  undefined8 local_3b0;
  ulonglong local_3a8;
  undefined1 local_3a0 [16];
  undefined8 local_390;
  undefined8 local_388;
  undefined2 local_380;
  undefined6 uStack_37e;
  undefined8 local_370;
  ulonglong local_368;
  undefined2 local_360;
  undefined6 uStack_35e;
  undefined8 local_350;
  ulonglong local_348;
  void *local_340 [3];
  ulonglong local_328;
  undefined1 local_320 [32];
  void *local_300 [3];
  ulonglong local_2e8;
  undefined1 local_2e0 [32];
  void *local_2c0 [3];
  ulonglong local_2a8;
  void *local_2a0 [3];
  ulonglong local_288;
  undefined1 local_280 [32];
  undefined1 local_260 [32];
  undefined1 local_240 [32];
  _stat64i32 local_220;
  undefined1 local_1f0 [56];
  undefined1 local_1b8 [8];
  undefined1 local_1b0 [104];
  undefined1 local_148 [8];
  undefined1 local_140 [104];
  undefined1 local_d8 [112];
  ulonglong local_68;
  
  local_528 = 0xfffffffffffffffe;
  local_68 = DAT_1802a6230 ^ (ulonglong)auStack_7c8;
  *(undefined1 *)((longlong)param_1 + 0x421) = 1;
  local_760[0] = param_2;
  local_6e8 = param_3;
  local_6d0 = param_1;
  local_620 = param_3;
  local_610 = param_1;
  cVar10 = FUN_18001dbc0(2);
  if (cVar10 != '\0') {
    uVar16 = FUN_18001db50();
    local_7a8 = (longlong **)CONCAT44(local_7a8._4_4_,0x1354);
    FUN_180015b40(uVar16,2,"[%s@%d] [Export Group][Async Begin]",
                  "CControlDelegate::AsyncExportGroupDataToFile");
  }
  piVar25 = (int *)0x0;
  local_6d8 = (HANDLE)0x0;
  local_6e0 = (HANDLE)0x0;
  piVar32 = (int *)0x0;
  local_710 = (int *)0x0;
  local_638 = (int *)0x0;
  local_3a8 = 7;
  local_3b0 = 0;
  local_3c0 = L'\0';
  FUN_18003f2e0(&local_3c0,&DAT_18021eee0,0);
  local_750 = 0;
  local_768[0] = '\0';
  local_388 = 0xf;
  local_390 = 0;
  local_3a0[0] = 0;
  FUN_180006300(local_3a0,&DAT_18021cf35,0);
  local_6c0 = 0;
  local_6b8 = 0;
  local_6c0 = FUN_180079120(&local_6c0);
  local_668 = 0;
  local_670 = (undefined8 *)FUN_18001f150(extraout_XMM0_Da,0,0);
  BVar11 = QueryPerformanceFrequency(&local_5d0);
  dVar7 = 0.0;
  if ((BVar11 != 0) && (BVar11 = QueryPerformanceCounter(&local_5e0), dVar7 = 0.0, BVar11 != 0)) {
    dVar7 = ((double)local_5e0.QuadPart / (double)local_5d0.QuadPart) * DAT_18023a738;
  }
  local_578 = 7;
  local_580 = 0;
  local_590[0] = 0;
  FUN_18003efa0(local_590,param_3,0,0xffffffffffffffff);
  puVar17 = (undefined8 *)FUN_1800dabb0(local_340,local_590,1);
  if (0xf < (ulonglong)puVar17[3]) {
    puVar17 = (undefined8 *)*puVar17;
  }
  pwVar18 = (wchar_t *)FUN_1800daac0(&local_380,puVar17,DAT_1802a66c4 == 1);
  if (7 < *(ulonglong *)(pwVar18 + 0xc)) {
    pwVar18 = *(wchar_t **)pwVar18;
  }
  iVar12 = _wstat64i32(pwVar18,&local_220);
  if (7 < local_368) {
    operator_delete((void *)CONCAT62(uStack_37e,local_380));
  }
  local_368 = 7;
  local_370 = 0;
  local_380 = 0;
  if ((iVar12 == 0) && ((local_220.st_mode & 0x8000) != 0)) {
    bVar8 = true;
  }
  else {
    bVar8 = false;
  }
  if (0xf < local_328) {
    operator_delete(local_340[0]);
  }
  if (bVar8) {
    uVar16 = FUN_18008f4e0(local_300);
    puVar19 = (undefined2 *)FUN_18003e9c0(&local_360,uVar16,L"/ExportGroupDataFile");
    if (&local_3c0 != puVar19) {
      if (7 < local_3a8) {
        operator_delete((void *)CONCAT62(uStack_3be,local_3c0));
      }
      local_3a8 = 7;
      local_3b0 = 0;
      local_3c0 = L'\0';
      FUN_18003ee10(&local_3c0,puVar19);
    }
    if (7 < local_348) {
      operator_delete((void *)CONCAT62(uStack_35e,local_360));
    }
    local_348 = 7;
    local_350 = 0;
    local_360 = 0;
    if (7 < local_2e8) {
      operator_delete(local_300[0]);
    }
    FUN_18004de50(param_1,&local_3c0);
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
    plVar29 = DAT_1802b2240;
    lVar21 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar21 == 0) {
      if (plVar29 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar29 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)*plVar2 == 0) {
          (**(code **)*plVar29)(plVar29);
          LOCK();
          piVar24 = (int *)((longlong)plVar29 + 0xc);
          *piVar24 = *piVar24 + -1;
          UNLOCK();
          if (*piVar24 == 0) {
            (**(code **)(*plVar29 + 8))(plVar29);
          }
        }
      }
    }
    else {
      iVar12 = *(int *)(lVar21 + 0x40);
      if (plVar29 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar29 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)*plVar2 == 0) {
          (**(code **)*plVar29)(plVar29);
          LOCK();
          piVar24 = (int *)((longlong)plVar29 + 0xc);
          *piVar24 = *piVar24 + -1;
          UNLOCK();
          if (*piVar24 == 0) {
            (**(code **)(*plVar29 + 8))(plVar29);
          }
        }
      }
      if (iVar12 < 3) {
        local_558 = 7;
        local_560 = 0;
        local_570[0] = 0;
        FUN_18003efa0(local_570,&local_3c0,0,0xffffffffffffffff);
        local_7a0 = (HANDLE *)FUN_1800dabb0(local_2a0,local_570,1);
        if ((HANDLE)0xf < local_7a0[3]) {
          local_7a0 = *local_7a0;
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
        local_7a8 = (longlong **)CONCAT44(local_7a8._4_4_,0x1371);
        FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] [Export Group] Group data directory: %s",
                      "CControlDelegate::AsyncExportGroupDataToFile");
        if (0xf < local_288) {
          operator_delete(local_2a0[0]);
        }
      }
    }
    pwVar18 = &local_3c0;
    if (7 < local_3a8) {
      pwVar18 = (wchar_t *)CONCAT62(uStack_3be,local_3c0);
    }
    eVar13 = _waccess_s(pwVar18,0);
    if (eVar13 != 0) {
      pwVar18 = &local_3c0;
      if (7 < local_3a8) {
        pwVar18 = (wchar_t *)CONCAT62(uStack_3be,local_3c0);
      }
      iVar12 = _wmkdir(pwVar18);
      if (iVar12 != 0) {
        cVar10 = FUN_18001dbc0(4);
        uVar33 = extraout_XMM0_Da_01;
        if (cVar10 != '\0') {
          local_598 = 7;
          local_5a0 = 0;
          local_5b0[0] = 0;
          FUN_18003efa0(local_5b0,&local_3c0,0,0xffffffffffffffff);
          ppvVar26 = (HANDLE *)FUN_1800dabb0(local_2c0,local_5b0,1);
          DVar15 = GetLastError();
          if ((HANDLE)0xf < ppvVar26[3]) {
            ppvVar26 = *ppvVar26;
          }
          uVar16 = FUN_18001db50();
          local_798 = (HANDLE *)CONCAT44(local_798._4_4_,DVar15);
          local_7a8 = (longlong **)CONCAT44(local_7a8._4_4_,0x1378);
          local_7a0 = ppvVar26;
          uVar33 = FUN_180015b40(uVar16,4,
                                 "[%s@%d] [Export Group] Create directory \'%s\' failed, sys error code=%d"
                                 ,"CControlDelegate::AsyncExportGroupDataToFile");
          if (0xf < local_2a8) {
            operator_delete(local_2c0[0]);
            uVar33 = extraout_XMM0_Da_02;
          }
        }
        iVar12 = -0x1ffffe00;
        piVar25 = piVar32;
        goto LAB_18005bbb8;
      }
    }
  }
  else {
    local_768[0] = '\x01';
    iVar12 = FUN_180054800(param_1,param_3,6,local_3a0);
    uVar33 = extraout_XMM0_Da_00;
    local_750 = iVar12;
    if (iVar12 != 0) goto LAB_18005bbb8;
  }
  pvVar20 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
  local_6d8 = pvVar20;
  local_6e0 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
  if ((pvVar20 == (HANDLE)0x0) || (local_6e0 == (HANDLE)0x0)) {
    iVar12 = -0x1ffffffe;
    cVar10 = FUN_18001dbc0(4);
    piVar25 = piVar32;
    uVar33 = extraout_XMM0_Da_09;
    if (cVar10 != '\0') {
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
      local_7a0 = (HANDLE *)CONCAT44(local_7a0._4_4_,DVar15);
      local_7a8 = (longlong **)CONCAT44(local_7a8._4_4_,0x138a);
      uVar33 = FUN_180015b40(&DAT_1802b2230,4,
                             "[%s@%d] [Export Group] Create event failed, sys error code=%d",
                             "CControlDelegate::AsyncExportGroupDataToFile");
    }
    goto LAB_18005bbb8;
  }
  local_740 = 0;
  local_748 = (longlong *)FUN_18001f150(extraout_XMM0_Da_03,0,0);
  local_6f0 = 0;
  local_6f8 = (longlong *)FUN_18001f150(extraout_XMM0_Da_04,0,0);
  local_720 = 0;
  local_728 = (longlong *)FUN_18001f150(extraout_XMM0_Da_05,0,0);
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  uVar33 = FUN_1801115d0(&DAT_1802b2890,&local_650,local_760[0]);
  plVar29 = local_728;
  if (local_650 != 0) {
    lVar21 = FUN_18001f260(uVar33,local_728,local_728[1],&local_650);
    local_720 = 1;
    plVar29[1] = lVar21;
    **(longlong **)(lVar21 + 8) = lVar21;
  }
  local_6c8 = local_760[0];
  local_738 = (longlong *)0x0;
  local_730 = 0;
  local_738 = (longlong *)FUN_180079120(&local_738);
  puVar28 = &local_6c8;
  do {
    local_7a8 = (longlong **)FUN_180073700(&local_738,puVar28);
    FUN_180073730(&local_738,local_440,0,(longlong)local_7a8 + 0x1c);
    puVar28 = puVar28 + 1;
  } while (puVar28 != &local_6c4);
  do {
    local_718 = *(undefined4 *)(*local_738 + 0x1c);
    local_6a8 = (longlong *)0x0;
    local_6a0 = 0;
    local_6a8 = (longlong *)FUN_180079120(&local_6a8);
    local_698 = (longlong *)0x0;
    local_690 = 0;
    local_698 = (longlong *)FUN_180079120(&local_698);
    local_708 = (longlong *)0x0;
    local_700 = 0;
    local_708 = (longlong *)FUN_180079120(&local_708);
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    local_7a8 = &local_708;
    FUN_1801120c0(&DAT_1802b2890,local_718,&local_6a8,&local_698);
    plVar4 = local_6a8;
    plVar23 = local_748;
    plVar29 = (longlong *)*local_6a8;
    plVar2 = local_6f8;
    plVar3 = local_698;
    while (local_6f8 = plVar2, local_698 = plVar3, plVar29 != plVar4) {
      uVar33 = *(undefined4 *)((longlong)plVar29 + 0x1c);
      if ((DAT_1802b2888 & 1) == 0) {
        DAT_1802b2888 = DAT_1802b2888 | 1;
        FUN_180108350();
        atexit(thunk_FUN_180108610);
      }
      uVar16 = FUN_18010aa90(&DAT_1802b2890,local_550,uVar33);
      lVar21 = FUN_180072ee0(extraout_XMM0_Da_06,local_748,plVar23[1],uVar16);
      plVar2 = local_548;
      if (local_740 == 0x7fffffffffffffe) {
        std::_Xlength_error("list<T> too long");
        goto LAB_18005b0bd;
      }
      local_740 = local_740 + 1;
      plVar23[1] = lVar21;
      **(longlong **)(lVar21 + 8) = lVar21;
      if (local_548 != (longlong *)0x0) {
        LOCK();
        plVar3 = local_548 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)*plVar3 == 0) {
          (**(code **)*local_548)(local_548);
          LOCK();
          piVar32 = (int *)((longlong)plVar2 + 0xc);
          *piVar32 = *piVar32 + -1;
          UNLOCK();
          if (*piVar32 == 0) {
            (**(code **)(*plVar2 + 8))(plVar2);
          }
        }
      }
      plVar2 = local_6f8;
      plVar3 = local_698;
      if (*(char *)((longlong)plVar29 + 0x19) == '\0') {
        plVar1 = (longlong *)plVar29[2];
        if (*(char *)((longlong)plVar1 + 0x19) == '\0') {
          cVar10 = *(char *)(*plVar1 + 0x19);
          plVar29 = plVar1;
          plVar1 = (longlong *)*plVar1;
          while (cVar10 == '\0') {
            cVar10 = *(char *)(*plVar1 + 0x19);
            plVar29 = plVar1;
            plVar1 = (longlong *)*plVar1;
          }
        }
        else {
          cVar10 = *(char *)(plVar29[1] + 0x19);
          plVar9 = (longlong *)plVar29[1];
          plVar1 = plVar29;
          while ((plVar29 = plVar9, cVar10 == '\0' && (plVar1 == (longlong *)plVar29[2]))) {
            cVar10 = *(char *)(plVar29[1] + 0x19);
            plVar9 = (longlong *)plVar29[1];
            plVar1 = plVar29;
          }
        }
      }
    }
    plVar29 = (longlong *)*plVar3;
    plVar23 = local_728;
    plVar4 = local_708;
    while (local_728 = plVar23, local_708 = plVar4, plVar29 != plVar3) {
      uVar33 = *(undefined4 *)((longlong)plVar29 + 0x1c);
      if ((DAT_1802b2888 & 1) == 0) {
        DAT_1802b2888 = DAT_1802b2888 | 1;
        FUN_180108350();
        atexit(thunk_FUN_180108610);
      }
      uVar16 = FUN_180110c70(&DAT_1802b2890,local_538,uVar33);
      lVar21 = FUN_180072ee0(extraout_XMM0_Da_07,local_6f8,plVar2[1],uVar16);
      plVar23 = local_530;
      if (local_6f0 == 0x7fffffffffffffe) goto LAB_18005b0bd;
      local_6f0 = local_6f0 + 1;
      plVar2[1] = lVar21;
      **(longlong **)(lVar21 + 8) = lVar21;
      if (local_530 != (longlong *)0x0) {
        LOCK();
        plVar4 = local_530 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)*plVar4 == 0) {
          (**(code **)*local_530)(local_530);
          LOCK();
          piVar32 = (int *)((longlong)plVar23 + 0xc);
          *piVar32 = *piVar32 + -1;
          UNLOCK();
          if (*piVar32 == 0) {
            (**(code **)(*plVar23 + 8))(plVar23);
          }
        }
      }
      plVar23 = local_728;
      plVar4 = local_708;
      if (*(char *)((longlong)plVar29 + 0x19) == '\0') {
        plVar1 = (longlong *)plVar29[2];
        if (*(char *)((longlong)plVar1 + 0x19) == '\0') {
          cVar10 = *(char *)(*plVar1 + 0x19);
          plVar29 = plVar1;
          plVar1 = (longlong *)*plVar1;
          while (cVar10 == '\0') {
            cVar10 = *(char *)(*plVar1 + 0x19);
            plVar29 = plVar1;
            plVar1 = (longlong *)*plVar1;
          }
        }
        else {
          cVar10 = *(char *)(plVar29[1] + 0x19);
          plVar9 = (longlong *)plVar29[1];
          plVar1 = plVar29;
          while ((plVar29 = plVar9, cVar10 == '\0' && (plVar1 == (longlong *)plVar29[2]))) {
            cVar10 = *(char *)(plVar29[1] + 0x19);
            plVar9 = (longlong *)plVar29[1];
            plVar1 = plVar29;
          }
        }
      }
    }
    plVar29 = (longlong *)*plVar4;
    while (plVar29 != plVar4) {
      uVar33 = *(undefined4 *)((longlong)plVar29 + 0x1c);
      if ((DAT_1802b2888 & 1) == 0) {
        DAT_1802b2888 = DAT_1802b2888 | 1;
        FUN_180108350();
        atexit(thunk_FUN_180108610);
      }
      uVar16 = FUN_1801115d0(&DAT_1802b2890,local_500,uVar33);
      lVar21 = FUN_180072ee0(extraout_XMM0_Da_08,local_728,plVar23[1],uVar16);
      plVar2 = local_4f8;
      param_1 = plVar23;
      if (local_720 == 0x7fffffffffffffe) goto LAB_18005b0cb;
      local_720 = local_720 + 1;
      plVar23[1] = lVar21;
      **(longlong **)(lVar21 + 8) = lVar21;
      if (local_4f8 != (longlong *)0x0) {
        LOCK();
        plVar3 = local_4f8 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)*plVar3 == 0) {
          (**(code **)*local_4f8)(local_4f8);
          LOCK();
          piVar32 = (int *)((longlong)plVar2 + 0xc);
          *piVar32 = *piVar32 + -1;
          UNLOCK();
          if (*piVar32 == 0) {
            (**(code **)(*plVar2 + 8))(plVar2);
          }
        }
      }
      if ((DAT_1802b2888 & 1) == 0) {
        DAT_1802b2888 = DAT_1802b2888 | 1;
        FUN_180108350();
        atexit(thunk_FUN_180108610);
      }
      FUN_180119ec0(&DAT_1802b2890,uVar33,&local_670,1);
      param_1 = local_6d0;
      if (*(char *)((longlong)plVar29 + 0x19) == '\0') {
        plVar2 = (longlong *)plVar29[2];
        if (*(char *)((longlong)plVar2 + 0x19) == '\0') {
          cVar10 = *(char *)(*plVar2 + 0x19);
          plVar29 = plVar2;
          plVar2 = (longlong *)*plVar2;
          while (cVar10 == '\0') {
            cVar10 = *(char *)(*plVar2 + 0x19);
            plVar29 = plVar2;
            plVar2 = (longlong *)*plVar2;
          }
        }
        else {
          cVar10 = *(char *)(plVar29[1] + 0x19);
          plVar3 = (longlong *)plVar29[1];
          plVar2 = plVar29;
          while ((plVar29 = plVar3, cVar10 == '\0' && (plVar2 == (longlong *)plVar29[2]))) {
            cVar10 = *(char *)(plVar29[1] + 0x19);
            plVar3 = (longlong *)plVar29[1];
            plVar2 = plVar29;
          }
        }
      }
    }
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_180119ec0(&DAT_1802b2890,local_718,&local_670,1);
    plVar2 = local_708;
    plVar29 = (longlong *)*local_708;
    while (plVar29 != plVar2) {
      local_7a8 = (longlong **)FUN_180073700(&local_738,(longlong)plVar29 + 0x1c);
      FUN_180073730(&local_738,local_4b0,0,(longlong)local_7a8 + 0x1c);
      if (*(char *)((longlong)plVar29 + 0x19) == '\0') {
        plVar3 = (longlong *)plVar29[2];
        if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
          cVar10 = *(char *)(*plVar3 + 0x19);
          plVar29 = plVar3;
          plVar3 = (longlong *)*plVar3;
          while (cVar10 == '\0') {
            cVar10 = *(char *)(*plVar3 + 0x19);
            plVar29 = plVar3;
            plVar3 = (longlong *)*plVar3;
          }
        }
        else {
          cVar10 = *(char *)(plVar29[1] + 0x19);
          plVar23 = (longlong *)plVar29[1];
          plVar3 = plVar29;
          while ((plVar29 = plVar23, cVar10 == '\0' && (plVar3 == (longlong *)plVar29[2]))) {
            cVar10 = *(char *)(plVar29[1] + 0x19);
            plVar23 = (longlong *)plVar29[1];
            plVar3 = plVar29;
          }
        }
      }
    }
    FUN_18006ded0(&local_738,&local_718);
    cVar10 = *(char *)(local_708[1] + 0x19);
    plVar29 = (longlong *)local_708[1];
    while (cVar10 == '\0') {
      FUN_18003c700(&local_708,plVar29[2]);
      plVar2 = (longlong *)*plVar29;
      operator_delete(plVar29);
      plVar29 = plVar2;
      cVar10 = *(char *)((longlong)plVar2 + 0x19);
    }
    local_708[1] = (longlong)local_708;
    *local_708 = (longlong)local_708;
    local_708[2] = (longlong)local_708;
    local_700 = 0;
    operator_delete(local_708);
    FUN_18006f0c0(&local_698,&local_628,*local_698,local_698);
    operator_delete(local_698);
    FUN_18006f0c0(&local_6a8,&local_640,*local_6a8,local_6a8);
    operator_delete(local_6a8);
  } while ((local_730 != 0) && (iVar12 = FUN_1800da550(param_1[0x82],0), iVar12 != 0));
  goto LAB_18005b0d9;
LAB_18005b0bd:
  std::_Xlength_error("list<T> too long");
LAB_18005b0cb:
  std::_Xlength_error("list<T> too long");
LAB_18005b0d9:
  FUN_180071e70(&local_748,local_748,*local_670);
  if ((local_740 == 0) && ((local_6f0 == 0 && (local_720 == 0)))) {
    cVar10 = FUN_18001dbc0(4);
    if (cVar10 != '\0') {
      uVar16 = FUN_18001db50();
      local_7a8 = (longlong **)CONCAT44(local_7a8._4_4_,0x13bd);
      FUN_180015b40(uVar16,4,"[%s@%d] [Export Group] Module node list is empty",
                    "CControlDelegate::AsyncExportGroupDataToFile");
    }
    FUN_18006f0c0(&local_738,&local_688,*local_738,local_738);
    operator_delete(local_738);
    plVar29 = local_648;
    if (local_648 != (longlong *)0x0) {
      LOCK();
      plVar2 = local_648 + 1;
      *(int *)plVar2 = (int)*plVar2 + -1;
      UNLOCK();
      if ((int)*plVar2 == 0) {
        (**(code **)*local_648)(local_648);
        LOCK();
        piVar25 = (int *)((longlong)plVar29 + 0xc);
        *piVar25 = *piVar25 + -1;
        UNLOCK();
        if (*piVar25 == 0) {
          (**(code **)(*local_648 + 8))();
        }
      }
    }
    FUN_18001ee90(&local_728);
    operator_delete(local_728);
    FUN_18001ee90(&local_6f8);
    operator_delete(local_6f8);
    FUN_18001ee90(&local_748);
    operator_delete(local_748);
  }
  else {
    LOCK();
    local_754 = 0;
    UNLOCK();
    iVar31 = (int)local_740 + (int)local_6f0 + (int)local_720;
    auVar5._8_8_ = 0;
    auVar5._0_8_ = (longlong)iVar31;
    _Var22 = SUB168(ZEXT816(4) * auVar5,0);
    if (SUB168(ZEXT816(4) * auVar5,8) != 0) {
      _Var22 = 0xffffffffffffffff;
    }
    local_758 = iVar31;
    local_710 = operator_new(_Var22);
    local_638 = local_710;
    memset(local_710,0,(longlong)iVar31 * 4);
    plVar3 = local_6d0;
    plVar2 = local_748;
    plVar29 = (longlong *)*local_748;
    piVar32 = piVar25;
    if (plVar29 != local_748) {
      local_688 = local_410;
      local_65c = 6;
      local_5e8 = &local_754;
      local_608 = local_6d0;
      local_640 = local_520;
      do {
        local_67c = *(undefined4 *)(plVar29[2] + 0x2c);
        local_7a8 = (longlong **)CONCAT71(local_7a8._1_7_,DAT_1802b2205);
        FUN_180071bb0(&local_6c0,local_4a0,0,&local_67c);
        local_780 = local_710 + (int)piVar32;
        piVar32 = (int *)(ulonglong)((int)piVar32 + 1);
        local_770 = &local_65c;
        local_778 = local_768;
        local_788 = &local_758;
        local_790 = &local_5e8;
        local_798 = &local_6e0;
        local_7a0 = &local_6d8;
        local_7a8 = (longlong **)&local_3c0;
        uVar16 = FUN_1800713c0(local_1b8);
        plVar23 = (longlong *)FUN_180071460(local_410,uVar16);
        local_628 = plVar23;
        if ((DAT_1802b3980 & 1) == 0) {
          DAT_1802b3980 = DAT_1802b3980 | 1;
          FUN_18015adb0();
          atexit(FUN_180202e30);
        }
        local_508 = 0;
        FUN_1800f3f70(local_520,plVar23);
        FUN_1800fbd60(&DAT_1802b3a10,local_520);
        plVar4 = (longlong *)plVar23[3];
        if (plVar4 != (longlong *)0x0) {
          (**(code **)(*plVar4 + 0x20))(plVar4,plVar4 != plVar23);
          plVar23[3] = 0;
        }
        plVar4 = (longlong *)plVar23[3];
        if (plVar4 != (longlong *)0x0) {
          (**(code **)(*plVar4 + 0x20))(plVar4,plVar4 != plVar23);
          plVar23[3] = 0;
        }
        FUN_180049380(local_1b0);
        plVar29 = (longlong *)*plVar29;
      } while (plVar29 != plVar2);
    }
    plVar2 = local_6f8;
    plVar29 = (longlong *)*local_6f8;
    if (plVar29 != local_6f8) {
      local_688 = local_470;
      local_678[0] = 6;
      local_5c8 = &local_754;
      local_5f8 = plVar3;
      local_640 = local_4f0;
      do {
        local_660 = *(undefined4 *)(plVar29[2] + 0x2c);
        local_7a8 = (longlong **)CONCAT71(local_7a8._1_7_,DAT_1802b2205);
        FUN_180071bb0(&local_6c0,local_450,0,&local_660);
        local_780 = local_710 + (int)piVar32;
        piVar32 = (int *)(ulonglong)((int)piVar32 + 1);
        local_770 = local_678;
        local_778 = local_768;
        local_788 = &local_758;
        local_790 = &local_5c8;
        local_798 = &local_6e0;
        local_7a0 = &local_6d8;
        local_7a8 = (longlong **)&local_3c0;
        uVar16 = FUN_1800714f0(local_148);
        plVar23 = (longlong *)FUN_180071590(local_470,uVar16);
        local_628 = plVar23;
        if ((DAT_1802b3980 & 1) == 0) {
          DAT_1802b3980 = DAT_1802b3980 | 1;
          FUN_18015adb0();
          atexit(FUN_180202e30);
        }
        local_4d8 = 0;
        FUN_1800f3f70(local_4f0,plVar23);
        FUN_1800fbd60(&DAT_1802b3a10,local_4f0);
        plVar4 = (longlong *)plVar23[3];
        if (plVar4 != (longlong *)0x0) {
          (**(code **)(*plVar4 + 0x20))(plVar4,plVar4 != plVar23);
          plVar23[3] = 0;
        }
        plVar4 = (longlong *)plVar23[3];
        if (plVar4 != (longlong *)0x0) {
          (**(code **)(*plVar4 + 0x20))(plVar4,plVar4 != plVar23);
          plVar23[3] = 0;
        }
        FUN_180049380(local_140);
        plVar29 = (longlong *)*plVar29;
      } while (plVar29 != plVar2);
    }
    piVar24 = local_710;
    plVar2 = local_728;
    plVar29 = (longlong *)*local_728;
    if (plVar29 != local_728) {
      local_688 = local_490;
      local_680 = 6;
      local_5d8 = &local_754;
      local_618 = plVar3;
      do {
        local_658[0] = *(undefined4 *)(plVar29[2] + 0x2c);
        local_7a8 = (longlong **)CONCAT71(local_7a8._1_7_,DAT_1802b2205);
        FUN_180071bb0(&local_6c0,local_430,0,local_658);
        local_780 = piVar24 + (int)piVar32;
        piVar32 = (int *)(ulonglong)((int)piVar32 + 1);
        local_770 = &local_680;
        local_778 = local_768;
        local_788 = &local_758;
        local_790 = &local_5d8;
        local_798 = &local_6e0;
        local_7a0 = &local_6d8;
        local_7a8 = (longlong **)&local_3c0;
        uVar16 = FUN_180071620(local_d8);
        uVar16 = FUN_1800716c0(local_490,uVar16);
        uVar27 = FUN_18008e730();
        FUN_18015aed0(uVar27,uVar16);
        FUN_180049370(local_d8);
        plVar29 = (longlong *)*plVar29;
      } while (plVar29 != plVar2);
    }
    iVar12 = FUN_1800da550(local_6d8,0xffffffff);
    if ((iVar12 != 0) && (cVar10 = FUN_18001dbc0(4), cVar10 != '\0')) {
      uVar16 = FUN_18008f870(local_240,iVar12);
      ppvVar26 = (HANDLE *)FUN_180006450(uVar16);
      uVar16 = FUN_18001db50();
      local_7a8 = (longlong **)CONCAT44(local_7a8._4_4_,0x13ed);
      local_7a0 = ppvVar26;
      FUN_180015b40(uVar16,4,
                    "[%s@%d] [Export Group] Wait for load threads to finish failed, error code=%s",
                    "CControlDelegate::AsyncExportGroupDataToFile");
      FUN_1800062c0(local_240);
    }
    iVar14 = FUN_1800da550(local_6e0,0);
    iVar12 = local_750;
    if ((iVar14 == 0) && (0 < iVar31)) {
      do {
        iVar12 = *piVar24;
        if (*piVar24 != 0) break;
        uVar30 = (int)piVar25 + 1;
        piVar25 = (int *)(ulonglong)uVar30;
        piVar24 = piVar24 + 1;
        iVar12 = local_750;
      } while ((int)uVar30 < iVar31);
    }
    dVar6 = (double)FUN_18008f940();
    cVar10 = FUN_18001dbc0(2);
    if (cVar10 != '\0') {
      uVar16 = FUN_18001db50();
      local_7a0 = (HANDLE *)CONCAT44(local_7a0._4_4_,local_760[0]);
      local_7a8 = (longlong **)CONCAT44(local_7a8._4_4_,0x13fe);
      local_798 = (HANDLE *)(dVar6 - dVar7);
      FUN_180015b40(uVar16,2,"[%s@%d] [Export Group] Export group[%d] data used %.3f ms",
                    "CControlDelegate::AsyncExportGroupDataToFile");
    }
    FUN_180061590(&local_738);
    FUN_18001d910(&local_650);
    FUN_18001ede0(&local_728);
    FUN_18001ede0(&local_6f8);
    uVar33 = FUN_18001ede0(&local_748);
    piVar25 = local_710;
    param_1 = local_6d0;
    if (iVar12 != 0) goto LAB_18005bbb8;
  }
  FUN_18006de90(&local_6c0,local_3f0,local_760);
  uVar33 = FUN_180006280(local_320,&DAT_18021cf35);
  iVar12 = FUN_18006b300(uVar33,local_320,param_1 + 0x85,&local_6c0);
  uVar33 = FUN_1800062c0(local_320);
  piVar25 = local_710;
  if (iVar12 == 0) {
    FUN_1800791d0(local_5c0);
    FUN_18001ee00(&local_670,local_6b0);
    FUN_18001ee10(&local_670,local_630);
    cVar10 = FUN_18001eff0(local_6b0,local_630);
    while (cVar10 != '\0') {
      uVar16 = FUN_180020df0(local_6b0);
      uVar16 = FUN_18001efe0(uVar16);
      local_714 = FUN_18001e3f0(uVar16);
      FUN_18006de90(local_5c0,local_420,&local_714);
      FUN_18001f1a0(local_6b0);
      cVar10 = FUN_18001eff0(local_6b0,local_630);
    }
    uVar33 = FUN_180006280(local_2e0,&DAT_18021cf35);
    iVar12 = FUN_1800604f0(uVar33,local_2e0,param_1 + 0x85,local_5c0);
    FUN_1800062c0(local_2e0);
    uVar33 = FUN_180061590(local_5c0);
    piVar25 = local_710;
  }
LAB_18005bbb8:
  uVar16 = local_6e8;
  FUN_18006d3c0(uVar33,param_1 + 0x59);
  if (iVar12 == 0) {
    piVar32 = (int *)FUN_18008f4d0();
    if (*piVar32 == 1) {
      iVar12 = FUN_18006ce00(extraout_XMM0_Da_10,param_1 + 0x85,param_1 + 0x59);
    }
    else if (local_768[0] == '\0') {
      iVar12 = FUN_18004da20(extraout_XMM0_Da_10,&local_3c0,uVar16);
    }
    else {
      uVar16 = FUN_180006220(local_3e0,local_3a0);
      FUN_1800daab0(extraout_XMM0_Da_11,uVar16);
      uVar16 = FUN_1800daaf0(local_260);
      iVar12 = FUN_180051de0(extraout_XMM0_Da_12,uVar16,param_1 + 0x85);
      FUN_18003eec0(local_260);
    }
  }
  *(int *)(param_1 + 0x59) = iVar12;
  if (local_6d8 != (HANDLE)0x0) {
    FUN_1800da530(local_6d8);
  }
  if (local_6e0 != (HANDLE)0x0) {
    FUN_1800da530(local_6e0);
  }
  if (piVar25 != (int *)0x0) {
    operator_delete__(piVar25);
  }
  piVar25 = (int *)FUN_18008f4d0();
  if (*piVar25 != 1) {
    FUN_18006e150(param_1 + 0x86);
  }
  cVar10 = FUN_18001dbc0(2);
  if (cVar10 != '\0') {
    uVar16 = FUN_18008f870(local_280,iVar12);
    ppvVar26 = (HANDLE *)FUN_180006450(uVar16);
    uVar16 = FUN_18001db50();
    local_7a8 = (longlong **)CONCAT44(local_7a8._4_4_,0x143f);
    local_7a0 = ppvVar26;
    FUN_180015b40(uVar16,2,
                  "[%s@%d] [Export Group][Async End] Saving group data finished, error code=%s",
                  "CControlDelegate::AsyncExportGroupDataToFile");
    FUN_1800062c0(local_280);
  }
  uVar33 = FUN_1800da600(param_1[0x83]);
  FUN_18004f260(uVar33,param_1 + 0x59);
  *(undefined1 *)((longlong)param_1 + 0x421) = 0;
  cVar10 = FUN_1800790c0(&local_3c0);
  if (cVar10 == '\0') {
    local_600 = local_4d0;
    local_5f0 = param_1;
    uVar16 = FUN_1800712b0(local_1f0);
    uVar16 = FUN_180071320(local_4d0,uVar16);
    uVar27 = FUN_18008e730();
    FUN_18015aed0(uVar27,uVar16,1);
    FUN_180045b00(local_1f0);
  }
  FUN_18001ede0(&local_670);
  FUN_180061590(&local_6c0);
  FUN_1800062c0(local_3a0);
  FUN_18003eec0(&local_3c0);
  return iVar12;
}

