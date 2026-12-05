
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x0001800fc48d) */

void FUN_1800fc270(longlong param_1)

{
  undefined4 uVar1;
  longlong *plVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  longlong *plVar6;
  longlong lVar7;
  undefined1 auStack_98 [32];
  undefined4 local_78;
  undefined4 local_70;
  undefined **local_68;
  undefined1 *local_60;
  undefined ***local_50;
  longlong local_48;
  undefined8 local_40;
  longlong local_38 [3];
  longlong *local_20;
  ulonglong local_10;
  
  local_40 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    iVar4 = _Mtx_lock(param_1 + 8);
    if (iVar4 != 0) {
      std::_Throw_C_error(iVar4);
    }
    uVar1 = *(undefined4 *)(param_1 + 0x4c);
    iVar4 = _Mtx_unlock(param_1 + 8);
    if (iVar4 != 0) {
      std::_Throw_C_error(iVar4);
    }
    uVar5 = FUN_18001db50();
    local_78 = 200;
    local_70 = uVar1;
    FUN_180015b40(uVar5,2,"[%s@%d] [ThreadPool] Thread start,curNum = [%d]",
                  "CConcurrentThreadPoolImpl::DoWork");
  }
  local_20 = (longlong *)0x0;
  local_48 = param_1;
  do {
    while( true ) {
      if (*(longlong *)(param_1 + 0x40) == 0) {
        FUN_1801e8a50(param_1 + 0x18);
      }
      iVar4 = _Mtx_lock(param_1);
      if (iVar4 != 0) {
        std::_Throw_C_error(iVar4);
      }
      if (*(longlong *)(param_1 + 0x40) != 0) break;
      iVar4 = _Mtx_unlock(param_1);
      if (iVar4 != 0) {
        std::_Throw_C_error(iVar4);
      }
    }
    plVar6 = (longlong *)FUN_1800f3cb0(param_1 + 0x20,&local_68);
    lVar7 = 0;
    if ((longlong *)*plVar6 != (longlong *)0x0) {
      lVar7 = *(longlong *)*plVar6;
    }
    plVar6 = *(longlong **)
              (*(longlong *)(lVar7 + 8) + (*(longlong *)(lVar7 + 0x10) - 1U & plVar6[2]) * 8);
    if (local_38 != plVar6) {
      if (local_20 != (longlong *)0x0) {
        (**(code **)(*local_20 + 0x20))
                  (local_20,CONCAT71((int7)((ulonglong)local_38 >> 8),local_20 != local_38));
        local_20 = (longlong *)0x0;
      }
      plVar2 = (longlong *)plVar6[3];
      if (plVar2 == (longlong *)0x0) {
        local_20 = (longlong *)0x0;
      }
      else {
        if (plVar2 == plVar6) {
          local_20 = (longlong *)(**(code **)(*plVar2 + 8))(plVar2,local_38);
          plVar2 = (longlong *)plVar6[3];
          if (plVar2 == (longlong *)0x0) goto LAB_1800fc407;
          (**(code **)(*plVar2 + 0x20))(plVar2,plVar2 != plVar6);
          plVar2 = local_20;
        }
        local_20 = plVar2;
        plVar6[3] = 0;
      }
    }
LAB_1800fc407:
    FUN_1800f3c20(param_1 + 0x20);
    iVar4 = _Mtx_unlock(param_1);
    if (iVar4 != 0) {
      std::_Throw_C_error(iVar4);
    }
    if ((local_20 != (longlong *)0x0) &&
       (iVar4 = (**(code **)(*local_20 + 0x10))(), iVar4 == 0xffff)) {
      cVar3 = FUN_18001dbc0(3);
      if (cVar3 != '\0') {
        uVar5 = FUN_18001db50();
        local_78 = 0xf2;
        FUN_180015b40(uVar5,3,"[%s@%d] recv signal SIG_SHUTDOWN=====!!!!",
                      "CConcurrentThreadPoolImpl::DoWork");
      }
      if (*(char *)(param_1 + 0x50) != '\0') {
        local_68 = std::
                   _Func_impl<std::_Callable_fun<int_(__cdecl*const)(void),0>,std::allocator<std::_Func_class<int>_>,int>
                   ::vftable;
        local_60 = &LAB_1800fcc60;
        local_50 = &local_68;
        FUN_1800fbd60(param_1,&local_68);
      }
      cVar3 = FUN_18001dbc0(2);
      if (cVar3 != '\0') {
        iVar4 = _Mtx_lock(param_1 + 8);
        if (iVar4 != 0) {
          std::_Throw_C_error(iVar4);
        }
        uVar1 = *(undefined4 *)(param_1 + 0x4c);
        iVar4 = _Mtx_unlock(param_1 + 8);
        if (iVar4 != 0) {
          std::_Throw_C_error(iVar4);
        }
        uVar5 = FUN_18001db50();
        local_78 = 0xfd;
        local_70 = uVar1;
        FUN_180015b40(uVar5,2,"[%s@%d] [ThreadPool] Thread stop, curNum = [%d]",
                      "CConcurrentThreadPoolImpl::DoWork");
      }
      if (local_20 != (longlong *)0x0) {
        (**(code **)(*local_20 + 0x20))
                  (local_20,CONCAT71((int7)((ulonglong)local_38 >> 8),local_20 != local_38));
      }
      return;
    }
  } while( true );
}

