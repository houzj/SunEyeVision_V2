
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180110070(longlong param_1,undefined4 param_2,undefined4 param_3,undefined8 *param_4)

{
  int *piVar1;
  longlong *plVar2;
  char cVar3;
  int iVar4;
  int iVar5;
  undefined8 uVar6;
  undefined4 *puVar7;
  undefined1 *puVar8;
  longlong *plVar9;
  undefined4 uVar10;
  longlong lVar11;
  undefined1 auStack_708 [32];
  undefined4 local_6e8;
  undefined4 local_6e0;
  undefined4 local_6d8;
  undefined1 *local_6d0;
  undefined4 local_6c8;
  undefined8 *local_6c0;
  undefined4 local_6b8;
  undefined4 local_6b4;
  longlong local_6b0;
  longlong local_6a8;
  longlong *local_6a0;
  undefined1 local_698 [16];
  undefined8 local_688;
  undefined8 local_680;
  undefined8 local_678;
  undefined1 local_670;
  undefined7 uStack_66f;
  undefined8 local_660;
  ulonglong local_658;
  void *local_650 [3];
  ulonglong local_638;
  void *local_630 [3];
  ulonglong local_618;
  void *local_610 [3];
  ulonglong local_5f8;
  undefined4 local_5e8;
  undefined4 local_5e4;
  char local_5e0 [64];
  char local_5a0 [64];
  char local_560 [256];
  undefined4 local_460;
  undefined4 local_45c;
  undefined4 local_3d8;
  undefined4 local_3d4;
  char local_3d0 [64];
  undefined4 local_390;
  char local_38c [40];
  char local_364 [256];
  undefined4 local_264;
  ulonglong local_58;
  
  local_678 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_708;
  lVar11 = param_1 + 0x140;
  local_6b4 = param_2;
  local_6b0 = lVar11;
  iVar4 = _Mtx_lock(lVar11);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  FUN_180108f30(param_1,&local_6a8,param_2);
  if ((local_6a8 != 0) && (cVar3 = FUN_1800dd590(), cVar3 != '\0')) {
    iVar4 = -0x1ffffd00;
    goto LAB_18011046d;
  }
  local_680 = 0xf;
  local_688 = 0;
  local_698[0] = 0;
  FUN_180006470(local_698,param_4,0,0xffffffffffffffff);
  iVar4 = FUN_18010fda0(param_1,param_2,param_3,local_698);
  if (iVar4 != 0) goto LAB_18011046d;
  local_658 = 0xf;
  local_660 = 0;
  local_670 = 0;
  FUN_180006300(&local_670,&DAT_18021cf35,0);
  local_6b8 = 0;
  FUN_1800dab80(local_630,L"IMVSLoopControl");
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  FUN_1800e5890();
  if (0xf < local_618) {
    operator_delete(local_630[0]);
  }
  if (DAT_1802a66bc < 5) {
    memset(&local_5e4,0,0x20c);
    uVar10 = local_6b4;
    local_5e8 = local_6b4;
    local_45c = 0;
    local_460 = local_6b8;
    local_5e4 = param_3;
    FUN_1800dab80(local_610,L"IMVSLoopControl");
    sprintf_s(local_5e0,0x40,"%s");
    if (0xf < local_5f8) {
      operator_delete(local_610[0]);
    }
    sprintf_s(local_5a0,0x40,"%s");
    sprintf_s(local_560,0x28,"%s");
    if (PTR_FUN_1802a6258 != (undefined *)0x0) {
      puVar7 = &local_5e8;
LAB_180110397:
      (*(code *)PTR_FUN_1802a6258)(1,puVar7,DAT_1802b2180);
    }
  }
  else {
    memset(&local_3d4,0,0x374);
    uVar10 = local_6b4;
    local_3d8 = local_6b4;
    local_264 = 0;
    local_390 = local_6b8;
    local_3d4 = param_3;
    FUN_1800dab80(local_650,L"IMVSLoopControl");
    sprintf_s(local_3d0,0x40,"%s");
    if (0xf < local_638) {
      operator_delete(local_650[0]);
    }
    sprintf_s(local_364,0x100,"%s");
    sprintf_s(local_38c,0x28,"%s");
    if (PTR_FUN_1802a6258 != (undefined *)0x0) {
      puVar7 = &local_3d8;
      goto LAB_180110397;
    }
  }
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    if (0xf < (ulonglong)param_4[3]) {
      param_4 = (undefined8 *)*param_4;
    }
    puVar8 = &local_670;
    if (0xf < local_658) {
      puVar8 = (undefined1 *)CONCAT71(uStack_66f,local_670);
    }
    uVar6 = FUN_18001db50();
    local_6c8 = local_6b8;
    local_6e8 = 0x518;
    local_6e0 = uVar10;
    local_6d8 = param_3;
    local_6d0 = puVar8;
    local_6c0 = param_4;
    FUN_180015b40(uVar6,2,
                  "[%s@%d] Event callback, adding loop finished, procedureid=%d, loopId=%d, displayName=%s, moduleType=%d, guid=%s"
                  ,"CTopoDataMgr::AddLoop");
  }
  FUN_1801131b0(param_1,uVar10);
  plVar9 = *(longlong **)(param_1 + 0x100);
  if (plVar9 != *(longlong **)(param_1 + 0x108)) {
    do {
      plVar2 = (longlong *)*plVar9;
      if (plVar2 != (longlong *)0x0) {
        (**(code **)(*plVar2 + 0x10))(plVar2,param_3);
      }
      plVar9 = plVar9 + 1;
    } while (plVar9 != *(longlong **)(param_1 + 0x108));
  }
  iVar4 = 0;
  if (0xf < local_658) {
    operator_delete((void *)CONCAT71(uStack_66f,local_670));
  }
  local_658 = 0xf;
  local_660 = 0;
  local_670 = 0;
LAB_18011046d:
  plVar9 = local_6a0;
  if (local_6a0 != (longlong *)0x0) {
    LOCK();
    plVar2 = local_6a0 + 1;
    *(int *)plVar2 = (int)*plVar2 + -1;
    UNLOCK();
    lVar11 = local_6b0;
    if ((int)*plVar2 == 0) {
      (**(code **)*local_6a0)(local_6a0);
      LOCK();
      piVar1 = (int *)((longlong)plVar9 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      lVar11 = local_6b0;
      if (*piVar1 == 0) {
        (**(code **)(*local_6a0 + 8))();
        lVar11 = local_6b0;
      }
    }
  }
  iVar5 = _Mtx_unlock(lVar11);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  return iVar4;
}

