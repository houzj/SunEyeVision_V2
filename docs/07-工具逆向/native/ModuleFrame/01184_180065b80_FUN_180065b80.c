
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180065b80(longlong *param_1,char *param_2,longlong param_3,int param_4)

{
  undefined4 uVar1;
  longlong *plVar2;
  undefined1 auVar3 [16];
  double dVar4;
  double dVar5;
  char cVar6;
  BOOL BVar7;
  int iVar8;
  int iVar9;
  DWORD DVar10;
  HANDLE pvVar11;
  undefined8 uVar12;
  longlong lVar13;
  __uint64 _Var14;
  int *piVar15;
  longlong *plVar16;
  longlong *plVar17;
  HANDLE *ppvVar18;
  int *piVar19;
  uint uVar20;
  longlong *plVar22;
  ulonglong uVar23;
  int iVar24;
  undefined8 extraout_XMM0_Qa;
  undefined8 extraout_XMM0_Qa_00;
  undefined8 extraout_XMM0_Qa_01;
  undefined8 extraout_XMM0_Qa_02;
  undefined8 extraout_XMM0_Qa_03;
  undefined8 extraout_XMM0_Qa_04;
  undefined4 uVar25;
  undefined4 uVar26;
  undefined1 auStack_4b8 [32];
  undefined2 *local_498;
  HANDLE *local_490;
  HANDLE *local_488;
  undefined4 **local_480;
  int *local_478;
  int *local_470;
  undefined1 *local_468;
  undefined4 *local_460;
  undefined1 local_458;
  undefined1 local_457;
  undefined1 local_456 [2];
  int local_454;
  int local_450;
  int *local_448;
  undefined4 local_440 [2];
  longlong *local_438;
  longlong local_430;
  longlong *local_428;
  longlong local_420;
  longlong *local_418;
  longlong local_410;
  HANDLE local_408;
  HANDLE local_400;
  longlong *local_3f8;
  longlong *local_3f0;
  longlong *local_3e8;
  undefined4 local_3e0;
  undefined4 local_3dc;
  undefined4 local_3d8 [2];
  longlong *local_3d0;
  longlong local_3c8 [3];
  longlong *local_3b0;
  longlong *local_3a8;
  longlong *local_3a0;
  longlong local_398;
  longlong *local_390;
  LARGE_INTEGER local_388;
  LARGE_INTEGER local_380;
  undefined4 *local_378;
  LARGE_INTEGER local_370;
  longlong *local_368;
  LARGE_INTEGER local_360;
  undefined4 *local_358;
  undefined4 *local_350;
  int local_348 [6];
  longlong *local_330;
  undefined1 local_328 [16];
  undefined8 local_318;
  undefined8 local_310;
  undefined1 local_308 [8];
  longlong *local_300;
  undefined1 local_2f8 [8];
  longlong *local_2f0;
  undefined8 local_2e8;
  longlong local_2e0 [3];
  undefined8 local_2c8;
  longlong local_2c0 [3];
  undefined8 local_2a8;
  undefined1 local_2a0 [8];
  longlong *local_298;
  longlong local_290 [4];
  longlong local_270 [4];
  undefined1 local_250;
  undefined7 uStack_24f;
  undefined8 local_240;
  ulonglong local_238;
  undefined2 local_230;
  undefined6 uStack_22e;
  undefined8 local_220;
  ulonglong local_218;
  void *local_210 [3];
  ulonglong local_1f8;
  void *local_1f0 [3];
  ulonglong local_1d8;
  undefined1 local_1c8 [48];
  void *local_198;
  ulonglong local_180;
  longlong *local_170;
  undefined1 local_158 [8];
  undefined1 local_150 [104];
  undefined1 local_e8 [8];
  undefined1 local_e0 [104];
  ulonglong local_78;
  ulonglong uVar21;
  
  local_2e8 = 0xfffffffffffffffe;
  local_78 = DAT_1802a6230 ^ (ulonglong)auStack_4b8;
  if ((param_2 == (char *)0x0) || (param_3 == 0)) {
    return -0x1fffffff;
  }
  uVar21 = 0;
  local_448 = (int *)0x0;
  local_3f0 = (longlong *)0x0;
  local_450 = 0;
  local_218 = 7;
  local_220 = 0;
  local_230 = 0;
  local_3f8 = param_1;
  local_3e8 = param_1;
  FUN_18003f2e0(&local_230,&DAT_18021eee0,0);
  local_238 = 0xf;
  local_240 = 0;
  local_250 = 0;
  if (*param_2 != '\0') {
    lVar13 = -1;
    do {
      lVar13 = lVar13 + 1;
    } while (param_2[lVar13] != '\0');
  }
  FUN_180006300(&local_250,param_2);
  dVar5 = 0.0;
  BVar7 = QueryPerformanceFrequency(&local_380);
  if ((BVar7 == 0) || (BVar7 = QueryPerformanceCounter(&local_370), BVar7 == 0)) {
    uVar25 = SUB84(DAT_18023a738,0);
    uVar26 = (undefined4)((ulonglong)DAT_18023a738 >> 0x20);
  }
  else {
    uVar25 = SUB84(DAT_18023a738,0);
    uVar26 = (undefined4)((ulonglong)DAT_18023a738 >> 0x20);
    dVar5 = ((double)local_370.QuadPart / (double)local_380.QuadPart) * DAT_18023a738;
  }
  pvVar11 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
  local_408 = pvVar11;
  local_400 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
  if ((pvVar11 == (HANDLE)0x0) || (local_400 == (HANDLE)0x0)) {
    iVar8 = -0x1ffffffe;
    cVar6 = FUN_18001dbc0(4);
    piVar15 = (int *)0x0;
    if (cVar6 != '\0') {
      DVar10 = GetLastError();
      uVar12 = FUN_18001db50();
      local_490 = (HANDLE *)CONCAT44(local_490._4_4_,DVar10);
      local_498 = (undefined2 *)CONCAT44(local_498._4_4_,0x1b11);
      FUN_180015b40(uVar12,4,"[%s@%d] Create event failed, sys error code=%d",
                    "CControlDelegate::ExportModuleDataToSharedMem");
    }
    goto LAB_180066c6e;
  }
  local_430 = 0;
  local_438 = (longlong *)FUN_18001f150();
  local_420 = 0;
  local_428 = (longlong *)FUN_18001f150(extraout_XMM0_Qa,0,0);
  local_410 = 0;
  local_418 = (longlong *)FUN_18001f150(extraout_XMM0_Qa_00,0,0);
  uVar23 = uVar21;
  if ((longlong)param_4 < 1) {
LAB_180066a13:
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      uVar12 = FUN_18001db50();
      local_498 = (undefined2 *)CONCAT44(local_498._4_4_,0x1b32);
      FUN_180015b40(uVar12,4,"[%s@%d] Module node list is empty",
                    "CControlDelegate::ExportModuleDataToSharedMem");
    }
    plVar22 = (longlong *)*local_418;
    *local_418 = (longlong)local_418;
    local_418[1] = (longlong)local_418;
    if (plVar22 != local_418) {
      do {
        plVar16 = (longlong *)*plVar22;
        plVar17 = (longlong *)plVar22[3];
        if (plVar17 != (longlong *)0x0) {
          LOCK();
          plVar2 = plVar17 + 1;
          lVar13 = *plVar2;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          if ((int)lVar13 == 1) {
            (**(code **)*plVar17)(plVar17);
            LOCK();
            piVar15 = (int *)((longlong)plVar17 + 0xc);
            iVar8 = *piVar15;
            *piVar15 = *piVar15 + -1;
            UNLOCK();
            if (iVar8 == 1) {
              (**(code **)(*plVar17 + 8))(plVar17);
            }
          }
        }
        operator_delete(plVar22);
        plVar22 = plVar16;
      } while (plVar16 != local_418);
    }
    operator_delete(local_418);
    plVar22 = (longlong *)*local_428;
    *local_428 = (longlong)local_428;
    local_428[1] = (longlong)local_428;
    if (plVar22 != local_428) {
      do {
        plVar16 = (longlong *)*plVar22;
        plVar17 = (longlong *)plVar22[3];
        if (plVar17 != (longlong *)0x0) {
          LOCK();
          plVar2 = plVar17 + 1;
          lVar13 = *plVar2;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          if ((int)lVar13 == 1) {
            (**(code **)*plVar17)(plVar17);
            LOCK();
            piVar15 = (int *)((longlong)plVar17 + 0xc);
            iVar8 = *piVar15;
            *piVar15 = *piVar15 + -1;
            UNLOCK();
            if (iVar8 == 1) {
              (**(code **)(*plVar17 + 8))(plVar17);
            }
          }
        }
        operator_delete(plVar22);
        plVar22 = plVar16;
      } while (plVar16 != local_428);
    }
    operator_delete(local_428);
    plVar22 = (longlong *)*local_438;
    *local_438 = (longlong)local_438;
    local_438[1] = (longlong)local_438;
    if (plVar22 != local_438) {
      do {
        plVar16 = (longlong *)*plVar22;
        plVar17 = (longlong *)plVar22[3];
        if (plVar17 != (longlong *)0x0) {
          LOCK();
          plVar2 = plVar17 + 1;
          lVar13 = *plVar2;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          if ((int)lVar13 == 1) {
            (**(code **)*plVar17)(plVar17);
            LOCK();
            piVar15 = (int *)((longlong)plVar17 + 0xc);
            iVar8 = *piVar15;
            *piVar15 = *piVar15 + -1;
            UNLOCK();
            if (iVar8 == 1) {
              (**(code **)(*plVar17 + 8))(plVar17);
            }
          }
        }
        operator_delete(plVar22);
        plVar22 = plVar16;
      } while (plVar16 != local_438);
    }
    operator_delete(local_438);
  }
  else {
    do {
      uVar1 = *(undefined4 *)(param_3 + uVar23 * 4);
      if ((DAT_1802b2888 & 1) == 0) {
        DAT_1802b2888 = DAT_1802b2888 | 1;
        FUN_180108350();
        atexit(thunk_FUN_180108610);
      }
      FUN_18010ab20(&DAT_1802b2890,&local_398,uVar1);
      iVar8 = *(int *)(local_398 + 0x30);
      if (iVar8 == 3) {
        if ((DAT_1802b2888 & 1) == 0) {
          DAT_1802b2888 = DAT_1802b2888 | 1;
          FUN_180108350();
          atexit(thunk_FUN_180108610);
        }
        uVar12 = FUN_18010aa90(&DAT_1802b2890,local_2f8,uVar1);
        plVar22 = local_438;
        lVar13 = FUN_180072ee0(extraout_XMM0_Qa_03,local_438,local_438[1],uVar12);
        if (local_430 == 0x7fffffffffffffe) {
          std::_Xlength_error("list<T> too long");
          goto LAB_180066a13;
        }
        local_430 = local_430 + 1;
        plVar22[1] = lVar13;
        **(longlong **)(lVar13 + 8) = lVar13;
        plVar22 = local_2f0;
LAB_180065fdf:
        if (plVar22 != (longlong *)0x0) {
          LOCK();
          plVar16 = plVar22 + 1;
          lVar13 = *plVar16;
          *(int *)plVar16 = (int)*plVar16 + -1;
          UNLOCK();
          if ((int)lVar13 == 1) {
            (**(code **)*plVar22)(plVar22);
            LOCK();
            piVar15 = (int *)((longlong)plVar22 + 0xc);
            iVar8 = *piVar15;
            *piVar15 = *piVar15 + -1;
            UNLOCK();
            if (iVar8 == 1) {
              (**(code **)(*plVar22 + 8))(plVar22);
            }
          }
        }
      }
      else {
        if (iVar8 == 4) {
          if ((DAT_1802b2888 & 1) == 0) {
            DAT_1802b2888 = DAT_1802b2888 | 1;
            FUN_180108350();
            atexit(thunk_FUN_180108610);
          }
          uVar12 = FUN_180110c70(&DAT_1802b2890,local_308,uVar1);
          plVar22 = local_428;
          lVar13 = FUN_180072ee0(extraout_XMM0_Qa_02,local_428,local_428[1],uVar12);
          if (local_420 != 0x7fffffffffffffe) {
            local_420 = local_420 + 1;
            plVar22[1] = lVar13;
            **(longlong **)(lVar13 + 8) = lVar13;
            plVar22 = local_300;
            goto LAB_180065fdf;
          }
LAB_18006606c:
          std::_Xlength_error("list<T> too long");
          break;
        }
        if (iVar8 == 5) {
          if ((DAT_1802b2888 & 1) == 0) {
            DAT_1802b2888 = DAT_1802b2888 | 1;
            FUN_180108350();
            atexit(thunk_FUN_180108610);
          }
          uVar12 = FUN_1801115d0(&DAT_1802b2890,local_2a0,uVar1);
          plVar22 = local_418;
          lVar13 = FUN_180072ee0(extraout_XMM0_Qa_01,local_418,local_418[1],uVar12);
          if (local_410 == 0x7fffffffffffffe) {
            std::_Xlength_error("list<T> too long");
            goto LAB_18006606c;
          }
          local_410 = local_410 + 1;
          plVar22[1] = lVar13;
          **(longlong **)(lVar13 + 8) = lVar13;
          plVar22 = local_298;
          goto LAB_180065fdf;
        }
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 != '\0') {
          uVar12 = FUN_18001db50();
          local_490 = (HANDLE *)CONCAT44(local_490._4_4_,uVar1);
          local_498 = (undefined2 *)CONCAT44(local_498._4_4_,0x1b2b);
          FUN_180015b40(uVar12,4,"[%s@%d] Unknown type, module id=%d",
                        "CControlDelegate::ExportModuleDataToSharedMem");
        }
      }
      plVar22 = local_390;
      if (local_390 != (longlong *)0x0) {
        LOCK();
        plVar16 = local_390 + 1;
        lVar13 = *plVar16;
        *(int *)plVar16 = (int)*plVar16 + -1;
        UNLOCK();
        if ((int)lVar13 == 1) {
          (**(code **)*local_390)(local_390);
          LOCK();
          piVar15 = (int *)((longlong)plVar22 + 0xc);
          iVar8 = *piVar15;
          *piVar15 = *piVar15 + -1;
          UNLOCK();
          if (iVar8 == 1) {
            (**(code **)(*local_390 + 8))();
          }
        }
      }
      uVar23 = uVar23 + 1;
    } while ((longlong)uVar23 < (longlong)param_4);
    if (((local_430 == 0) && (local_420 == 0)) && (local_410 == 0)) goto LAB_180066a13;
    LOCK();
    local_440[0] = 0;
    UNLOCK();
    iVar24 = (int)local_430 + (int)local_420 + (int)local_410;
    auVar3._8_8_ = 0;
    auVar3._0_8_ = (longlong)iVar24;
    _Var14 = SUB168(ZEXT816(4) * auVar3,0);
    if (SUB168(ZEXT816(4) * auVar3,8) != 0) {
      _Var14 = 0xffffffffffffffff;
    }
    local_454 = iVar24;
    piVar15 = operator_new(_Var14);
    local_448 = piVar15;
    local_3f0 = (longlong *)piVar15;
    memset(piVar15,0,(longlong)iVar24 * 4);
    plVar22 = (longlong *)*local_438;
    uVar23 = uVar21;
    if (plVar22 != local_438) {
      local_3e8 = local_3c8;
      local_3d8[0] = 8;
      local_456[0] = 1;
      local_350 = local_440;
      local_368 = local_3f8;
      do {
        local_470 = piVar15 + (int)uVar23;
        uVar23 = (ulonglong)((int)uVar23 + 1);
        local_460 = local_3d8;
        local_468 = local_456;
        local_478 = &local_454;
        local_480 = &local_350;
        local_488 = &local_400;
        local_490 = &local_408;
        local_498 = &local_230;
        plVar16 = (longlong *)FUN_1800713c0(local_1c8);
        local_3b0 = (longlong *)0x0;
        plVar17 = operator_new(0x78);
        if (plVar17 == (longlong *)0x0) {
                    /* WARNING: Subroutine does not return */
          std::_Xbad_alloc();
        }
        *plVar17 = (longlong)
                   std::
                   _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CControlDelegate::*)(std::shared_ptr<CModuleNode>,std::basic_string<wchar_t,std::char_traits<wchar_t>,std::allocator<wchar_t>_>_const&___ptr64,neosmart::neosmart_event_t_*___ptr64,neosmart::neosmart_event_t_*___ptr64,std::atomic<int>*___ptr64,int,int&___ptr64,bool,CControlDelegate::eImportExportType)___ptr64,int,CControlDelegate,std::shared_ptr<class_CModuleNode>,std::basic_string<wchar_t,struct_std::char_traits<wchar_t>,class_std::allocator<wchar_t>_>_const&___ptr64,neosmart::neosmart_event_t_*___ptr64,neosmart::neosmart_event_t_*___ptr64,std::atomic<int>*___ptr64,int,int&___ptr64,bool,CControlDelegate::eImportExportType>,CControlDelegate*___ptr64_const,std::shared_ptr<CModuleNode>&___ptr64,std::basic_string<wchar_t,std::char_traits<wchar_t>,std::allocator<wchar_t>_>&___ptr64,neosmart::neosmart_event_t_*___ptr64&___ptr64,neosmart::neosmart_event_t_*___ptr64&___ptr64,std::atomic<int>*___ptr64,int&___ptr64,int&___ptr64,bool,CControlDelegate::eImportExportType>,0>,std::allocator<std::_Func_class<int>_>,int>
                   ::vftable;
        plVar17[1] = *plVar16;
        local_3f0 = plVar17;
        local_3d0 = plVar17;
        FUN_180076b70(plVar17 + 2,plVar16 + 1);
        plVar17[0xd] = plVar16[0xc];
        local_3d0 = local_3c8;
        local_3b0 = plVar17;
        if ((DAT_1802b3980 & 1) == 0) {
          DAT_1802b3980 = DAT_1802b3980 | 1;
          FUN_18015adb0();
          atexit(FUN_180202e30);
        }
        local_3f0 = (longlong *)local_348;
        local_330 = (longlong *)0x0;
        if (local_3b0 == (longlong *)0x0) {
          local_330 = (longlong *)0x0;
        }
        else {
          plVar16 = local_3b0;
          if (local_3b0 == local_3c8) {
            local_330 = (longlong *)(**(code **)(*local_3b0 + 8))(local_3b0,local_348);
            if (local_3b0 == (longlong *)0x0) goto LAB_1800662f3;
            (**(code **)(*local_3b0 + 0x20))
                      (local_3b0,CONCAT71((int7)((ulonglong)local_3c8 >> 8),local_3b0 != local_3c8))
            ;
            plVar16 = local_330;
          }
          local_330 = plVar16;
          local_3b0 = (longlong *)0x0;
        }
LAB_1800662f3:
        FUN_1800fbd60(&DAT_1802b3a10,local_348);
        if (local_3b0 != (longlong *)0x0) {
          (**(code **)(*local_3b0 + 0x20))
                    (local_3b0,CONCAT71((int7)((ulonglong)local_3c8 >> 8),local_3b0 != local_3c8));
          local_3b0 = (longlong *)0x0;
        }
        plVar16 = local_170;
        if (local_170 != (longlong *)0x0) {
          LOCK();
          plVar17 = local_170 + 1;
          lVar13 = *plVar17;
          *(int *)plVar17 = (int)*plVar17 + -1;
          UNLOCK();
          if ((int)lVar13 == 1) {
            (**(code **)*local_170)(local_170);
            LOCK();
            piVar15 = (int *)((longlong)plVar16 + 0xc);
            iVar8 = *piVar15;
            *piVar15 = *piVar15 + -1;
            UNLOCK();
            if (iVar8 == 1) {
              (**(code **)(*plVar16 + 8))(plVar16);
            }
          }
        }
        if (7 < local_180) {
          operator_delete(local_198);
        }
        plVar22 = (longlong *)*plVar22;
        piVar15 = local_448;
        iVar24 = local_454;
      } while (plVar22 != local_438);
    }
    plVar16 = local_428;
    plVar22 = (longlong *)*local_428;
    if (plVar22 != local_428) {
      local_3d0 = local_270;
      local_3e0 = 8;
      local_457 = 1;
      local_378 = local_440;
      local_3a0 = local_3f8;
      local_3e8 = local_2e0;
      do {
        local_470 = piVar15 + (int)uVar23;
        uVar23 = (ulonglong)((int)uVar23 + 1);
        local_460 = &local_3e0;
        local_468 = &local_457;
        local_478 = &local_454;
        local_480 = &local_378;
        local_488 = &local_400;
        local_490 = &local_408;
        local_498 = &local_230;
        uVar12 = FUN_1800714f0(local_158);
        plVar17 = (longlong *)FUN_180071a50(local_270,uVar12);
        local_3a8 = plVar17;
        if ((DAT_1802b3980 & 1) == 0) {
          DAT_1802b3980 = DAT_1802b3980 | 1;
          FUN_18015adb0();
          atexit(FUN_180202e30);
        }
        local_2c8 = 0;
        FUN_1800f3f70(local_2e0,plVar17);
        FUN_1800fbd60(&DAT_1802b3a10,local_2e0);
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
        piVar15 = local_448;
      } while (plVar22 != plVar16);
    }
    plVar16 = local_418;
    plVar22 = (longlong *)*local_418;
    if (plVar22 != local_418) {
      local_3d0 = local_290;
      local_3dc = 8;
      local_458 = 1;
      local_358 = local_440;
      local_3a8 = local_3f8;
      local_3e8 = local_2c0;
      do {
        local_470 = local_448 + (int)uVar23;
        uVar23 = (ulonglong)((int)uVar23 + 1);
        local_460 = &local_3dc;
        local_468 = &local_458;
        local_478 = &local_454;
        local_480 = &local_358;
        local_488 = &local_400;
        local_490 = &local_408;
        local_498 = &local_230;
        uVar12 = FUN_180071620(local_e8);
        plVar17 = (longlong *)FUN_180071ae0(local_290,uVar12);
        local_3a0 = plVar17;
        if ((DAT_1802b3980 & 1) == 0) {
          DAT_1802b3980 = DAT_1802b3980 | 1;
          FUN_18015adb0();
          atexit(FUN_180202e30);
        }
        local_2a8 = 0;
        FUN_1800f3f70(local_2c0,plVar17);
        FUN_1800fbd60(&DAT_1802b3a10,local_2c0);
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
        FUN_180049380(local_e0);
        plVar22 = (longlong *)*plVar22;
      } while (plVar22 != plVar16);
    }
    iVar8 = FUN_1800da550(local_408,0xffffffff);
    if ((iVar8 != 0) && (cVar6 = FUN_18001dbc0(4), cVar6 != '\0')) {
      ppvVar18 = (HANDLE *)FUN_18008f870(local_210,iVar8);
      if ((HANDLE)0xf < ppvVar18[3]) {
        ppvVar18 = *ppvVar18;
      }
      uVar12 = FUN_18001db50();
      local_498 = (undefined2 *)CONCAT44(local_498._4_4_,0x1b5f);
      local_490 = ppvVar18;
      FUN_180015b40(uVar12,4,"[%s@%d] Wait for save threads to finish failed, error code=%s",
                    "CControlDelegate::ExportModuleDataToSharedMem");
      if (0xf < local_1f8) {
        operator_delete(local_210[0]);
      }
    }
    iVar9 = FUN_1800da550(local_400,0);
    piVar15 = local_448;
    iVar8 = local_450;
    if (iVar9 == 0) {
      piVar19 = local_448;
      if (iVar24 < 1) {
        iVar8 = 0;
      }
      else {
        do {
          iVar8 = *piVar19;
          if (*piVar19 != 0) break;
          uVar20 = (int)uVar21 + 1;
          uVar21 = (ulonglong)uVar20;
          piVar19 = piVar19 + 1;
          iVar8 = local_450;
        } while ((int)uVar20 < iVar24);
      }
    }
    BVar7 = QueryPerformanceFrequency(&local_388);
    dVar4 = 0.0;
    if ((BVar7 != 0) && (BVar7 = QueryPerformanceCounter(&local_360), dVar4 = 0.0, BVar7 != 0)) {
      dVar4 = ((double)local_360.QuadPart / (double)local_388.QuadPart) *
              (double)CONCAT44(uVar26,uVar25);
    }
    cVar6 = FUN_18001dbc0(2);
    if (cVar6 != '\0') {
      uVar12 = FUN_18001db50();
      local_498 = (undefined2 *)CONCAT44(local_498._4_4_,0x1b70);
      local_490 = (HANDLE *)(dVar4 - dVar5);
      FUN_180015b40(uVar12,2,"[%s@%d] [time]Export module data used %.3f ms",
                    "CControlDelegate::ExportModuleDataToSharedMem");
    }
    FUN_18001ee90(&local_418);
    operator_delete(local_418);
    FUN_18001ee90(&local_428);
    operator_delete(local_428);
    FUN_18001ee90(&local_438);
    operator_delete(local_438);
    param_1 = local_3f8;
    if (iVar8 != 0) goto LAB_180066c6e;
  }
  local_310 = 0xf;
  local_318 = 0;
  local_328[0] = 0;
  FUN_180006470(local_328,&local_250,0,0xffffffffffffffff);
  uVar12 = FUN_1800daaf0(local_1f0,local_328,DAT_1802a66c4 == 1);
  iVar8 = FUN_180051de0(extraout_XMM0_Qa_04,uVar12,param_1 + 0xac);
  piVar15 = local_448;
  if (7 < local_1d8) {
    operator_delete(local_1f0[0]);
    piVar15 = local_448;
  }
LAB_180066c6e:
  if ((local_408 != (HANDLE)0x0) && (BVar7 = CloseHandle(local_408), BVar7 == 0)) {
    GetLastError();
  }
  if ((local_400 != (HANDLE)0x0) && (BVar7 = CloseHandle(local_400), BVar7 == 0)) {
    GetLastError();
  }
  if (piVar15 != (int *)0x0) {
    operator_delete__(piVar15);
  }
  plVar22 = param_1 + 0xad;
  FUN_18006e690(plVar22,*(undefined8 *)(*plVar22 + 8));
  *(longlong *)(*plVar22 + 8) = *plVar22;
  *(longlong *)*plVar22 = *plVar22;
  *(longlong *)(*plVar22 + 0x10) = *plVar22;
  param_1[0xae] = 0;
  if (0xf < local_238) {
    operator_delete((void *)CONCAT71(uStack_24f,local_250));
  }
  local_238 = 0xf;
  local_240 = 0;
  local_250 = 0;
  if (7 < local_218) {
    operator_delete((void *)CONCAT62(uStack_22e,local_230));
  }
  return iVar8;
}

