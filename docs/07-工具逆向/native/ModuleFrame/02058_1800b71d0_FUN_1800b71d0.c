
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800b71d0(longlong param_1)

{
  int *piVar1;
  undefined4 *puVar2;
  undefined8 uVar3;
  longlong lVar4;
  longlong *plVar5;
  char cVar6;
  DWORD DVar7;
  DWORD DVar8;
  BOOL BVar9;
  HANDLE hHandle;
  undefined8 uVar10;
  longlong *plVar11;
  longlong *plVar12;
  undefined1 auStack_128 [32];
  undefined4 local_108;
  undefined8 *local_100;
  int local_f8 [2];
  undefined4 local_f0 [2];
  undefined1 local_e8 [24];
  longlong *local_d0;
  int *local_c8;
  undefined4 *local_c0;
  undefined8 local_b8;
  undefined8 local_b0;
  undefined8 local_a8;
  longlong *plStack_a0;
  HANDLE local_98;
  undefined1 *local_90;
  undefined1 local_88 [24];
  undefined8 local_70;
  undefined1 *local_68;
  undefined8 local_60;
  undefined1 *local_58;
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  
  local_60 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_128;
  LOCK();
  local_f8[0] = (int)*(undefined8 *)(param_1 + 0x10);
  UNLOCK();
  if (local_f8[0] != 0) {
    hHandle = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
    if (hHandle == (HANDLE)0x0) {
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 != '\0') {
        DVar7 = GetLastError();
        uVar10 = FUN_18001db50();
        local_100 = (undefined8 *)CONCAT44(local_100._4_4_,DVar7);
        local_108 = 0x1a8;
        FUN_180015b40(uVar10,4,"[%s@%d] Create event object failed, sys error=%d",
                      "CModuleLoader::AsyncUnloadAll");
      }
      FUN_1800b6fc0(param_1);
    }
    else {
      plVar12 = (longlong *)**(longlong **)(param_1 + 8);
      if (plVar12 != *(longlong **)(param_1 + 8)) {
        local_58 = local_e8;
        do {
          puVar2 = (undefined4 *)plVar12[4];
          uVar10 = *(undefined8 *)(plVar12[5] + 0x18);
          uVar3 = *(undefined8 *)(plVar12[5] + 8);
          if ((DAT_1802b4158 & 1) == 0) {
            DAT_1802b4158 = DAT_1802b4158 | 1;
            FUN_1800e88e0();
            atexit(thunk_FUN_18008ef40);
          }
          local_f0[0] = *puVar2;
          FUN_180085560(&DAT_1802b41d8,local_f0);
          FUN_1800eb4f0(&DAT_1802b41e8,local_f0);
          FUN_180085560(&DAT_1802b41f8,local_f0);
          local_c8 = local_f8;
          local_a8 = 0;
          plStack_a0 = (longlong *)0x0;
          lVar4 = plVar12[5];
          if (plVar12[6] != 0) {
            LOCK();
            piVar1 = (int *)(plVar12[6] + 8);
            *piVar1 = *piVar1 + 1;
            UNLOCK();
          }
          local_c0 = puVar2;
          local_b8 = uVar10;
          local_b0 = uVar3;
          FUN_180015c40(&local_a8,lVar4);
          local_d0 = (longlong *)0x0;
          local_98 = hHandle;
          plVar11 = operator_new(0x48);
          if (plVar11 == (longlong *)0x0) {
                    /* WARNING: Subroutine does not return */
            std::_Xbad_alloc();
          }
          *plVar11 = (longlong)
                     std::
                     _Func_impl<std::_Callable_obj<<lambda_d08ed25494178d07e66bab661f0cdd68>,0>,std::allocator<std::_Func_class<int>_>,int>
                     ::vftable;
          FUN_1800b86c0(plVar11 + 1,&local_c8);
          local_90 = local_e8;
          local_d0 = plVar11;
          if ((DAT_1802b3980 & 1) == 0) {
            DAT_1802b3980 = DAT_1802b3980 | 1;
            FUN_18015adb0();
            atexit(FUN_180202e30);
          }
          local_68 = local_88;
          local_70 = 0;
          FUN_1800f3f70(local_88,local_e8);
          FUN_1800fbd60(&DAT_1802b3998);
          if (local_d0 != (longlong *)0x0) {
            (**(code **)(*local_d0 + 0x20))();
            local_d0 = (longlong *)0x0;
          }
          plVar11 = plStack_a0;
          if (plStack_a0 != (longlong *)0x0) {
            LOCK();
            plVar5 = plStack_a0 + 1;
            *(int *)plVar5 = (int)*plVar5 + -1;
            UNLOCK();
            if ((int)*plVar5 == 0) {
              (**(code **)*plStack_a0)(plStack_a0);
              LOCK();
              piVar1 = (int *)((longlong)plVar11 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plStack_a0 + 8))();
              }
            }
          }
          if (*(char *)((longlong)plVar12 + 0x19) == '\0') {
            plVar11 = (longlong *)plVar12[2];
            if (*(char *)((longlong)plVar11 + 0x19) == '\0') {
              cVar6 = *(char *)(*plVar11 + 0x19);
              plVar12 = plVar11;
              plVar11 = (longlong *)*plVar11;
              while (cVar6 == '\0') {
                cVar6 = *(char *)(*plVar11 + 0x19);
                plVar12 = plVar11;
                plVar11 = (longlong *)*plVar11;
              }
            }
            else {
              cVar6 = *(char *)(plVar12[1] + 0x19);
              plVar5 = (longlong *)plVar12[1];
              plVar11 = plVar12;
              while ((plVar12 = plVar5, cVar6 == '\0' && (plVar11 == (longlong *)plVar12[2]))) {
                cVar6 = *(char *)(plVar12[1] + 0x19);
                plVar5 = (longlong *)plVar12[1];
                plVar11 = plVar12;
              }
            }
          }
        } while (plVar12 != *(longlong **)(param_1 + 8));
      }
      DVar7 = WaitForSingleObject(hHandle,0xffffffff);
      if (((DVar7 & 0xffffff7f) != 0) &&
         (((DVar8 = 0x102, DVar7 == 0x102 || (DVar8 = GetLastError(), DVar8 != 0)) &&
          (cVar6 = FUN_18001dbc0(4), cVar6 != '\0')))) {
        local_100 = (undefined8 *)FUN_18008f870(local_50,DVar8);
        if (0xf < (ulonglong)local_100[3]) {
          local_100 = (undefined8 *)*local_100;
        }
        uVar10 = FUN_18001db50();
        local_108 = 0x1f8;
        FUN_180015b40(uVar10,4,"[%s@%d] Wait for unload operation to finish failed, error code=%s",
                      "CModuleLoader::AsyncUnloadAll");
        if (0xf < local_38) {
          operator_delete(local_50[0]);
        }
      }
      BVar9 = CloseHandle(hHandle);
      if (BVar9 == 0) {
        GetLastError();
      }
      FUN_18006e930(param_1 + 8,*(undefined8 *)(*(longlong *)(param_1 + 8) + 8));
      *(longlong *)(*(longlong *)(param_1 + 8) + 8) = *(longlong *)(param_1 + 8);
      *(undefined8 *)*(undefined8 *)(param_1 + 8) = *(undefined8 *)(param_1 + 8);
      *(longlong *)(*(longlong *)(param_1 + 8) + 0x10) = *(longlong *)(param_1 + 8);
      *(undefined8 *)(param_1 + 0x10) = 0;
      FUN_180070280(param_1 + 0x18);
    }
  }
  return 0;
}

