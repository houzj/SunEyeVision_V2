
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_1800bae00(undefined8 param_1,undefined4 param_2,undefined8 *param_3,undefined8 param_4)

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
  undefined4 uVar11;
  undefined1 auStack_f8 [32];
  undefined8 local_d8;
  undefined8 *local_d0;
  undefined8 *local_c8;
  undefined8 local_c0;
  undefined8 *local_b8;
  undefined4 local_b0;
  undefined4 local_a8 [2];
  undefined8 local_a0;
  undefined8 local_98;
  void *local_90 [3];
  ulonglong local_78;
  void *local_70 [3];
  ulonglong local_58;
  ulonglong local_50;
  
  local_98 = 0xfffffffffffffffe;
  local_50 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  local_a0 = 0;
  local_a8[0] = 0;
  local_c8 = (undefined8 *)local_a8;
  local_d0 = &local_a0;
  local_d8 = param_4;
  iVar7 = FUN_1800bc0b0();
  if (iVar7 != 0) {
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 == '\0') {
      return iVar7;
    }
    local_b8 = (undefined8 *)FUN_18008f870(local_90,iVar7);
    if (0xf < (ulonglong)local_b8[3]) {
      local_b8 = (undefined8 *)*local_b8;
    }
    if (0xf < (ulonglong)param_3[3]) {
      param_3 = (undefined8 *)*param_3;
    }
    uVar8 = FUN_18001db50();
    local_c0 = (ulonglong)local_c0._4_4_ << 0x20;
    local_d0 = (undefined8 *)CONCAT44(local_d0._4_4_,param_2);
    local_d8 = CONCAT44(local_d8._4_4_,0xb4);
    local_c8 = param_3;
    FUN_180015b40(uVar8,4,"[%s@%d] ##[Module %d]## GetBindingDouble(%s, %d) failed, error code=%s",
                  "CModuleParamBindingHandler::ProcessDoubleBinding");
    if (local_78 < 0x10) {
      return iVar7;
    }
    operator_delete(local_90[0]);
    return iVar7;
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
      local_c8 = (undefined8 *)FUN_180006450(param_3);
      local_b0 = local_a8[0];
      uVar10 = (undefined4)local_a0;
      uVar11 = (undefined4)((ulonglong)local_a0 >> 0x20);
      local_b8 = (undefined8 *)local_a0;
      local_c0 = (ulonglong)local_c0._4_4_ << 0x20;
      local_d0 = (undefined8 *)CONCAT44(local_d0._4_4_,param_2);
      local_d8 = CONCAT44(local_d8._4_4_,0xb8);
      FUN_180015b40(&DAT_1802b2230,0,
                    "[%s@%d] ##[Module %d]## GetBindingDouble(%s, %d), value=%.15f, count=%d",
                    "CModuleParamBindingHandler::ProcessDoubleBinding");
      goto LAB_1800bb081;
    }
  }
  uVar10 = (undefined4)local_a0;
  uVar11 = (undefined4)((ulonglong)local_a0 >> 0x20);
LAB_1800bb081:
  iVar7 = FUN_1800bcb80();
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
        local_c8 = (undefined8 *)FUN_180006450(param_3);
        local_c0 = local_a0;
        local_d0 = (undefined8 *)CONCAT44(local_d0._4_4_,param_2);
        local_d8 = CONCAT44(local_d8._4_4_,0xc1);
        FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] ##[Module %d]## SetModuleParamDouble(%s, %.15f)",
                      "CModuleParamBindingHandler::ProcessDoubleBinding");
      }
    }
  }
  else {
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      puVar9 = (undefined8 *)FUN_18008f870(local_70,iVar7);
      if (0xf < (ulonglong)puVar9[3]) {
        puVar9 = (undefined8 *)*puVar9;
      }
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar8 = FUN_18001db50();
      local_c0 = CONCAT44(uVar11,uVar10);
      local_d0 = (undefined8 *)CONCAT44(local_d0._4_4_,param_2);
      local_d8 = CONCAT44(local_d8._4_4_,0xbd);
      local_c8 = param_3;
      local_b8 = puVar9;
      FUN_180015b40(uVar8,4,
                    "[%s@%d] ##[Module %d]## SetModuleParamDouble(%s, %.15f) failed, error code=%s",
                    "CModuleParamBindingHandler::ProcessDoubleBinding");
      if (0xf < local_58) {
        operator_delete(local_70[0]);
      }
    }
  }
  return iVar7;
}

