
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_1800ba470(undefined8 param_1,undefined4 param_2,undefined8 *param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong lVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  undefined4 uVar10;
  undefined1 auStack_e8 [32];
  undefined8 local_c8;
  undefined4 *local_c0;
  undefined8 *local_b8;
  undefined4 local_b0;
  undefined8 *local_a8;
  undefined4 local_a0;
  undefined4 local_98;
  undefined4 local_94;
  undefined8 local_90;
  void *local_88 [3];
  ulonglong local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_90 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  local_98 = 0;
  local_94 = 0;
  local_b8 = (undefined8 *)&local_94;
  local_c0 = &local_98;
  local_c8 = param_4;
  iVar7 = FUN_1800bb860();
  if (iVar7 == 0) {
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
    lVar4 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar4 == 0) {
      uVar10 = local_98;
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          uVar10 = local_98;
          if (*piVar2 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
            uVar10 = local_98;
          }
        }
      }
    }
    else {
      iVar7 = *(int *)(lVar4 + 0x40);
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
          }
        }
      }
      uVar10 = local_98;
      if (iVar7 < 1) {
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
        local_b8 = (undefined8 *)FUN_180006450(param_3);
        uVar10 = local_98;
        local_a0 = local_94;
        local_a8 = (undefined8 *)CONCAT44(local_a8._4_4_,local_98);
        local_b0 = 0;
        local_c0 = (undefined4 *)CONCAT44(local_c0._4_4_,param_2);
        local_c8 = CONCAT44(local_c8._4_4_,0x77);
        FUN_180015b40(&DAT_1802b2230,0,
                      "[%s@%d] ##[Module %d]## GetBindingInt(%s, %d), value=%d, count=%d",
                      "CModuleParamBindingHandler::ProcessIntBinding");
      }
    }
    iVar7 = FUN_1800bca10();
    if (iVar7 == 0) {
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
      lVar4 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar4 == 0) {
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar5 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar5)(plVar5);
            LOCK();
            piVar2 = (int *)((longlong)plVar5 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar5 + 8))(plVar5);
            }
          }
        }
      }
      else {
        iVar3 = *(int *)(lVar4 + 0x40);
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar5 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar5)(plVar5);
            LOCK();
            piVar2 = (int *)((longlong)plVar5 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar5 + 8))(plVar5);
            }
          }
        }
        if (iVar3 < 1) {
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
          local_b8 = (undefined8 *)FUN_180006450(param_3);
          local_b0 = local_98;
          local_c0 = (undefined4 *)CONCAT44(local_c0._4_4_,param_2);
          local_c8 = CONCAT44(local_c8._4_4_,0x80);
          FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] ##[Module %d]## SetModuleParamInt(%s, %d)",
                        "CModuleParamBindingHandler::ProcessIntBinding");
        }
      }
    }
    else {
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 != '\0') {
        puVar9 = (undefined8 *)FUN_18008f870(local_68,iVar7);
        if (0xf < (ulonglong)puVar9[3]) {
          puVar9 = (undefined8 *)*puVar9;
        }
        if (0xf < (ulonglong)param_3[3]) {
          param_3 = (undefined8 *)*param_3;
        }
        uVar8 = FUN_18001db50();
        local_c0 = (undefined4 *)CONCAT44(local_c0._4_4_,param_2);
        local_c8 = CONCAT44(local_c8._4_4_,0x7c);
        local_b8 = param_3;
        local_b0 = uVar10;
        local_a8 = puVar9;
        FUN_180015b40(uVar8,4,
                      "[%s@%d] ##[Module %d]## SetModuleParamInt(%s, %d) failed, error code=%s",
                      "CModuleParamBindingHandler::ProcessIntBinding");
        if (0xf < local_50) {
          operator_delete(local_68[0]);
        }
      }
    }
  }
  else {
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      local_a8 = (undefined8 *)FUN_18008f870(local_88,iVar7);
      if (0xf < (ulonglong)local_a8[3]) {
        local_a8 = (undefined8 *)*local_a8;
      }
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar8 = FUN_18001db50();
      local_b0 = 0;
      local_c0 = (undefined4 *)CONCAT44(local_c0._4_4_,param_2);
      local_c8 = CONCAT44(local_c8._4_4_,0x73);
      local_b8 = param_3;
      FUN_180015b40(uVar8,4,"[%s@%d] ##[Module %d]## GetBindingInt(%s, %d) failed, error code=%s",
                    "CModuleParamBindingHandler::ProcessIntBinding");
      if (0xf < local_70) {
        operator_delete(local_88[0]);
      }
    }
  }
  return iVar7;
}

