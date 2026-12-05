
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined4 FUN_180114880(longlong param_1,longlong *param_2,uint param_3)

{
  int *piVar1;
  longlong *plVar2;
  int iVar3;
  int iVar4;
  longlong *plVar5;
  undefined1 auVar6 [16];
  undefined4 uVar7;
  undefined4 uVar8;
  undefined8 uVar9;
  undefined4 *puVar10;
  DWORD DVar11;
  DWORD DVar12;
  BOOL BVar13;
  __uint64 _Var14;
  undefined4 *puVar15;
  undefined8 *puVar16;
  longlong *plVar17;
  undefined8 *puVar18;
  undefined4 *_Dst;
  undefined8 *puVar19;
  longlong lVar20;
  undefined8 *puVar21;
  longlong lVar22;
  ulonglong uVar23;
  HANDLE hObject;
  char *_DstBuf;
  ulonglong uVar24;
  ulonglong uVar25;
  undefined4 uVar26;
  uint uVar27;
  ulonglong uVar28;
  ulonglong uVar29;
  undefined1 auStack_518 [32];
  undefined4 *local_4f8;
  undefined8 *local_4f0;
  undefined4 local_4e8;
  longlong *local_4e0;
  HANDLE local_4d8;
  void *local_4d0;
  undefined4 local_4c8 [2];
  undefined4 *local_4c0;
  void *local_4b8;
  undefined4 *local_4b0;
  ulonglong local_4a8;
  uint local_4a0;
  longlong *local_498;
  longlong local_490 [3];
  longlong *local_478;
  longlong local_470;
  longlong *local_468;
  undefined1 local_460 [24];
  longlong *local_448;
  undefined1 *local_440;
  undefined8 local_438;
  longlong *local_430;
  longlong *local_428;
  code *local_418;
  void *local_410;
  HANDLE local_408;
  HANDLE local_400;
  undefined4 local_3f8;
  undefined4 *local_3f0;
  undefined8 local_3e8 [110];
  longlong local_78;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_438 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_518;
  uVar23 = (ulonglong)(int)param_3;
  uVar24 = 0;
  DVar12 = 0;
  local_4e8 = 0;
  local_4d0 = (void *)0x0;
  local_4b0 = (undefined4 *)0x0;
  auVar6._8_8_ = 0;
  auVar6._0_8_ = uVar23;
  _Var14 = SUB168(ZEXT816(4) * auVar6,0);
  if (SUB168(ZEXT816(4) * auVar6,8) != 0) {
    _Var14 = 0xffffffffffffffff;
  }
  local_4e0 = param_2;
  local_4a8 = uVar23;
  local_4a0 = param_3;
  local_498 = param_2;
  local_4d0 = operator_new(_Var14);
  local_4b8 = local_4d0;
  memset(local_4d0,0,uVar23 * 4);
  puVar15 = operator_new(0xe588);
  local_4c0 = puVar15;
  local_4b0 = puVar15;
  memset(puVar15,0,0xe588);
  local_4d0 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
  local_4d8 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
  if ((local_4d0 == (HANDLE)0x0) || (local_4d8 == (HANDLE)0x0)) {
    uVar26 = 0xe0000002;
    local_4e8 = 0xe0000002;
    *puVar15 = 0xe0000002;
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
    plVar17 = DAT_1802b2240;
    lVar20 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar20 == 0) {
      hObject = local_4d8;
      if (plVar17 != (longlong *)0x0) {
        LOCK();
        plVar5 = plVar17 + 1;
        *(int *)plVar5 = (int)*plVar5 + -1;
        UNLOCK();
        if ((int)*plVar5 == 0) {
          (**(code **)*plVar17)(plVar17);
          LOCK();
          piVar1 = (int *)((longlong)plVar17 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          hObject = local_4d8;
          if (*piVar1 == 0) {
            (**(code **)(*plVar17 + 8))(plVar17);
            hObject = local_4d8;
          }
        }
      }
    }
    else {
      iVar4 = *(int *)(lVar20 + 0x40);
      if (plVar17 != (longlong *)0x0) {
        LOCK();
        plVar5 = plVar17 + 1;
        *(int *)plVar5 = (int)*plVar5 + -1;
        UNLOCK();
        if ((int)*plVar5 == 0) {
          (**(code **)*plVar17)(plVar17);
          LOCK();
          piVar1 = (int *)((longlong)plVar17 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar17 + 8))(plVar17);
          }
        }
      }
      hObject = local_4d8;
      if (iVar4 < 5) {
        DVar12 = GetLastError();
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
        local_4f0 = (undefined8 *)CONCAT44(local_4f0._4_4_,DVar12);
        local_4f8 = (undefined4 *)CONCAT44(local_4f8._4_4_,0x980);
        FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] Create event failed, sys error code=%d",
                      "CTopoDataMgr::BatchAddModuleParallel");
        hObject = local_4d8;
      }
    }
    goto LAB_180115177;
  }
  LOCK();
  local_4c8[0] = 0;
  UNLOCK();
  uVar29 = uVar23;
  if (0 < (int)param_3) {
    local_430 = local_490;
    uVar25 = uVar24;
    uVar28 = uVar24;
    do {
      local_410 = (void *)((longlong)local_4b8 + (longlong)(int)uVar25 * 4);
      local_418 = FUN_180115500;
      local_408 = local_4d0;
      local_3f8 = (undefined4)uVar23;
      local_3f0 = local_4c8;
      lVar20 = 6;
      puVar19 = local_3e8;
      puVar18 = (undefined8 *)(*param_2 + uVar28);
      do {
        puVar21 = puVar18;
        puVar16 = puVar19;
        uVar9 = puVar21[1];
        *puVar16 = *puVar21;
        puVar16[1] = uVar9;
        uVar9 = puVar21[3];
        puVar16[2] = puVar21[2];
        puVar16[3] = uVar9;
        uVar9 = puVar21[5];
        puVar16[4] = puVar21[4];
        puVar16[5] = uVar9;
        uVar9 = puVar21[7];
        puVar16[6] = puVar21[6];
        puVar16[7] = uVar9;
        uVar9 = puVar21[9];
        puVar16[8] = puVar21[8];
        puVar16[9] = uVar9;
        uVar9 = puVar21[0xb];
        puVar16[10] = puVar21[10];
        puVar16[0xb] = uVar9;
        uVar9 = puVar21[0xd];
        puVar16[0xc] = puVar21[0xc];
        puVar16[0xd] = uVar9;
        uVar9 = puVar21[0xf];
        puVar16[0xe] = puVar21[0xe];
        puVar16[0xf] = uVar9;
        lVar20 = lVar20 + -1;
        puVar19 = puVar16 + 0x10;
        puVar18 = puVar21 + 0x10;
      } while (lVar20 != 0);
      uVar9 = puVar21[0x11];
      puVar16[0x10] = puVar21[0x10];
      puVar16[0x11] = uVar9;
      uVar9 = puVar21[0x13];
      puVar16[0x12] = puVar21[0x12];
      puVar16[0x13] = uVar9;
      uVar9 = puVar21[0x15];
      puVar16[0x14] = puVar21[0x14];
      puVar16[0x15] = uVar9;
      uVar9 = puVar21[0x17];
      puVar16[0x16] = puVar21[0x16];
      puVar16[0x17] = uVar9;
      uVar9 = puVar21[0x19];
      puVar16[0x18] = puVar21[0x18];
      puVar16[0x19] = uVar9;
      uVar26 = *(undefined4 *)((longlong)puVar21 + 0xd4);
      uVar7 = *(undefined4 *)(puVar21 + 0x1b);
      uVar8 = *(undefined4 *)((longlong)puVar21 + 0xdc);
      *(undefined4 *)(puVar16 + 0x1a) = *(undefined4 *)(puVar21 + 0x1a);
      *(undefined4 *)((longlong)puVar16 + 0xd4) = uVar26;
      *(undefined4 *)(puVar16 + 0x1b) = uVar7;
      *(undefined4 *)((longlong)puVar16 + 0xdc) = uVar8;
      uVar9 = puVar21[0x1d];
      puVar16[0x1c] = puVar21[0x1c];
      puVar16[0x1d] = uVar9;
      local_478 = (longlong *)0x0;
      local_400 = local_4d8;
      local_78 = param_1;
      plVar17 = operator_new(0x3b8);
      if (plVar17 == (longlong *)0x0) {
                    /* WARNING: Subroutine does not return */
        std::_Xbad_alloc();
      }
      *plVar17 = (longlong)
                 std::
                 _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CTopoDataMgr::*)(ADD_MODULE_PARAM_EX_const&___ptr64,std::atomic<int>*___ptr64,int,neosmart::neosmart_event_t_*___ptr64,neosmart::neosmart_event_t_*___ptr64,int&___ptr64)___ptr64,int,CTopoDataMgr,ADD_MODULE_PARAM_EX_const&___ptr64,std::atomic<int>*___ptr64,int,neosmart::neosmart_event_t_*___ptr64,neosmart::neosmart_event_t_*___ptr64,int&___ptr64>,CTopoDataMgr*___ptr64_const,ADD_MODULE_PARAM_EX_const&___ptr64,std::atomic<int>*___ptr64,int&___ptr64,neosmart::neosmart_event_t_*___ptr64&___ptr64,neosmart::neosmart_event_t_*___ptr64&___ptr64,std::reference_wrapper<int>_>,0>,std::allocator<std::_Func_class<int>_>,int>
                 ::vftable;
      plVar17[1] = (longlong)FUN_180115500;
      FUN_18011d3d0(plVar17 + 2,&local_410);
      plVar17[0x75] = param_1;
      local_428 = local_490;
      local_478 = plVar17;
      if ((DAT_1802b3980 & 1) == 0) {
        DAT_1802b3980 = DAT_1802b3980 | 1;
        FUN_18015adb0();
        atexit(FUN_180202e30);
      }
      local_440 = local_460;
      local_448 = (longlong *)0x0;
      if (local_478 == (longlong *)0x0) {
        local_448 = (longlong *)0x0;
      }
      else {
        plVar17 = local_478;
        if (local_478 == local_490) {
          local_448 = (longlong *)(**(code **)(*local_478 + 8))(local_478,local_460);
          if (local_478 == (longlong *)0x0) goto LAB_180114bc0;
          (**(code **)(*local_478 + 0x20))
                    (local_478,CONCAT71((int7)((ulonglong)local_490 >> 8),local_478 != local_490));
          plVar17 = local_448;
        }
        local_448 = plVar17;
        local_478 = (longlong *)0x0;
      }
LAB_180114bc0:
      FUN_1800fbd60(&DAT_1802b3a10);
      if (local_478 != (longlong *)0x0) {
        (**(code **)(*local_478 + 0x20))();
      }
      uVar27 = (int)uVar25 + 1;
      uVar25 = (ulonglong)uVar27;
      uVar28 = uVar28 + 0x570;
      uVar23 = (ulonglong)local_4a0;
      param_2 = local_4e0;
      uVar29 = local_4a8;
    } while ((int)uVar27 < (int)local_4a0);
  }
  DVar11 = WaitForSingleObject(local_4d0,0xffffffff);
  if ((DVar11 & 0xffffff7f) != 0) {
    if (DVar11 == 0x102) {
      DVar11 = 0x102;
    }
    else {
      DVar11 = GetLastError();
      if (DVar11 == 0) goto LAB_180114db7;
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
    plVar17 = DAT_1802b2240;
    lVar20 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar20 == 0) {
      if (plVar17 != (longlong *)0x0) {
        LOCK();
        plVar5 = plVar17 + 1;
        *(int *)plVar5 = (int)*plVar5 + -1;
        UNLOCK();
        if ((int)*plVar5 == 0) {
          (**(code **)*plVar17)(plVar17);
          LOCK();
          piVar1 = (int *)((longlong)plVar17 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar17 + 8))(plVar17);
          }
        }
      }
    }
    else {
      iVar4 = *(int *)(lVar20 + 0x40);
      if (plVar17 != (longlong *)0x0) {
        LOCK();
        plVar5 = plVar17 + 1;
        *(int *)plVar5 = (int)*plVar5 + -1;
        UNLOCK();
        if ((int)*plVar5 == 0) {
          (**(code **)*plVar17)(plVar17);
          LOCK();
          piVar1 = (int *)((longlong)plVar17 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar17 + 8))(plVar17);
          }
        }
      }
      if (iVar4 < 5) {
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
        local_4f0 = (undefined8 *)CONCAT44(local_4f0._4_4_,DVar11);
        local_4f8 = (undefined4 *)CONCAT44(local_4f8._4_4_,0x98e);
        FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] Wait for finish event failed, error code=%d",
                      "CTopoDataMgr::BatchAddModuleParallel");
      }
    }
  }
LAB_180114db7:
  puVar15 = local_4c0;
  hObject = local_4d8;
  *local_4c0 = 0;
  DVar11 = WaitForSingleObject(local_4d8,0);
  if ((DVar11 & 0xffffff7f) == 0) {
LAB_180114deb:
    if ((DVar12 == 0) && (uVar23 = uVar24, uVar25 = uVar24, 0 < (longlong)uVar29)) {
      do {
        if (*(int *)((longlong)local_4b8 + uVar23 * 4) != 0) {
          lVar22 = *local_4e0 + uVar25;
          iVar4 = puVar15[1];
          lVar20 = (longlong)iVar4;
          if (iVar4 < 0x80) {
            puVar15[1] = iVar4 + 1;
            puVar15[lVar20 * 0x72 + 2] = *(undefined4 *)((longlong)local_4b8 + uVar23 * 4);
            puVar15[lVar20 * 0x72 + 3] = *(undefined4 *)(lVar22 + 4);
            uVar9 = *(undefined8 *)(lVar22 + 0x10);
            *(undefined8 *)(puVar15 + lVar20 * 0x72 + 4) = *(undefined8 *)(lVar22 + 8);
            *(undefined8 *)((longlong)(puVar15 + lVar20 * 0x72 + 4) + 8) = uVar9;
            uVar9 = *(undefined8 *)(lVar22 + 0x20);
            *(undefined8 *)(puVar15 + lVar20 * 0x72 + 8) = *(undefined8 *)(lVar22 + 0x18);
            *(undefined8 *)((longlong)(puVar15 + lVar20 * 0x72 + 8) + 8) = uVar9;
            uVar9 = *(undefined8 *)(lVar22 + 0x30);
            *(undefined8 *)(puVar15 + lVar20 * 0x72 + 0xc) = *(undefined8 *)(lVar22 + 0x28);
            *(undefined8 *)((longlong)(puVar15 + lVar20 * 0x72 + 0xc) + 8) = uVar9;
            uVar9 = *(undefined8 *)(lVar22 + 0x40);
            *(undefined8 *)(puVar15 + lVar20 * 0x72 + 0x10) = *(undefined8 *)(lVar22 + 0x38);
            *(undefined8 *)((longlong)(puVar15 + lVar20 * 0x72 + 0x10) + 8) = uVar9;
            puVar19 = (undefined8 *)(lVar22 + 0x70);
            lVar22 = 2;
            puVar18 = (undefined8 *)(puVar15 + lVar20 * 0x72 + 0x14);
            do {
              uVar9 = puVar19[1];
              *puVar18 = *puVar19;
              puVar18[1] = uVar9;
              uVar9 = puVar19[3];
              puVar18[2] = puVar19[2];
              puVar18[3] = uVar9;
              uVar9 = puVar19[5];
              puVar18[4] = puVar19[4];
              puVar18[5] = uVar9;
              uVar9 = puVar19[7];
              puVar18[6] = puVar19[6];
              puVar18[7] = uVar9;
              uVar9 = puVar19[9];
              puVar18[8] = puVar19[8];
              puVar18[9] = uVar9;
              uVar9 = puVar19[0xb];
              puVar18[10] = puVar19[10];
              puVar18[0xb] = uVar9;
              uVar26 = *(undefined4 *)((longlong)puVar19 + 100);
              uVar7 = *(undefined4 *)(puVar19 + 0xd);
              uVar8 = *(undefined4 *)((longlong)puVar19 + 0x6c);
              *(undefined4 *)(puVar18 + 0xc) = *(undefined4 *)(puVar19 + 0xc);
              *(undefined4 *)((longlong)puVar18 + 100) = uVar26;
              *(undefined4 *)(puVar18 + 0xd) = uVar7;
              *(undefined4 *)((longlong)puVar18 + 0x6c) = uVar8;
              uVar26 = *(undefined4 *)((longlong)puVar19 + 0x74);
              uVar7 = *(undefined4 *)(puVar19 + 0xf);
              uVar8 = *(undefined4 *)((longlong)puVar19 + 0x7c);
              *(undefined4 *)(puVar18 + 0xe) = *(undefined4 *)(puVar19 + 0xe);
              *(undefined4 *)((longlong)puVar18 + 0x74) = uVar26;
              *(undefined4 *)(puVar18 + 0xf) = uVar7;
              *(undefined4 *)((longlong)puVar18 + 0x7c) = uVar8;
              puVar19 = puVar19 + 0x10;
              lVar22 = lVar22 + -1;
              puVar18 = puVar18 + 0x10;
            } while (lVar22 != 0);
          }
        }
        uVar23 = uVar23 + 1;
        uVar25 = uVar25 + 0x570;
      } while ((longlong)uVar23 < (longlong)uVar29);
    }
  }
  else if (DVar11 != 0x102) {
    DVar12 = GetLastError();
    goto LAB_180114deb;
  }
  uVar23 = uVar24;
  uVar26 = local_4e8;
  if (0 < (longlong)uVar29) {
    do {
      lVar20 = *local_4e0;
      FUN_1801131b0(param_1,*(undefined4 *)(lVar20 + uVar23));
      uVar26 = *(undefined4 *)(lVar20 + 4 + uVar23);
      plVar17 = *(longlong **)(param_1 + 0x100);
      if (plVar17 != *(longlong **)(param_1 + 0x108)) {
        do {
          plVar5 = (longlong *)*plVar17;
          if (plVar5 != (longlong *)0x0) {
            (**(code **)(*plVar5 + 0x10))(plVar5,uVar26);
          }
          plVar17 = plVar17 + 1;
        } while (plVar17 != *(longlong **)(param_1 + 0x108));
      }
      lVar22 = *local_4e0;
      FUN_18010aa90(param_1,&local_470,*(undefined4 *)(lVar20 + 4 + uVar23));
      plVar17 = local_468;
      if (local_470 != 0) {
        *(bool *)(local_470 + 0x80) = *(char *)(lVar22 + 0x371 + uVar23) != '\0';
        *(bool *)(local_470 + 0x82) = *(char *)(lVar22 + 0x370 + uVar23) != '\0';
      }
      if (local_468 != (longlong *)0x0) {
        LOCK();
        plVar5 = local_468 + 1;
        *(int *)plVar5 = (int)*plVar5 + -1;
        UNLOCK();
        if ((int)*plVar5 == 0) {
          (**(code **)*local_468)(local_468);
          LOCK();
          piVar1 = (int *)((longlong)plVar17 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_468 + 8))();
          }
        }
      }
      local_4a8 = local_4a8 - 1;
      uVar23 = uVar23 + 0x570;
    } while (local_4a8 != 0);
    local_4a8 = 0;
    hObject = local_4d8;
    puVar15 = local_4c0;
    uVar26 = local_4e8;
  }
LAB_180115177:
  if ((local_4d0 != (HANDLE)0x0) && (BVar13 = CloseHandle(local_4d0), BVar13 == 0)) {
    GetLastError();
  }
  if ((hObject != (HANDLE)0x0) && (BVar13 = CloseHandle(hObject), BVar13 == 0)) {
    GetLastError();
  }
  if (local_4b8 != (void *)0x0) {
    operator_delete__(local_4b8);
  }
  if (DAT_1802a66bc < 5) {
    _Dst = operator_new(0x6588);
    memset(_Dst,0,0x6588);
    puVar10 = local_4c0;
    *_Dst = *puVar15;
    _Dst[1] = puVar15[1];
    if (0 < (int)local_4c0[1]) {
      _DstBuf = (char *)(_Dst + 4);
      puVar15 = local_4c0 + 0x14;
      do {
        *(undefined4 *)(_DstBuf + -4) = puVar15[-0x11];
        *(undefined4 *)(_DstBuf + -8) = puVar15[-0x12];
        local_4f8 = puVar15;
        _snprintf_s(_DstBuf,0x40,0xffffffffffffffff,"%s");
        uVar27 = (int)uVar24 + 1;
        uVar24 = (ulonglong)uVar27;
        puVar15 = puVar15 + 0x72;
        _DstBuf = _DstBuf + 200;
      } while ((int)uVar27 < (int)puVar10[1]);
    }
    if (PTR_FUN_1802a6258 != (undefined *)0x0) {
      (*(code *)PTR_FUN_1802a6258)(9,_Dst,DAT_1802b2180);
    }
    operator_delete(_Dst);
    puVar15 = local_4c0;
    uVar26 = local_4e8;
  }
  else if (PTR_FUN_1802a6258 != (undefined *)0x0) {
    (*(code *)PTR_FUN_1802a6258)(9,puVar15,DAT_1802b2180);
  }
  plVar17 = local_4e0;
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
  plVar5 = DAT_1802b2240;
  lVar20 = DAT_1802b2238;
  if (DAT_1802b2240 != (longlong *)0x0) {
    LOCK();
    *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
    UNLOCK();
  }
  if (lVar20 == 0) {
    if (plVar5 != (longlong *)0x0) {
      LOCK();
      plVar2 = plVar5 + 1;
      lVar20 = *plVar2;
      *(int *)plVar2 = (int)*plVar2 + -1;
      UNLOCK();
      if ((int)lVar20 == 1) {
        (**(code **)*plVar5)(plVar5);
        LOCK();
        piVar1 = (int *)((longlong)plVar5 + 0xc);
        iVar4 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar4 == 1) {
          (**(code **)(*plVar5 + 8))(plVar5);
        }
      }
    }
  }
  else {
    iVar4 = *(int *)(lVar20 + 0x40);
    if (plVar5 != (longlong *)0x0) {
      LOCK();
      plVar2 = plVar5 + 1;
      lVar20 = *plVar2;
      *(int *)plVar2 = (int)*plVar2 + -1;
      UNLOCK();
      if ((int)lVar20 == 1) {
        (**(code **)*plVar5)(plVar5);
        LOCK();
        piVar1 = (int *)((longlong)plVar5 + 0xc);
        iVar3 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar3 == 1) {
          (**(code **)(*plVar5 + 8))(plVar5);
        }
      }
    }
    if (iVar4 < 3) {
      puVar19 = (undefined8 *)FUN_18008f870(local_68,uVar26);
      if (0xf < (ulonglong)puVar19[3]) {
        puVar19 = (undefined8 *)*puVar19;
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
      local_4f8 = (undefined4 *)CONCAT44(local_4f8._4_4_,0x9f9);
      local_4f0 = puVar19;
      FUN_180015b40(&DAT_1802b2230,2,
                    "[%s@%d] Event callback, batch adding module finished, error code: %s",
                    "CTopoDataMgr::BatchAddModuleParallel");
      if (0xf < local_50) {
        operator_delete(local_68[0]);
      }
    }
  }
  operator_delete(puVar15);
  plVar17 = (longlong *)plVar17[1];
  if (plVar17 != (longlong *)0x0) {
    LOCK();
    plVar5 = plVar17 + 1;
    lVar20 = *plVar5;
    *(int *)plVar5 = (int)*plVar5 + -1;
    UNLOCK();
    if ((int)lVar20 == 1) {
      (**(code **)*plVar17)(plVar17);
      LOCK();
      piVar1 = (int *)((longlong)plVar17 + 0xc);
      iVar4 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (iVar4 == 1) {
        (**(code **)(*plVar17 + 8))(plVar17);
      }
    }
  }
  return uVar26;
}

