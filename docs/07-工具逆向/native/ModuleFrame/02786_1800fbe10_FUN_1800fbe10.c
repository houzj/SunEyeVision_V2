
/* WARNING: Removing unreachable block (ram,0x0001800fbf05) */
/* WARNING: Removing unreachable block (ram,0x0001800fbf75) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800fbe10(longlong param_1)

{
  longlong lVar1;
  longlong *plVar2;
  int *piVar3;
  longlong lVar4;
  char cVar5;
  int iVar6;
  int iVar7;
  int iVar8;
  undefined8 uVar9;
  ulonglong uVar10;
  longlong *plVar11;
  longlong lVar12;
  undefined **local_80;
  undefined1 *local_78;
  undefined ***local_68;
  undefined **local_60;
  undefined1 *local_58;
  undefined ***local_48;
  
  cVar5 = FUN_18001dbc0(2);
  if (cVar5 != '\0') {
    uVar9 = FUN_18001db50();
    FUN_180015b40(uVar9,2,"[%s@%d] [ThreadPool] thread shutdown Start",
                  "CConcurrentThreadPoolImpl::ShutDown",0x82);
  }
  *(undefined1 *)(param_1 + 0x50) = 1;
  iVar6 = _Mtx_lock(param_1);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  FUN_1800f3e90(param_1 + 0x20);
  iVar6 = _Mtx_unlock(param_1);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  lVar1 = param_1 + 0x70;
  iVar6 = _Mtx_lock(lVar1);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  uVar10 = *(longlong *)(param_1 + 0x60) - *(longlong *)(param_1 + 0x58) >> 4;
  iVar6 = _Mtx_unlock(lVar1);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  iVar6 = 0;
  if (0 < (int)uVar10) {
    uVar10 = uVar10 & 0xffffffff;
    do {
      local_80 = std::
                 _Func_impl<std::_Callable_fun<int_(__cdecl*const)(void),0>,std::allocator<std::_Func_class<int>_>,int>
                 ::vftable;
      local_78 = &LAB_1800fcc60;
      local_68 = &local_80;
      FUN_1800fbd60(param_1,&local_80);
      uVar10 = uVar10 - 1;
    } while (uVar10 != 0);
  }
  do {
    iVar7 = _Mtx_lock(param_1 + 8);
    if (iVar7 != 0) {
      std::_Throw_C_error(iVar7);
    }
    iVar7 = *(int *)(param_1 + 0x4c);
    iVar8 = _Mtx_unlock(param_1 + 8);
    if (iVar8 != 0) {
      std::_Throw_C_error(iVar8);
    }
    if (iVar7 < 1) goto LAB_1800fc033;
    iVar6 = iVar6 + 1;
    local_60 = std::
               _Func_impl<std::_Callable_fun<int_(__cdecl*const)(void),0>,std::allocator<std::_Func_class<int>_>,int>
               ::vftable;
    local_58 = &LAB_1800fcc60;
    local_48 = &local_60;
    FUN_1800fbd60(param_1,&local_60);
    Sleep(0);
  } while (iVar6 < 0x65);
  cVar5 = FUN_18001dbc0(4);
  if (cVar5 != '\0') {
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
    FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] send 100 times SigQuitWork",
                  "CConcurrentThreadPoolImpl::ShutDown",0x9e);
  }
LAB_1800fc033:
  iVar6 = _Mtx_lock(lVar1);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  plVar11 = *(longlong **)(param_1 + 0x58);
  if (plVar11 != *(longlong **)(param_1 + 0x60)) {
    do {
      if (*plVar11 != 0) {
        FUN_18003f670();
      }
      plVar11 = plVar11 + 2;
    } while (plVar11 != *(longlong **)(param_1 + 0x60));
  }
  lVar4 = *(longlong *)(param_1 + 0x60);
  for (lVar12 = *(longlong *)(param_1 + 0x58); lVar12 != lVar4; lVar12 = lVar12 + 0x10) {
    plVar11 = *(longlong **)(lVar12 + 8);
    if (plVar11 != (longlong *)0x0) {
      LOCK();
      plVar2 = plVar11 + 1;
      *(int *)plVar2 = (int)*plVar2 + -1;
      UNLOCK();
      if ((int)*plVar2 == 0) {
        (**(code **)*plVar11)(plVar11);
        LOCK();
        piVar3 = (int *)((longlong)plVar11 + 0xc);
        *piVar3 = *piVar3 + -1;
        UNLOCK();
        if (*piVar3 == 0) {
          (**(code **)(*plVar11 + 8))(plVar11);
        }
      }
    }
  }
  *(undefined8 *)(param_1 + 0x60) = *(undefined8 *)(param_1 + 0x58);
  iVar6 = _Mtx_unlock(lVar1);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  FUN_1800f3e90(param_1 + 0x20);
  if (*(longlong *)(param_1 + 0x18) != 0) {
    FUN_1801e85a0(param_1 + 0x18);
    *(undefined8 *)(param_1 + 0x18) = 0;
  }
  *(undefined1 *)(param_1 + 0x50) = 0;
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
  plVar11 = DAT_1802b2240;
  lVar1 = DAT_1802b2238;
  if (DAT_1802b2240 != (longlong *)0x0) {
    LOCK();
    *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
    UNLOCK();
  }
  if (lVar1 == 0) {
    if (plVar11 != (longlong *)0x0) {
      LOCK();
      plVar2 = plVar11 + 1;
      *(int *)plVar2 = (int)*plVar2 + -1;
      UNLOCK();
      if ((int)*plVar2 == 0) {
        (**(code **)*plVar11)(plVar11);
        LOCK();
        piVar3 = (int *)((longlong)plVar11 + 0xc);
        *piVar3 = *piVar3 + -1;
        UNLOCK();
        if (*piVar3 == 0) {
          (**(code **)(*plVar11 + 8))(plVar11);
        }
      }
    }
  }
  else {
    iVar6 = *(int *)(lVar1 + 0x40);
    if (plVar11 != (longlong *)0x0) {
      LOCK();
      plVar2 = plVar11 + 1;
      *(int *)plVar2 = (int)*plVar2 + -1;
      UNLOCK();
      if ((int)*plVar2 == 0) {
        (**(code **)*plVar11)(plVar11);
        LOCK();
        piVar3 = (int *)((longlong)plVar11 + 0xc);
        *piVar3 = *piVar3 + -1;
        UNLOCK();
        if (*piVar3 == 0) {
          (**(code **)(*plVar11 + 8))(plVar11);
        }
      }
    }
    if (iVar6 < 3) {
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
      FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] [ThreadPool] thread shutdown End",
                    "CConcurrentThreadPoolImpl::ShutDown",0xc2);
    }
  }
  return;
}

