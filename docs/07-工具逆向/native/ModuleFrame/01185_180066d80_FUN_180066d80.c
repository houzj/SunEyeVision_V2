
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_180066d80(longlong *param_1,undefined8 param_2,undefined8 param_3,longlong param_4,
                 int param_5)

{
  undefined4 uVar1;
  longlong *plVar2;
  undefined1 auVar3 [16];
  double dVar4;
  double dVar5;
  char cVar6;
  int iVar7;
  BOOL BVar8;
  int iVar9;
  DWORD DVar10;
  HANDLE pvVar11;
  undefined8 uVar12;
  longlong lVar13;
  __uint64 _Var14;
  longlong *plVar15;
  longlong *plVar16;
  longlong *plVar17;
  HANDLE *ppvVar18;
  int *piVar19;
  uint uVar20;
  longlong *plVar22;
  int *piVar23;
  int iVar24;
  undefined4 uVar25;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined4 extraout_XMM0_Da_02;
  undefined4 extraout_XMM0_Da_03;
  undefined4 uVar26;
  undefined1 auStack_448 [32];
  undefined2 *local_428;
  HANDLE *local_420;
  HANDLE *local_418;
  int **local_410;
  int *local_408;
  int *local_400;
  undefined4 *local_3f8;
  int local_3e8;
  int local_3e4 [3];
  longlong *local_3d8;
  longlong local_3d0;
  longlong *local_3c8;
  longlong local_3c0;
  longlong *local_3b8;
  longlong local_3b0;
  HANDLE local_3a8;
  HANDLE local_3a0;
  longlong *local_398;
  int *local_390;
  longlong *local_388;
  longlong *local_380;
  undefined4 local_378;
  undefined4 local_374;
  undefined4 local_370 [2];
  longlong *local_368;
  longlong local_360 [3];
  longlong *local_348;
  longlong *local_340;
  longlong *local_338;
  longlong local_330;
  longlong *local_328;
  LARGE_INTEGER local_320;
  int *local_318;
  longlong *local_310;
  int *local_308;
  LARGE_INTEGER local_300;
  LARGE_INTEGER local_2f8;
  LARGE_INTEGER local_2f0;
  int *local_2e8;
  int local_2e0 [6];
  longlong *local_2c8;
  undefined1 local_2c0 [8];
  longlong *local_2b8;
  undefined1 local_2b0 [8];
  longlong *local_2a8;
  longlong local_2a0 [3];
  undefined8 local_288;
  undefined1 local_280 [8];
  longlong *local_278;
  undefined8 local_270;
  longlong local_268 [3];
  undefined8 local_250;
  longlong local_248 [4];
  longlong local_228 [4];
  undefined2 local_208;
  undefined6 uStack_206;
  undefined8 local_1f8;
  ulonglong local_1f0;
  void *local_1e8 [3];
  ulonglong local_1d0;
  undefined1 local_1c8 [48];
  void *local_198;
  ulonglong local_180;
  longlong *local_170;
  undefined1 local_158 [8];
  undefined1 local_150 [104];
  undefined1 local_e8 [8];
  undefined1 local_e0 [104];
  ulonglong local_78;
  int *piVar21;
  
  local_270 = 0xfffffffffffffffe;
  local_78 = DAT_1802a6230 ^ (ulonglong)auStack_448;
  piVar21 = (int *)0x0;
  local_388 = (longlong *)0x0;
  local_1f0 = 7;
  local_1f8 = 0;
  local_208 = 0;
  local_398 = param_1;
  local_380 = param_1;
  FUN_18003f2e0(&local_208,&DAT_18021eee0,0);
  uVar25 = FUN_1800615c0(param_1,3);
  iVar7 = FUN_180052b50(uVar25,param_2);
  local_3e8 = iVar7;
  if (iVar7 != 0) goto LAB_180067da1;
  dVar5 = 0.0;
  BVar8 = QueryPerformanceFrequency(&local_300);
  if ((BVar8 == 0) || (BVar8 = QueryPerformanceCounter(&local_2f8), BVar8 == 0)) {
    uVar25 = SUB84(DAT_18023a738,0);
    uVar26 = (undefined4)((ulonglong)DAT_18023a738 >> 0x20);
  }
  else {
    uVar25 = SUB84(DAT_18023a738,0);
    uVar26 = (undefined4)((ulonglong)DAT_18023a738 >> 0x20);
    dVar5 = ((double)local_2f8.QuadPart / (double)local_300.QuadPart) * DAT_18023a738;
  }
  pvVar11 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
  local_3a0 = pvVar11;
  local_3a8 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
  if ((pvVar11 == (HANDLE)0x0) || (local_3a8 == (HANDLE)0x0)) {
    iVar7 = -0x1ffffffe;
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      DVar10 = GetLastError();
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
      local_420 = (HANDLE *)CONCAT44(local_420._4_4_,DVar10);
      local_428 = (undefined2 *)CONCAT44(local_428._4_4_,0x1ba8);
      FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] Create event failed, sys error code=%d",
                    "CControlDelegate::ImportModuleDataFromSharedMem");
      piVar21 = (int *)0x0;
    }
  }
  else {
    local_3d0 = 0;
    local_3d8 = (longlong *)FUN_18001f150();
    local_3c0 = 0;
    local_3c8 = (longlong *)FUN_18001f150(extraout_XMM0_Da,0,0);
    local_3b0 = 0;
    local_3b8 = (longlong *)FUN_18001f150(extraout_XMM0_Da_00,0,0);
    piVar23 = piVar21;
    if (0 < (longlong)param_5) {
      do {
        uVar1 = *(undefined4 *)(param_4 + (longlong)piVar23 * 4);
        if ((DAT_1802b2888 & 1) == 0) {
          DAT_1802b2888 = DAT_1802b2888 | 1;
          FUN_180108350();
          atexit(thunk_FUN_180108610);
        }
        FUN_18010ab20(&DAT_1802b2890,&local_330,uVar1);
        iVar24 = *(int *)(local_330 + 0x30);
        if (iVar24 != 3) {
          if (iVar24 == 4) {
            if ((DAT_1802b2888 & 1) == 0) {
              DAT_1802b2888 = DAT_1802b2888 | 1;
              FUN_180108350();
              atexit(thunk_FUN_180108610);
            }
            uVar12 = FUN_180110c70(&DAT_1802b2890,local_2c0,uVar1);
            plVar22 = local_3c8;
            lVar13 = FUN_180072ee0(extraout_XMM0_Da_02,local_3c8,local_3c8[1],uVar12);
            if (local_3c0 != 0x7fffffffffffffe) {
              local_3c0 = local_3c0 + 1;
              plVar22[1] = lVar13;
              **(longlong **)(lVar13 + 8) = lVar13;
              plVar22 = local_2b8;
              goto LAB_180067157;
            }
          }
          else {
            if (iVar24 != 5) goto LAB_18006717a;
            if ((DAT_1802b2888 & 1) == 0) {
              DAT_1802b2888 = DAT_1802b2888 | 1;
              FUN_180108350();
              atexit(thunk_FUN_180108610);
            }
            uVar12 = FUN_1801115d0(&DAT_1802b2890,local_2b0,uVar1);
            plVar22 = local_3b8;
            lVar13 = FUN_180072ee0(extraout_XMM0_Da_01,local_3b8,local_3b8[1],uVar12);
            if (local_3b0 != 0x7fffffffffffffe) {
              local_3b0 = local_3b0 + 1;
              plVar22[1] = lVar13;
              **(longlong **)(lVar13 + 8) = lVar13;
              plVar22 = local_2a8;
              goto LAB_180067157;
            }
            std::_Xlength_error("list<T> too long");
          }
          std::_Xlength_error("list<T> too long");
          break;
        }
        if ((DAT_1802b2888 & 1) == 0) {
          DAT_1802b2888 = DAT_1802b2888 | 1;
          FUN_180108350();
          atexit(thunk_FUN_180108610);
        }
        uVar12 = FUN_18010aa90(&DAT_1802b2890,local_280,uVar1);
        plVar22 = local_3d8;
        lVar13 = FUN_180072ee0(extraout_XMM0_Da_03,local_3d8,local_3d8[1],uVar12);
        if (local_3d0 == 0x7fffffffffffffe) {
          std::_Xlength_error("list<T> too long");
          goto LAB_180067b1f;
        }
        local_3d0 = local_3d0 + 1;
        plVar22[1] = lVar13;
        **(longlong **)(lVar13 + 8) = lVar13;
        plVar22 = local_278;
LAB_180067157:
        if (plVar22 != (longlong *)0x0) {
          LOCK();
          plVar15 = plVar22 + 1;
          *(int *)plVar15 = (int)*plVar15 + -1;
          UNLOCK();
          if ((int)*plVar15 == 0) {
            (**(code **)*plVar22)(plVar22);
            LOCK();
            piVar19 = (int *)((longlong)plVar22 + 0xc);
            *piVar19 = *piVar19 + -1;
            UNLOCK();
            if (*piVar19 == 0) {
              (**(code **)(*plVar22 + 8))(plVar22);
            }
          }
        }
LAB_18006717a:
        plVar22 = local_328;
        if (local_328 != (longlong *)0x0) {
          LOCK();
          plVar15 = local_328 + 1;
          *(int *)plVar15 = (int)*plVar15 + -1;
          UNLOCK();
          if ((int)*plVar15 == 0) {
            (**(code **)*local_328)(local_328);
            LOCK();
            piVar19 = (int *)((longlong)plVar22 + 0xc);
            *piVar19 = *piVar19 + -1;
            UNLOCK();
            if (*piVar19 == 0) {
              (**(code **)(*local_328 + 8))();
            }
          }
        }
        piVar23 = (int *)((longlong)piVar23 + 1);
      } while ((longlong)piVar23 < (longlong)param_5);
      if (((local_3d0 != 0) || (local_3c0 != 0)) || (local_3b0 != 0)) {
        LOCK();
        local_3e4[1] = 0;
        UNLOCK();
        iVar24 = (int)local_3d0 + (int)local_3c0 + (int)local_3b0;
        auVar3._8_8_ = 0;
        auVar3._0_8_ = (longlong)iVar24;
        _Var14 = SUB168(ZEXT816(4) * auVar3,0);
        if (SUB168(ZEXT816(4) * auVar3,8) != 0) {
          _Var14 = 0xffffffffffffffff;
        }
        local_3e4[0] = iVar24;
        piVar23 = operator_new(_Var14);
        local_390 = piVar23;
        local_388 = (longlong *)piVar23;
        memset(piVar23,0,(longlong)iVar24 * 4);
        plVar22 = (longlong *)*local_3d8;
        piVar19 = piVar21;
        if (plVar22 != local_3d8) {
          local_380 = local_360;
          local_378 = 3;
          local_318 = local_3e4 + 1;
          local_310 = local_398;
          do {
            local_400 = piVar23 + (int)piVar19;
            piVar19 = (int *)(ulonglong)((int)piVar19 + 1);
            local_3f8 = &local_378;
            local_408 = local_3e4;
            local_410 = &local_318;
            local_418 = &local_3a8;
            local_420 = &local_3a0;
            local_428 = &local_208;
            plVar15 = (longlong *)FUN_180070e00(local_1c8);
            local_348 = (longlong *)0x0;
            plVar16 = operator_new(0x78);
            if (plVar16 == (longlong *)0x0) {
                    /* WARNING: Subroutine does not return */
              std::_Xbad_alloc();
            }
            *plVar16 = (longlong)
                       std::
                       _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CControlDelegate::*)(std::shared_ptr<CModuleNode>,std::basic_string<wchar_t,std::char_traits<wchar_t>,std::allocator<wchar_t>_>_const&___ptr64,neosmart::neosmart_event_t_*___ptr64,neosmart::neosmart_event_t_*___ptr64,std::atomic<int>*___ptr64,int,int&___ptr64,CControlDelegate::eImportExportType)___ptr64,int,CControlDelegate,std::shared_ptr<class_CModuleNode>,std::basic_string<wchar_t,struct_std::char_traits<wchar_t>,class_std::allocator<wchar_t>_>_const&___ptr64,neosmart::neosmart_event_t_*___ptr64,neosmart::neosmart_event_t_*___ptr64,std::atomic<int>*___ptr64,int,int&___ptr64,CControlDelegate::eImportExportType>,CControlDelegate*___ptr64_const,std::shared_ptr<CModuleNode>&___ptr64,std::basic_string<wchar_t,std::char_traits<wchar_t>,std::allocator<wchar_t>_>&___ptr64,neosmart::neosmart_event_t_*___ptr64&___ptr64,neosmart::neosmart_event_t_*___ptr64&___ptr64,std::atomic<int>*___ptr64,int&___ptr64,int&___ptr64,CControlDelegate::eImportExportType>,0>,std::allocator<std::_Func_class<int>_>,int>
                       ::vftable;
            plVar16[1] = *plVar15;
            local_388 = plVar16;
            local_368 = plVar16;
            FUN_180076ad0(plVar16 + 2,plVar15 + 1);
            plVar16[0xd] = plVar15[0xc];
            local_368 = local_360;
            local_348 = plVar16;
            if ((DAT_1802b3980 & 1) == 0) {
              DAT_1802b3980 = DAT_1802b3980 | 1;
              FUN_18015adb0();
              atexit(FUN_180202e30);
            }
            local_388 = (longlong *)local_2e0;
            local_2c8 = (longlong *)0x0;
            if (local_348 == (longlong *)0x0) {
              local_2c8 = (longlong *)0x0;
            }
            else {
              plVar15 = local_348;
              if (local_348 == local_360) {
                local_2c8 = (longlong *)(**(code **)(*local_348 + 8))(local_348,local_2e0);
                if (local_348 == (longlong *)0x0) goto LAB_180067439;
                (**(code **)(*local_348 + 0x20))
                          (local_348,
                           CONCAT71((int7)((ulonglong)local_360 >> 8),local_348 != local_360));
                plVar15 = local_2c8;
              }
              local_2c8 = plVar15;
              local_348 = (longlong *)0x0;
            }
LAB_180067439:
            FUN_1800fbd60(&DAT_1802b3a10,local_2e0);
            if (local_348 != (longlong *)0x0) {
              (**(code **)(*local_348 + 0x20))
                        (local_348,
                         CONCAT71((int7)((ulonglong)local_360 >> 8),local_348 != local_360));
              local_348 = (longlong *)0x0;
            }
            plVar15 = local_170;
            if (local_170 != (longlong *)0x0) {
              LOCK();
              plVar16 = local_170 + 1;
              *(int *)plVar16 = (int)*plVar16 + -1;
              UNLOCK();
              if ((int)*plVar16 == 0) {
                (**(code **)*local_170)(local_170);
                LOCK();
                piVar23 = (int *)((longlong)plVar15 + 0xc);
                *piVar23 = *piVar23 + -1;
                UNLOCK();
                if (*piVar23 == 0) {
                  (**(code **)(*plVar15 + 8))(plVar15);
                }
              }
            }
            if (7 < local_180) {
              operator_delete(local_198);
            }
            plVar22 = (longlong *)*plVar22;
            piVar23 = local_390;
            iVar24 = local_3e4[0];
          } while (plVar22 != local_3d8);
        }
        plVar16 = local_398;
        plVar15 = local_3c8;
        plVar22 = (longlong *)*local_3c8;
        if (plVar22 != local_3c8) {
          local_368 = local_228;
          local_374 = 3;
          local_2e8 = local_3e4 + 1;
          local_338 = local_398;
          local_380 = local_268;
          do {
            local_400 = piVar23 + (int)piVar19;
            piVar19 = (int *)(ulonglong)((int)piVar19 + 1);
            local_3f8 = &local_374;
            local_408 = local_3e4;
            local_410 = &local_2e8;
            local_418 = &local_3a8;
            local_420 = &local_3a0;
            local_428 = &local_208;
            uVar12 = FUN_180070f90(local_158);
            plVar17 = (longlong *)FUN_180071090(local_228,uVar12);
            local_340 = plVar17;
            if ((DAT_1802b3980 & 1) == 0) {
              DAT_1802b3980 = DAT_1802b3980 | 1;
              FUN_18015adb0();
              atexit(FUN_180202e30);
            }
            local_250 = 0;
            FUN_1800f3f70(local_268,plVar17);
            FUN_1800fbd60(&DAT_1802b3a10,local_268);
            plVar2 = (longlong *)plVar17[3];
            if (plVar2 != (longlong *)0x0) {
              (**(code **)(*plVar2 + 0x20))(plVar2,plVar2 != plVar17);
              plVar17[3] = 0;
            }
            plVar2 = (longlong *)plVar17[3];
            if (plVar2 != (longlong *)0x0) {
              (**(code **)(*plVar2 + 0x20))(plVar2,plVar2 != plVar17);
              plVar17[3] = 0;
            }
            FUN_180049380(local_150);
            plVar22 = (longlong *)*plVar22;
            piVar23 = local_390;
          } while (plVar22 != plVar15);
        }
        piVar23 = local_390;
        plVar15 = local_3b8;
        plVar22 = (longlong *)*local_3b8;
        if (plVar22 != local_3b8) {
          local_368 = local_248;
          local_370[0] = 3;
          local_308 = local_3e4 + 1;
          local_340 = plVar16;
          local_380 = local_2a0;
          do {
            local_400 = piVar23 + (int)piVar19;
            piVar19 = (int *)(ulonglong)((int)piVar19 + 1);
            local_3f8 = local_370;
            local_408 = local_3e4;
            local_410 = &local_308;
            local_418 = &local_3a8;
            local_420 = &local_3a0;
            local_428 = &local_208;
            uVar12 = FUN_180071120(local_e8);
            plVar16 = (longlong *)FUN_180071220(local_248,uVar12);
            local_338 = plVar16;
            if ((DAT_1802b3980 & 1) == 0) {
              DAT_1802b3980 = DAT_1802b3980 | 1;
              FUN_18015adb0();
              atexit(FUN_180202e30);
            }
            local_288 = 0;
            FUN_1800f3f70(local_2a0,plVar16);
            FUN_1800fbd60(&DAT_1802b3a10,local_2a0);
            plVar17 = (longlong *)plVar16[3];
            if (plVar17 != (longlong *)0x0) {
              (**(code **)(*plVar17 + 0x20))(plVar17,plVar17 != plVar16);
              plVar16[3] = 0;
            }
            plVar17 = (longlong *)plVar16[3];
            if (plVar17 != (longlong *)0x0) {
              (**(code **)(*plVar17 + 0x20))(plVar17,plVar17 != plVar16);
              plVar16[3] = 0;
            }
            FUN_180049380(local_e0);
            plVar22 = (longlong *)*plVar22;
          } while (plVar22 != plVar15);
        }
        iVar7 = FUN_1800da550(local_3a0,0xffffffff);
        if ((iVar7 != 0) && (cVar6 = FUN_18001dbc0(4), cVar6 != '\0')) {
          ppvVar18 = (HANDLE *)FUN_18008f870(local_1e8,iVar7);
          if ((HANDLE)0xf < ppvVar18[3]) {
            ppvVar18 = *ppvVar18;
          }
          uVar12 = FUN_18001db50();
          local_428 = (undefined2 *)CONCAT44(local_428._4_4_,0x1bf5);
          local_420 = ppvVar18;
          FUN_180015b40(uVar12,4,"[%s@%d] Wait for load threads to finish failed, error code=%s",
                        "CControlDelegate::ImportModuleDataFromSharedMem");
          if (0xf < local_1d0) {
            operator_delete(local_1e8[0]);
          }
        }
        iVar9 = FUN_1800da550(local_3a8,0);
        iVar7 = local_3e8;
        if ((iVar9 == 0) && (piVar19 = piVar23, 0 < iVar24)) {
          do {
            iVar7 = *piVar19;
            if (*piVar19 != 0) break;
            uVar20 = (int)piVar21 + 1;
            piVar21 = (int *)(ulonglong)uVar20;
            piVar19 = piVar19 + 1;
            iVar7 = local_3e8;
          } while ((int)uVar20 < iVar24);
        }
        BVar8 = QueryPerformanceFrequency(&local_320);
        dVar4 = 0.0;
        if ((BVar8 != 0) && (BVar8 = QueryPerformanceCounter(&local_2f0), dVar4 = 0.0, BVar8 != 0))
        {
          dVar4 = ((double)local_2f0.QuadPart / (double)local_320.QuadPart) *
                  (double)CONCAT44(uVar26,uVar25);
        }
        cVar6 = FUN_18001dbc0(2);
        if (cVar6 != '\0') {
          uVar12 = FUN_18001db50();
          local_428 = (undefined2 *)CONCAT44(local_428._4_4_,0x1c06);
          local_420 = (HANDLE *)(dVar4 - dVar5);
          FUN_180015b40(uVar12,2,"[%s@%d] [time]Loading module data used %.3f ms",
                        "CControlDelegate::ImportModuleDataFromSharedMem");
        }
        FUN_18001ee90(&local_3b8);
        operator_delete(local_3b8);
        FUN_18001ee90(&local_3c8);
        operator_delete(local_3c8);
        FUN_18001ee90(&local_3d8);
        operator_delete(local_3d8);
        param_1 = local_398;
        piVar21 = piVar23;
        goto LAB_180067d53;
      }
    }
LAB_180067b1f:
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      uVar12 = FUN_18001db50();
      local_428 = (undefined2 *)CONCAT44(local_428._4_4_,0x1bc8);
      FUN_180015b40(uVar12,4,"[%s@%d] Module node list is empty",
                    "CControlDelegate::ImportModuleDataFromSharedMem");
    }
    plVar22 = (longlong *)*local_3b8;
    *local_3b8 = (longlong)local_3b8;
    local_3b8[1] = (longlong)local_3b8;
    if (plVar22 != local_3b8) {
      do {
        plVar15 = (longlong *)*plVar22;
        plVar16 = (longlong *)plVar22[3];
        if (plVar16 != (longlong *)0x0) {
          LOCK();
          plVar17 = plVar16 + 1;
          lVar13 = *plVar17;
          *(int *)plVar17 = (int)*plVar17 + -1;
          UNLOCK();
          if ((int)lVar13 == 1) {
            (**(code **)*plVar16)(plVar16);
            LOCK();
            piVar23 = (int *)((longlong)plVar16 + 0xc);
            iVar24 = *piVar23;
            *piVar23 = *piVar23 + -1;
            UNLOCK();
            if (iVar24 == 1) {
              (**(code **)(*plVar16 + 8))(plVar16);
            }
          }
        }
        operator_delete(plVar22);
        plVar22 = plVar15;
      } while (plVar15 != local_3b8);
    }
    operator_delete(local_3b8);
    plVar22 = (longlong *)*local_3c8;
    *local_3c8 = (longlong)local_3c8;
    local_3c8[1] = (longlong)local_3c8;
    if (plVar22 != local_3c8) {
      do {
        plVar15 = (longlong *)*plVar22;
        plVar16 = (longlong *)plVar22[3];
        if (plVar16 != (longlong *)0x0) {
          LOCK();
          plVar17 = plVar16 + 1;
          lVar13 = *plVar17;
          *(int *)plVar17 = (int)*plVar17 + -1;
          UNLOCK();
          if ((int)lVar13 == 1) {
            (**(code **)*plVar16)(plVar16);
            LOCK();
            piVar23 = (int *)((longlong)plVar16 + 0xc);
            iVar24 = *piVar23;
            *piVar23 = *piVar23 + -1;
            UNLOCK();
            if (iVar24 == 1) {
              (**(code **)(*plVar16 + 8))(plVar16);
            }
          }
        }
        operator_delete(plVar22);
        plVar22 = plVar15;
      } while (plVar15 != local_3c8);
    }
    operator_delete(local_3c8);
    plVar22 = (longlong *)*local_3d8;
    *local_3d8 = (longlong)local_3d8;
    local_3d8[1] = (longlong)local_3d8;
    if (plVar22 != local_3d8) {
      do {
        plVar15 = (longlong *)*plVar22;
        plVar16 = (longlong *)plVar22[3];
        if (plVar16 != (longlong *)0x0) {
          LOCK();
          plVar17 = plVar16 + 1;
          lVar13 = *plVar17;
          *(int *)plVar17 = (int)*plVar17 + -1;
          UNLOCK();
          if ((int)lVar13 == 1) {
            (**(code **)*plVar16)(plVar16);
            LOCK();
            piVar23 = (int *)((longlong)plVar16 + 0xc);
            iVar24 = *piVar23;
            *piVar23 = *piVar23 + -1;
            UNLOCK();
            if (iVar24 == 1) {
              (**(code **)(*plVar16 + 8))(plVar16);
            }
          }
        }
        operator_delete(plVar22);
        plVar22 = plVar15;
      } while (plVar15 != local_3d8);
    }
    operator_delete(local_3d8);
    param_1 = local_398;
  }
LAB_180067d53:
  if ((local_3a0 != (HANDLE)0x0) && (BVar8 = CloseHandle(local_3a0), BVar8 == 0)) {
    GetLastError();
  }
  if ((local_3a8 != (HANDLE)0x0) && (BVar8 = CloseHandle(local_3a8), BVar8 == 0)) {
    GetLastError();
  }
  if (piVar21 != (int *)0x0) {
    operator_delete__(piVar21);
  }
LAB_180067da1:
  plVar22 = param_1 + 0xad;
  FUN_18006e690(plVar22,*(undefined8 *)(*plVar22 + 8));
  *(longlong *)(*plVar22 + 8) = *plVar22;
  *(longlong *)*plVar22 = *plVar22;
  *(longlong *)(*plVar22 + 0x10) = *plVar22;
  param_1[0xae] = 0;
  if (7 < local_1f0) {
    operator_delete((void *)CONCAT62(uStack_206,local_208));
  }
  return iVar7;
}

