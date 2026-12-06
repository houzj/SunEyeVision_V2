
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_1800bb2d0(undefined8 param_1,undefined4 param_2,undefined8 *param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  int iVar4;
  char cVar5;
  int iVar6;
  longlong *plVar7;
  longlong *plVar8;
  undefined8 uVar9;
  longlong lVar10;
  undefined1 auStack_f8 [32];
  undefined8 local_d8;
  longlong *local_d0;
  undefined8 *local_c8;
  longlong *local_c0;
  longlong *local_b8;
  undefined4 local_b0;
  int local_a8;
  int local_a4;
  undefined4 local_a0 [2];
  longlong *local_98;
  undefined8 local_90;
  void *local_88 [3];
  ulonglong local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_90 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  local_98 = (longlong *)0x0;
  local_a4 = 0;
  local_a0[0] = 0;
  local_a8 = 0;
  plVar7 = operator_new(0x400);
  local_b8 = (longlong *)local_a0;
  local_c0 = (longlong *)&local_a4;
  local_c8 = (undefined8 *)CONCAT44(local_c8._4_4_,0x400);
  local_d8 = param_4;
  local_d0 = plVar7;
  local_98 = plVar7;
  iVar6 = FUN_1800bc4e0();
  if (iVar6 == -0x1fffffee) {
    local_a8 = iVar6;
    if (plVar7 != (longlong *)0x0) {
      operator_delete__(plVar7);
      local_98 = (longlong *)0x0;
    }
    iVar6 = local_a4;
    plVar7 = operator_new((longlong)local_a4);
    local_b8 = (longlong *)local_a0;
    local_c0 = (longlong *)&local_a4;
    local_c8 = (undefined8 *)CONCAT44(local_c8._4_4_,iVar6);
    local_d8 = param_4;
    local_d0 = plVar7;
    local_98 = plVar7;
    iVar6 = FUN_1800bc4e0();
  }
  local_a8 = iVar6;
  if (iVar6 == 0) {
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
    plVar8 = DAT_1802b2240;
    lVar10 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar10 == 0) {
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar8)(plVar8);
          LOCK();
          piVar2 = (int *)((longlong)plVar8 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar8 + 8))(plVar8);
          }
        }
      }
    }
    else {
      iVar6 = *(int *)(lVar10 + 0x40);
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar8)(plVar8);
          LOCK();
          piVar2 = (int *)((longlong)plVar8 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar8 + 8))(plVar8);
          }
        }
      }
      if (iVar6 < 1) {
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
        local_b0 = local_a0[0];
        local_c0 = (longlong *)((ulonglong)local_c0 & 0xffffffff00000000);
        local_d0 = (longlong *)CONCAT44(local_d0._4_4_,param_2);
        local_d8 = CONCAT44(local_d8._4_4_,0xf0);
        local_b8 = plVar7;
        FUN_180015b40(&DAT_1802b2230,0,
                      "[%s@%d] ##[Module %d]## GetBindingString(%s, %d), value=%s, count=%d",
                      "CModuleParamBindingHandler::ProcessStringBinding");
      }
    }
    if (plVar7 == (longlong *)0x0) {
      local_a8 = -0x1fffffff;
    }
    else {
      lVar10 = -1;
      do {
        lVar10 = lVar10 + 1;
      } while (*(char *)((longlong)plVar7 + lVar10) != '\0');
      local_d8 = CONCAT44(local_d8._4_4_,(int)lVar10);
      iVar6 = FUN_1800bcc30();
      local_a8 = iVar6;
      if (iVar6 == 0) {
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
        plVar8 = DAT_1802b2240;
        lVar10 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar10 == 0) {
          if (plVar8 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar8 + 1;
            lVar10 = *plVar1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)lVar10 == 1) {
              (**(code **)*plVar8)(plVar8);
              LOCK();
              piVar2 = (int *)((longlong)plVar8 + 0xc);
              iVar3 = *piVar2;
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (iVar3 == 1) {
                (**(code **)(*plVar8 + 8))(plVar8);
              }
            }
          }
        }
        else {
          iVar3 = *(int *)(lVar10 + 0x40);
          if (plVar8 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar8 + 1;
            lVar10 = *plVar1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)lVar10 == 1) {
              (**(code **)*plVar8)(plVar8);
              LOCK();
              piVar2 = (int *)((longlong)plVar8 + 0xc);
              iVar4 = *piVar2;
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (iVar4 == 1) {
                (**(code **)(*plVar8 + 8))(plVar8);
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
            local_d0 = (longlong *)CONCAT44(local_d0._4_4_,param_2);
            local_d8 = CONCAT44(local_d8._4_4_,0xf9);
            local_c0 = plVar7;
            FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] ##[Module %d]## SetModuleParamString(%s, %s)",
                          "CModuleParamBindingHandler::ProcessStringBinding");
          }
        }
        goto LAB_1800bb825;
      }
    }
    iVar6 = local_a8;
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      plVar8 = (longlong *)FUN_18008f870(local_68,iVar6);
      if (0xf < (ulonglong)plVar8[3]) {
        plVar8 = (longlong *)*plVar8;
      }
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar9 = FUN_18001db50();
      local_d0 = (longlong *)CONCAT44(local_d0._4_4_,param_2);
      local_d8 = CONCAT44(local_d8._4_4_,0xf5);
      local_c8 = param_3;
      local_c0 = plVar7;
      local_b8 = plVar8;
      FUN_180015b40(uVar9,4,
                    "[%s@%d] ##[Module %d]## SetModuleParamString(%s, %s) failed, error code=%s",
                    "CModuleParamBindingHandler::ProcessStringBinding");
      if (0xf < local_50) {
        operator_delete(local_68[0]);
      }
    }
  }
  else {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      plVar8 = (longlong *)FUN_18008f870(local_88,iVar6);
      if (0xf < (ulonglong)plVar8[3]) {
        plVar8 = (longlong *)*plVar8;
      }
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar9 = FUN_18001db50();
      local_c0 = (longlong *)((ulonglong)local_c0 & 0xffffffff00000000);
      local_d0 = (longlong *)CONCAT44(local_d0._4_4_,param_2);
      local_d8 = CONCAT44(local_d8._4_4_,0xec);
      local_c8 = param_3;
      local_b8 = plVar8;
      FUN_180015b40(uVar9,4,"[%s@%d] ##[Module %d]## GetBindingString(%s, %d) failed, error code=%s"
                    ,"CModuleParamBindingHandler::ProcessStringBinding");
      if (0xf < local_70) {
        operator_delete(local_88[0]);
      }
    }
  }
LAB_1800bb825:
  if (plVar7 != (longlong *)0x0) {
    operator_delete__(plVar7);
  }
  return iVar6;
}

