
/* WARNING: Removing unreachable block (ram,0x0001800ddc27) */
/* WARNING: Removing unreachable block (ram,0x0001800ddc2d) */
/* WARNING: Removing unreachable block (ram,0x0001800ddc3b) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_1800dd6c0(longlong param_1)

{
  longlong *plVar1;
  char cVar2;
  ulonglong uVar3;
  longlong *plVar4;
  double dVar5;
  double dVar6;
  bool bVar7;
  double dVar8;
  double dVar9;
  char cVar10;
  char cVar11;
  BOOL BVar12;
  uint uVar13;
  int iVar14;
  undefined4 uVar15;
  int iVar16;
  undefined8 uVar17;
  undefined8 uVar18;
  undefined8 *puVar19;
  int *piVar20;
  void *_Buf1;
  size_t _Size;
  float fVar21;
  undefined4 local_res10 [2];
  int local_res18 [2];
  int local_res20 [2];
  undefined8 in_stack_fffffffffffffec8;
  undefined4 uVar22;
  double in_stack_fffffffffffffed0;
  undefined4 uVar24;
  undefined8 uVar23;
  undefined8 local_118;
  longlong lStack_110;
  longlong local_108;
  longlong *local_100;
  LARGE_INTEGER local_f8;
  LARGE_INTEGER local_f0;
  LARGE_INTEGER local_e8;
  LARGE_INTEGER local_e0;
  LARGE_INTEGER local_d8;
  longlong local_d0;
  LARGE_INTEGER local_c8;
  longlong local_c0 [2];
  undefined1 local_b0 [8];
  longlong *local_a8;
  
  local_c0[1] = 0xfffffffffffffffe;
  *(undefined1 *)(param_1 + 0x1d0) = 0;
  BVar12 = ResetEvent(*(HANDLE *)(param_1 + 0x98));
  if (BVar12 == 0) {
    GetLastError();
  }
  cVar2 = *(char *)(param_1 + 0x7c);
  if (cVar2 != '\0') {
    if ((DAT_1802b3980 & 1) == 0) {
      DAT_1802b3980 = DAT_1802b3980 | 1;
      FUN_18015adb0();
      atexit(FUN_180202e30);
    }
    FUN_18015b630(&DAT_1802b3990);
  }
  iVar16 = 0;
  dVar5 = 0.0;
  cVar11 = *(char *)(param_1 + 0x7c);
  cVar10 = FUN_18001dbc0(2);
  uVar22 = (undefined4)((ulonglong)in_stack_fffffffffffffec8 >> 0x20);
  uVar24 = (undefined4)((ulonglong)in_stack_fffffffffffffed0 >> 0x20);
  dVar8 = DAT_18023a738;
  dVar9 = DAT_18023a6d0;
  if (cVar10 != '\0') {
    uVar17 = FUN_18001db50();
    in_stack_fffffffffffffed0 = (double)CONCAT44(uVar24,*(undefined4 *)(param_1 + 0x50));
    in_stack_fffffffffffffec8 = CONCAT44(uVar22,0x15f);
    FUN_180015b40(uVar17,2,"[%s@%d] [Run][Begin] Procedure[%d],Continuously[%d]",
                  "CProcedure::DoWork",in_stack_fffffffffffffec8,in_stack_fffffffffffffed0,cVar11);
    dVar8 = DAT_18023a738;
    dVar9 = DAT_18023a6d0;
  }
  do {
    if ((cVar11 == '\0') || (DAT_1802a6690 == 0)) {
      uVar13 = 0;
      if ((DAT_1802b4550 & 1) == 0) {
        DAT_1802b4550 = DAT_1802b4550 | 1;
        LOCK();
        DAT_1802b4554 = 0;
        UNLOCK();
      }
      if (DAT_1802a6694 < DAT_1802b4554) {
        cVar10 = FUN_18001dbc0(4);
        uVar22 = (undefined4)((ulonglong)in_stack_fffffffffffffec8 >> 0x20);
        uVar24 = (undefined4)((ulonglong)in_stack_fffffffffffffed0 >> 0x20);
        if (cVar10 != '\0') {
          if ((DAT_1802b4550 & 1) == 0) {
            DAT_1802b4550 = DAT_1802b4550 | 1;
            LOCK();
            DAT_1802b4554 = 0;
            UNLOCK();
          }
          iVar14 = DAT_1802b4554;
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
          in_stack_fffffffffffffed0 = (double)CONCAT44(uVar24,iVar14);
          in_stack_fffffffffffffec8 = CONCAT44(uVar22,0x16f);
          FUN_180015b40(&DAT_1802b2230,4,
                        "[%s@%d] Current global camera num [%d] exceed the uppper limit [%d], can not run procedure"
                        ,"CProcedure::DoWork",in_stack_fffffffffffffec8,in_stack_fffffffffffffed0,
                        DAT_1802a6694);
        }
        goto LAB_1800dd864;
      }
      uVar3 = *(ulonglong *)(param_1 + 0xb8);
      if (*(ulonglong *)(param_1 + 0xc0) < 0x10) {
        _Buf1 = (void *)(param_1 + 0xa8);
      }
      else {
        _Buf1 = *(void **)(param_1 + 0xa8);
      }
      _Size = 0x18;
      if (uVar3 < 0x18) {
        _Size = uVar3;
      }
      if (_Size != 0) {
        uVar13 = memcmp(_Buf1,"##RunProcedureSilently##",_Size);
      }
      if (uVar13 == 0) {
        if (uVar3 < 0x18) {
          uVar13 = 0xffffffff;
        }
        else {
          uVar13 = (uint)(uVar3 != 0x18);
        }
      }
      if (uVar13 == 0) {
        *(undefined1 *)(param_1 + 0x14c) = 1;
      }
      else {
        *(undefined1 *)(param_1 + 0x14c) = 0;
        if ((DAT_1802b2888 & 1) == 0) {
          DAT_1802b2888 = DAT_1802b2888 | 1;
          FUN_180108350();
          atexit(thunk_FUN_180108610);
        }
        FUN_180108f30(&DAT_1802b2890,&local_108,*(undefined4 *)(param_1 + 0x50));
        plVar4 = local_100;
        if (local_108 != 0) {
          LOCK();
          piVar20 = (int *)(local_108 + 0xe4);
          iVar16 = *piVar20;
          *piVar20 = *piVar20 + 1;
          UNLOCK();
          *(int *)(param_1 + 0xe0) = iVar16 + 1;
        }
        if (local_100 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_100 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_100)(local_100);
            LOCK();
            piVar20 = (int *)((longlong)plVar4 + 0xc);
            *piVar20 = *piVar20 + -1;
            UNLOCK();
            if (*piVar20 == 0) {
              (**(code **)(*local_100 + 8))();
            }
          }
        }
      }
      FUN_1800e27c0(param_1);
      FUN_1800e2310(param_1);
      if (cVar11 != '\0') {
        if ((DAT_1802b4358 & 1) == 0) {
          DAT_1802b4358 = DAT_1802b4358 | 1;
          FUN_18008f1a0();
          atexit(thunk_FUN_18008f260);
        }
        uVar22 = *(undefined4 *)(param_1 + 0x50);
        local_res10[0] = uVar22;
        iVar16 = _Mtx_lock(&DAT_1802b44e8);
        if (iVar16 != 0) {
          std::_Throw_C_error(iVar16);
        }
        FUN_18009ac40(&DAT_1802b43a8,&local_d0,local_res10);
        if (local_d0 != DAT_1802b43a8) {
          FUN_1800f0a20(&DAT_1802b43a8,local_res10);
        }
        FUN_18009ac40(&DAT_1802b4368,local_c0,local_res10);
        if (local_c0[0] != DAT_1802b4368) {
          FUN_1800f0860(&DAT_1802b4368,local_res10);
        }
        iVar16 = _Mtx_unlock(&DAT_1802b44e8);
        if (iVar16 != 0) {
          std::_Throw_C_error(iVar16);
        }
        FUN_1800efb90(&DAT_1802b4360,uVar22);
        FUN_1800e03c0(param_1);
      }
      FUN_1800e2680(param_1);
      if (*(char *)(param_1 + 0x14c) == '\0') {
        FUN_1800e3100(param_1 + 0x1e8);
      }
      FUN_1800de510(param_1,2,0,0);
      BVar12 = QueryPerformanceFrequency(&local_e8);
      dVar5 = 0.0;
      if ((BVar12 != 0) && (BVar12 = QueryPerformanceCounter(&local_d8), dVar5 = 0.0, BVar12 != 0))
      {
        dVar5 = ((double)local_d8.QuadPart / (double)local_e8.QuadPart) * dVar8;
      }
      *(double *)(param_1 + 0x178) = dVar5;
      if ((DAT_1802b3f70 & 1) == 0) {
        DAT_1802b3f70 = DAT_1802b3f70 | 1;
        FUN_180093940();
        atexit(FUN_1802032e0);
      }
      FUN_180093a20(&DAT_1802b3f80);
      *(undefined4 *)(param_1 + 0xd8) = 2;
      lStack_110 = *(longlong *)(*(longlong *)(param_1 + 200) + 0x10);
      local_118 = *(undefined8 *)(*(longlong *)(param_1 + 200) + 8);
      if (lStack_110 != 0) {
        LOCK();
        *(int *)(lStack_110 + 8) = *(int *)(lStack_110 + 8) + 1;
        UNLOCK();
      }
      FUN_1800ffe30(param_1 + 200,&local_118,0);
      (**(code **)(**(longlong **)(param_1 + 200) + 8))();
      *(undefined4 *)(param_1 + 0xd8) = 1;
      BVar12 = QueryPerformanceFrequency(&local_f8);
      in_stack_fffffffffffffed0 = 0.0;
      if ((BVar12 != 0) &&
         (BVar12 = QueryPerformanceCounter(&local_e0), in_stack_fffffffffffffed0 = 0.0, BVar12 != 0)
         ) {
        in_stack_fffffffffffffed0 = ((double)local_e0.QuadPart / (double)local_f8.QuadPart) * dVar8;
      }
      if (*(char *)(param_1 + 0x14c) == '\0') {
        dVar5 = in_stack_fffffffffffffed0 - *(double *)(param_1 + 0x178);
      }
      else {
        dVar5 = 0.0;
      }
      fVar21 = (float)dVar5;
      uVar18 = FUN_18008e7e0(*(undefined8 *)(param_1 + 0x198));
      uVar17 = *(undefined8 *)(param_1 + 0x178);
      FUN_1800ca230(uVar18,*(undefined4 *)(param_1 + 0x50),fVar21,fVar21,uVar17,
                    in_stack_fffffffffffffed0);
      FUN_1800e0470(param_1);
      uVar18 = FUN_18008e7e0(0);
      FUN_1800cead0(uVar18,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0xe0));
      if (*(char *)(param_1 + 0x14c) == '\0') {
        plVar4 = *(longlong **)(param_1 + 0x1e8);
        if (plVar4 != (longlong *)0x0) {
          (**(code **)(*plVar4 + 0x18))(plVar4,"ProcessWorkFinish","default",8);
        }
        FUN_1800e3360(param_1 + 0x1e8);
        FUN_1800e24f0(param_1);
      }
      puVar19 = (undefined8 *)FUN_1800d3740(local_b0);
      FUN_1800d5750(*puVar19,*(undefined4 *)(param_1 + 0x50),*(undefined8 *)(param_1 + 0x198));
      plVar4 = local_a8;
      if (local_a8 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_a8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_a8)(local_a8);
          LOCK();
          piVar20 = (int *)((longlong)plVar4 + 0xc);
          *piVar20 = *piVar20 + -1;
          UNLOCK();
          if (*piVar20 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
          }
        }
      }
      if (cVar11 != '\0') {
        FUN_1800de510(param_1,1,fVar21);
      }
      if ((DAT_1802b4080 & 1) == 0) {
        DAT_1802b4080 = DAT_1802b4080 | 1;
        FUN_180083100();
        atexit(thunk_FUN_1800831d0);
      }
      FUN_180083270(&DAT_1802b4088,*(undefined4 *)(param_1 + 0x50));
      if (*(char *)(param_1 + 0x14c) == '\0') {
        FUN_1800df340(param_1);
      }
      FUN_1800e0160(param_1);
      if (*(char *)(param_1 + 0x114) != '\0') {
        cVar10 = FUN_1800deb10(param_1);
        uVar22 = (undefined4)((ulonglong)uVar17 >> 0x20);
        uVar24 = (undefined4)((ulonglong)in_stack_fffffffffffffed0 >> 0x20);
        if (cVar10 != '\0') {
          bVar7 = true;
          cVar10 = FUN_18001dbc0(2);
          if (cVar10 != '\0') {
            uVar17 = FUN_18001db50();
            uVar23 = CONCAT44(uVar24,*(undefined4 *)(param_1 + 0x50));
            uVar18 = CONCAT44(uVar22,0x1cd);
            FUN_180015b40(uVar17,2,"[%s@%d] Procedure[%d] is stopped because of NG state",
                          "CProcedure::DoWork",uVar18,uVar23);
            uVar22 = (undefined4)((ulonglong)uVar18 >> 0x20);
            uVar24 = (undefined4)((ulonglong)uVar23 >> 0x20);
          }
          goto LAB_1800ddf71;
        }
      }
      if ((DAT_1802b4120 & 1) == 0) {
        DAT_1802b4120 = DAT_1802b4120 | 1;
        FUN_1800e39c0();
        atexit(thunk_FUN_1800e3ac0);
      }
      in_stack_fffffffffffffec8 =
           CONCAT71((int7)((ulonglong)uVar17 >> 8),*(undefined1 *)(param_1 + 0x1e0));
      FUN_1800e4410(&DAT_1802b4128,*(undefined4 *)(param_1 + 0x50),*(undefined8 *)(param_1 + 0x198),
                    param_1 + 0xa8,in_stack_fffffffffffffec8);
      FUN_1800e3650(param_1 + 0x1e8);
      BVar12 = QueryPerformanceFrequency(&local_f0);
      dVar6 = 0.0;
      if ((BVar12 != 0) && (BVar12 = QueryPerformanceCounter(&local_c8), dVar6 = 0.0, BVar12 != 0))
      {
        dVar6 = ((double)local_c8.QuadPart / (double)local_f0.QuadPart) * dVar8;
      }
      *(double *)(param_1 + 0x1d8) = dVar6;
      iVar16 = 0;
      if (0 < *(int *)(param_1 + 0x78)) {
        local_res18[0] = 0;
        local_res20[0] =
             *(int *)(param_1 + 0x78) - (int)((dVar6 - *(double *)(param_1 + 0x178)) + dVar9);
        piVar20 = local_res18;
        if (-1 < local_res20[0]) {
          piVar20 = local_res20;
        }
        iVar16 = *piVar20;
      }
    }
    else {
      cVar10 = FUN_18001dbc0(4);
      uVar22 = (undefined4)((ulonglong)in_stack_fffffffffffffec8 >> 0x20);
      if (cVar10 != '\0') {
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
        in_stack_fffffffffffffec8 = CONCAT44(uVar22,0x166);
        FUN_180015b40(&DAT_1802b2230,4,
                      "[%s@%d] Watch dog status is in error state, cant not run procedure",
                      "CProcedure::DoWork",in_stack_fffffffffffffec8);
      }
LAB_1800dd864:
      FUN_1800da550(*(undefined8 *)(param_1 + 0x90),(longlong)*(int *)(param_1 + 0x78));
    }
    uVar22 = (undefined4)((ulonglong)in_stack_fffffffffffffec8 >> 0x20);
    uVar24 = (undefined4)((ulonglong)in_stack_fffffffffffffed0 >> 0x20);
    if (cVar11 == '\0') break;
    iVar14 = FUN_1800da550(*(undefined8 *)(param_1 + 0x80),(longlong)iVar16);
    uVar22 = (undefined4)((ulonglong)in_stack_fffffffffffffec8 >> 0x20);
    uVar24 = (undefined4)((ulonglong)in_stack_fffffffffffffed0 >> 0x20);
  } while (iVar14 != 0);
  bVar7 = false;
LAB_1800ddf71:
  BVar12 = SetEvent(*(HANDLE *)(param_1 + 0x88));
  if (BVar12 == 0) {
    GetLastError();
  }
  *(undefined1 *)(param_1 + 0xe9) = 0;
  if (cVar11 == '\0') {
    FUN_1800de510(param_1,1,(float)dVar5);
  }
  *(undefined1 *)(param_1 + 0x7c) = 0;
  *(undefined4 *)(param_1 + 300) = 1;
  if (*(char *)(param_1 + 0x128) == '\0') {
    uVar15 = *(undefined4 *)(param_1 + 300);
    if (bVar7) {
      uVar15 = 2;
    }
    *(undefined4 *)(param_1 + 300) = uVar15;
  }
  else {
    *(undefined4 *)(param_1 + 300) = 3;
  }
  FUN_1800de510(param_1,3,0,*(undefined4 *)(param_1 + 300));
  if (*(longlong *)(param_1 + 0x1c8) != 0) {
    if (*(longlong **)(param_1 + 0x1c8) == (longlong *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_function_call();
    }
    (**(code **)(**(longlong **)(param_1 + 0x1c8) + 0x10))();
  }
  *(undefined1 *)(param_1 + 0x1d0) = 1;
  BVar12 = SetEvent(*(HANDLE *)(param_1 + 0x98));
  if (BVar12 == 0) {
    GetLastError();
  }
  cVar11 = FUN_18001dbc0(2);
  if (cVar11 != '\0') {
    uVar17 = FUN_18001db50();
    FUN_180015b40(uVar17,2,"[%s@%d] [Run][End] Procedure[%d]","CProcedure::DoWork",
                  CONCAT44(uVar22,0x200),CONCAT44(uVar24,*(undefined4 *)(param_1 + 0x50)));
  }
  if (cVar2 != '\0') {
    if ((DAT_1802b3980 & 1) == 0) {
      DAT_1802b3980 = DAT_1802b3980 | 1;
      FUN_18015adb0();
      atexit(FUN_180202e30);
    }
    iVar16 = _Mtx_lock(&DAT_1802b3ac0);
    if (iVar16 != 0) {
      std::_Throw_C_error(iVar16);
    }
    _DAT_1802b3ab4 = _DAT_1802b3ab4 + -1;
    iVar16 = _Mtx_unlock(&DAT_1802b3ac0);
    if (iVar16 != 0) {
      std::_Throw_C_error(iVar16);
    }
  }
  return 0;
}

