
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_1800fc6d0(longlong param_1,longlong param_2)

{
  longlong lVar1;
  longlong *plVar2;
  int *piVar3;
  int iVar4;
  longlong lVar5;
  longlong *plVar6;
  longlong *plVar7;
  char cVar8;
  int iVar9;
  uint uVar10;
  undefined8 uVar11;
  longlong lVar12;
  ulonglong uVar13;
  ulonglong uVar14;
  undefined1 *puVar15;
  longlong *plVar16;
  undefined1 auStack_4e8 [32];
  undefined4 local_4c8;
  longlong local_4c0;
  undefined1 *local_4b8;
  longlong local_4a8;
  undefined4 local_498;
  undefined4 uStack_494;
  undefined4 uStack_490;
  undefined4 uStack_48c;
  undefined4 local_488;
  undefined4 uStack_484;
  undefined4 uStack_480;
  undefined4 uStack_47c;
  undefined8 local_478;
  undefined4 local_468;
  undefined4 uStack_464;
  undefined4 uStack_460;
  undefined4 uStack_45c;
  undefined1 local_458 [16];
  undefined1 local_448;
  undefined1 local_447 [1022];
  undefined1 local_49 [17];
  ulonglong local_38;
  
  local_478 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_4e8;
  lVar1 = param_1 + 0x70;
  iVar9 = _Mtx_lock(lVar1);
  if (iVar9 != 0) {
    std::_Throw_C_error(iVar9);
  }
  lVar12 = *(longlong *)(param_1 + 0x60);
  lVar5 = *(longlong *)(param_1 + 0x58);
  iVar9 = _Mtx_unlock(lVar1);
  if (iVar9 != 0) {
    std::_Throw_C_error(iVar9);
  }
  if ((int)(lVar12 - lVar5 >> 4) < 1) {
    cVar8 = FUN_18001dbc0(4);
    if (cVar8 != '\0') {
      uVar11 = FUN_18001db50();
      local_4c8 = 0x145;
      FUN_180015b40(uVar11,4,"[%s@%d] There is no worker thread",
                    "CConcurrentThreadPoolImpl::SetThreadAffinity");
    }
    uVar11 = 0xe0000018;
  }
  else {
    uVar10 = Concurrency::details::_GetConcurrency();
    if ((int)uVar10 < 0x400) {
      uVar10 = Concurrency::details::_GetConcurrency();
    }
    else {
      uVar10 = 0x400;
    }
    local_448 = 0;
    memset(local_447,0,0x400);
    FUN_1801e38d0(local_458);
    uVar13 = 0;
    if (-1 < (int)uVar10) {
      puVar15 = local_49;
      uVar14 = uVar13;
      do {
        if (*(char *)(uVar14 + param_2) == '\0') {
          *puVar15 = 0x30;
        }
        else {
          FUN_1801e38c0(uVar13,local_458);
          *puVar15 = 0x31;
        }
        uVar13 = (ulonglong)((int)uVar13 + 1);
        uVar14 = uVar14 + 1;
        puVar15 = puVar15 + -1;
      } while ((longlong)uVar14 <= (longlong)(int)uVar10);
    }
    local_4a8 = lVar1;
    iVar9 = _Mtx_lock(lVar1);
    if (iVar9 != 0) {
      std::_Throw_C_error(iVar9);
    }
    plVar6 = *(longlong **)(param_1 + 0x60);
    for (plVar16 = *(longlong **)(param_1 + 0x58); plVar16 != plVar6; plVar16 = plVar16 + 2) {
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
      plVar7 = DAT_1802b2240;
      lVar1 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar1 == 0) {
        if (plVar7 != (longlong *)0x0) {
          LOCK();
          plVar2 = plVar7 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          if ((int)*plVar2 == 0) {
            (**(code **)*plVar7)(plVar7);
            LOCK();
            piVar3 = (int *)((longlong)plVar7 + 0xc);
            *piVar3 = *piVar3 + -1;
            UNLOCK();
            if (*piVar3 == 0) {
              (**(code **)(*plVar7 + 8))(plVar7);
            }
          }
        }
      }
      else {
        iVar9 = *(int *)(lVar1 + 0x40);
        if (plVar7 != (longlong *)0x0) {
          LOCK();
          plVar2 = plVar7 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          if ((int)*plVar2 == 0) {
            (**(code **)*plVar7)(plVar7);
            LOCK();
            piVar3 = (int *)((longlong)plVar7 + 0xc);
            *piVar3 = *piVar3 + -1;
            UNLOCK();
            if (*piVar3 == 0) {
              (**(code **)(*plVar7 + 8))(plVar7);
            }
          }
        }
        if (iVar9 < 3) {
          lVar1 = *plVar16;
          local_498 = *(undefined4 *)(lVar1 + 8);
          uStack_494 = *(undefined4 *)(lVar1 + 0xc);
          uStack_490 = *(undefined4 *)(lVar1 + 0x10);
          uStack_48c = *(undefined4 *)(lVar1 + 0x14);
          lVar12 = FUN_1801e4340(&local_498);
          if (lVar12 == 0) {
            lVar12 = *(longlong *)(lVar1 + 0x18);
          }
          else {
            *(longlong *)(lVar1 + 0x18) = lVar12;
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
          local_4b8 = local_49 + (1 - (longlong)(int)uVar10);
          local_4c8 = 0x160;
          local_4c0 = lVar12;
          FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] thread[%d] affinity mask: %s",
                        "CConcurrentThreadPoolImpl::SetThreadAffinity");
        }
      }
      lVar1 = *plVar16;
      local_488 = *(undefined4 *)(lVar1 + 8);
      uStack_484 = *(undefined4 *)(lVar1 + 0xc);
      uStack_480 = *(undefined4 *)(lVar1 + 0x10);
      uStack_47c = *(undefined4 *)(lVar1 + 0x14);
      iVar9 = FUN_1801e5ac0(&local_488,8,local_458);
      if (iVar9 != 0) {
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
        plVar7 = DAT_1802b2240;
        lVar12 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar12 == 0) {
          if (plVar7 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar7 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar7)(plVar7);
              LOCK();
              piVar3 = (int *)((longlong)plVar7 + 0xc);
              *piVar3 = *piVar3 + -1;
              UNLOCK();
              if (*piVar3 == 0) {
                (**(code **)(*plVar7 + 8))(plVar7);
              }
            }
          }
        }
        else {
          iVar4 = *(int *)(lVar12 + 0x40);
          if (plVar7 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar7 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar7)(plVar7);
              LOCK();
              piVar3 = (int *)((longlong)plVar7 + 0xc);
              *piVar3 = *piVar3 + -1;
              UNLOCK();
              if (*piVar3 == 0) {
                (**(code **)(*plVar7 + 8))(plVar7);
              }
            }
          }
          if (iVar4 < 5) {
            local_468 = *(undefined4 *)(lVar1 + 8);
            uStack_464 = *(undefined4 *)(lVar1 + 0xc);
            uStack_460 = *(undefined4 *)(lVar1 + 0x10);
            uStack_45c = *(undefined4 *)(lVar1 + 0x14);
            lVar12 = FUN_1801e4340(&local_468);
            if (lVar12 == 0) {
              lVar12 = *(longlong *)(lVar1 + 0x18);
            }
            else {
              *(longlong *)(lVar1 + 0x18) = lVar12;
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
            local_4b8 = (undefined1 *)CONCAT44(local_4b8._4_4_,iVar9);
            local_4c8 = 0xa3;
            local_4c0 = lVar12;
            FUN_180015b40(&DAT_1802b2230,4,
                          "[%s@%d] Set thread[tid=%d] affinity failed, return code: %d",
                          "CConcurrentWorkThread::SetThreadAffinity");
          }
        }
      }
      lVar1 = local_4a8;
    }
    iVar9 = _Mtx_unlock(lVar1);
    if (iVar9 != 0) {
      std::_Throw_C_error(iVar9);
    }
    uVar11 = 0;
  }
  return uVar11;
}

