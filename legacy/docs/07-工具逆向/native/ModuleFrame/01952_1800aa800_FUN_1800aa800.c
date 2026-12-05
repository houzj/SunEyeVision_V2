
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800aa800(undefined8 *param_1)

{
  int *piVar1;
  undefined8 *puVar2;
  int iVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong *plVar6;
  char cVar7;
  DWORD DVar8;
  errno_t eVar9;
  undefined8 uVar10;
  wchar_t ****ppppwVar11;
  wchar_t *_Filename;
  longlong *plVar12;
  int iVar13;
  int iVar14;
  undefined1 auStack_168 [32];
  undefined4 local_148;
  int local_140;
  int local_138;
  undefined2 local_128 [8];
  undefined8 local_118;
  undefined8 local_110;
  undefined1 *local_108;
  undefined8 local_100;
  undefined1 local_f8 [32];
  wchar_t local_d8;
  undefined6 uStack_d6;
  undefined8 local_c8;
  ulonglong local_c0;
  wchar_t ***local_b8 [3];
  ulonglong local_a0;
  wchar_t ***local_98 [3];
  ulonglong local_80;
  wchar_t ***local_78 [3];
  ulonglong local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
  local_100 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_168;
  do {
    DVar8 = WaitForSingleObject((HANDLE)*param_1,10000);
    if (((DVar8 & 0xffffff7f) == 0) || ((DVar8 != 0x102 && (DVar8 = GetLastError(), DVar8 == 0)))) {
      cVar7 = FUN_18001dbc0(1);
      if (cVar7 != '\0') {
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
        local_148 = 99;
        FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] Watch log level thread exiting",
                      "CLogLevelWatcher::DoStartWatching");
      }
      return;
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
    plVar12 = DAT_1802b2240;
    lVar5 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar5 == 0) {
      if (plVar12 != (longlong *)0x0) {
        LOCK();
        plVar4 = plVar12 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)*plVar4 == 0) {
          (**(code **)*plVar12)(plVar12);
          LOCK();
          piVar1 = (int *)((longlong)plVar12 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar12 + 8))(plVar12);
          }
        }
      }
      iVar14 = 6;
    }
    else {
      iVar14 = *(int *)(lVar5 + 0x40);
      if (plVar12 != (longlong *)0x0) {
        LOCK();
        plVar4 = plVar12 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)*plVar4 == 0) {
          (**(code **)*plVar12)(plVar12);
          LOCK();
          piVar1 = (int *)((longlong)plVar12 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar12 + 8))(plVar12);
          }
        }
      }
    }
    plVar12 = *(longlong **)param_1[3];
    if (plVar12 != (longlong *)param_1[3]) {
      do {
        uVar10 = FUN_18003ece0(local_58,param_1 + 5,&DAT_18021dc58);
        FUN_1800ab5d0(local_b8,uVar10,plVar12 + 4);
        if (7 < local_40) {
          operator_delete(local_58[0]);
        }
        ppppwVar11 = local_b8;
        if (7 < local_a0) {
          ppppwVar11 = (wchar_t ****)local_b8[0];
        }
        eVar9 = _waccess_s((wchar_t *)ppppwVar11,0);
        if (eVar9 == 0) {
          iVar13 = (int)plVar12[8];
          if (7 < local_a0) {
            operator_delete(local_b8[0]);
          }
          goto LAB_1800aaa15;
        }
        if (7 < local_a0) {
          operator_delete(local_b8[0]);
        }
        if (*(char *)((longlong)plVar12 + 0x19) == '\0') {
          plVar4 = (longlong *)plVar12[2];
          if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
            cVar7 = *(char *)(*plVar4 + 0x19);
            plVar12 = plVar4;
            plVar4 = (longlong *)*plVar4;
            while (cVar7 == '\0') {
              cVar7 = *(char *)(*plVar4 + 0x19);
              plVar12 = plVar4;
              plVar4 = (longlong *)*plVar4;
            }
          }
          else {
            cVar7 = *(char *)(plVar12[1] + 0x19);
            plVar6 = (longlong *)plVar12[1];
            plVar4 = plVar12;
            while ((plVar12 = plVar6, cVar7 == '\0' && (plVar4 == (longlong *)plVar12[2]))) {
              cVar7 = *(char *)(plVar12[1] + 0x19);
              plVar6 = (longlong *)plVar12[1];
              plVar4 = plVar12;
            }
          }
        }
      } while (plVar12 != (longlong *)param_1[3]);
    }
    iVar13 = 2;
LAB_1800aaa15:
    if (iVar14 != iVar13) {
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
      plVar12 = DAT_1802b2240;
      lVar5 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar5 == 0) {
        if (plVar12 != (longlong *)0x0) {
          LOCK();
          plVar4 = plVar12 + 1;
          *(int *)plVar4 = (int)*plVar4 + -1;
          UNLOCK();
          if ((int)*plVar4 == 0) {
            (**(code **)*plVar12)(plVar12);
            LOCK();
            piVar1 = (int *)((longlong)plVar12 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar12 + 8))(plVar12);
            }
          }
        }
      }
      else {
        iVar3 = *(int *)(lVar5 + 0x40);
        if (plVar12 != (longlong *)0x0) {
          LOCK();
          plVar4 = plVar12 + 1;
          *(int *)plVar4 = (int)*plVar4 + -1;
          UNLOCK();
          if ((int)*plVar4 == 0) {
            (**(code **)*plVar12)(plVar12);
            LOCK();
            piVar1 = (int *)((longlong)plVar12 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar12 + 8))(plVar12);
            }
          }
        }
        if (iVar3 < 3) {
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
          local_148 = 0x81;
          local_140 = iVar14;
          local_138 = iVar13;
          FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] Adjust log level from %d to %d",
                        "CLogLevelWatcher::DoStartWatching");
        }
      }
      cVar7 = *(char *)(param_1 + 9);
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
      plVar12 = DAT_1802b2240;
      lVar5 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar5 != 0) {
        LOCK();
        *(int *)(lVar5 + 0x40) = iVar13;
        UNLOCK();
        if (cVar7 == '\0') {
          LOCK();
          *(int *)(lVar5 + 0x44) = iVar13;
          UNLOCK();
        }
      }
      if (plVar12 != (longlong *)0x0) {
        LOCK();
        plVar4 = plVar12 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)*plVar4 == 0) {
          (**(code **)*plVar12)(plVar12);
          LOCK();
          piVar1 = (int *)((longlong)plVar12 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar12 + 8))(plVar12);
          }
        }
      }
    }
    puVar2 = param_1 + 5;
    FUN_18003ece0(local_78,puVar2,L"/vmframe_log_timestat");
    ppppwVar11 = local_78;
    if (7 < local_60) {
      ppppwVar11 = (wchar_t ****)local_78[0];
    }
    eVar9 = _waccess_s((wchar_t *)ppppwVar11,0);
    if (eVar9 == 0) {
      FUN_18003ece0(local_98,puVar2,L"/vmframe_timestat.xls");
      ppppwVar11 = local_98;
      if (7 < local_80) {
        ppppwVar11 = (wchar_t ****)local_98[0];
      }
      eVar9 = _waccess_s((wchar_t *)ppppwVar11,0);
      if (eVar9 != 0) {
        local_108 = local_f8;
        local_110 = 7;
        local_118 = 0;
        local_128[0] = 0;
        FUN_18003efa0(local_128,local_98,0,0xffffffffffffffff);
        uVar10 = FUN_1800dabb0(local_f8,local_128,0);
        if ((DAT_1802b4080 & 1) == 0) {
          DAT_1802b4080 = DAT_1802b4080 | 1;
          FUN_180083100();
          atexit(thunk_FUN_1800831d0);
        }
        FUN_180083b10(&DAT_1802b4088,uVar10);
      }
      if (7 < local_80) {
        operator_delete(local_98[0]);
      }
    }
    FUN_18003ece0(&local_d8,puVar2,L"/vmframe_log_memstat");
    _Filename = &local_d8;
    if (7 < local_c0) {
      _Filename = (wchar_t *)CONCAT62(uStack_d6,local_d8);
    }
    eVar9 = _waccess_s(_Filename,0);
    if (eVar9 == 0) {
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
      plVar12 = DAT_1802b2240;
      lVar5 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar5 == 0) {
        if (plVar12 != (longlong *)0x0) {
          LOCK();
          plVar4 = plVar12 + 1;
          *(int *)plVar4 = (int)*plVar4 + -1;
          UNLOCK();
          if ((int)*plVar4 == 0) {
            (**(code **)*plVar12)(plVar12);
            LOCK();
            piVar1 = (int *)((longlong)plVar12 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar12 + 8))(plVar12);
            }
          }
        }
      }
      else {
        iVar14 = *(int *)(lVar5 + 0x40);
        if (plVar12 != (longlong *)0x0) {
          LOCK();
          plVar4 = plVar12 + 1;
          *(int *)plVar4 = (int)*plVar4 + -1;
          UNLOCK();
          if ((int)*plVar4 == 0) {
            (**(code **)*plVar12)(plVar12);
            LOCK();
            piVar1 = (int *)((longlong)plVar12 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar12 + 8))(plVar12);
            }
          }
        }
        if (iVar14 < 3) {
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
          local_148 = 0x92;
          FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] ##Memory cache statistics##");
        }
      }
      uVar10 = FUN_18008e7e0(0);
      FUN_1800ce8d0(uVar10);
      if ((DAT_1802b3f20 & 1) == 0) {
        DAT_1802b3f20 = DAT_1802b3f20 | 1;
        FUN_1800af7e0();
        atexit(FUN_180203200);
      }
      FUN_1800b0ce0(&DAT_1802b3f30);
    }
    if (7 < local_c0) {
      operator_delete((void *)CONCAT62(uStack_d6,local_d8));
    }
    local_c0 = 7;
    local_c8 = 0;
    local_d8 = L'\0';
    if (7 < local_60) {
      operator_delete(local_78[0]);
    }
  } while( true );
}

