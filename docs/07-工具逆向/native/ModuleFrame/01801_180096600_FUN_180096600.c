
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_180096600(undefined8 param_1,undefined4 param_2,undefined8 *param_3,undefined8 param_4,
                 undefined1 param_5)

{
  longlong *plVar1;
  int *piVar2;
  bool bVar3;
  longlong lVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  undefined4 *puVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  undefined8 uVar11;
  int iVar12;
  undefined1 auStack_108 [32];
  undefined8 local_e8;
  undefined8 *local_e0;
  undefined8 *local_d8;
  int *local_d0;
  undefined8 *local_c8;
  int local_c0;
  int local_b8;
  undefined4 local_b4;
  undefined8 local_b0;
  undefined8 local_a8;
  undefined8 local_a0;
  void *local_98 [3];
  ulonglong local_80;
  void *local_78 [3];
  ulonglong local_60;
  ulonglong local_58;
  
  local_a0 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  iVar12 = 0;
  local_b8 = 0;
  bVar3 = false;
  local_a8 = param_1;
  while( true ) {
    uVar11 = local_a8;
    local_b0 = 0;
    local_b4 = 0;
    local_d0 = &local_b8;
    local_d8 = (undefined8 *)&local_b4;
    local_e0 = &local_b0;
    local_e8 = param_4;
    iVar7 = FUN_180098060();
    if (iVar7 != 0) {
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 == '\0') {
        return iVar7;
      }
      puVar10 = (undefined8 *)FUN_18008f870(local_78,iVar7);
      if (0xf < (ulonglong)puVar10[3]) {
        puVar10 = (undefined8 *)*puVar10;
      }
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar11 = FUN_18001db50();
      local_d0 = (int *)CONCAT44(local_d0._4_4_,iVar12);
      local_e0 = (undefined8 *)CONCAT44(local_e0._4_4_,param_2);
      local_e8 = CONCAT44(local_e8._4_4_,0x23e);
      local_d8 = param_3;
      local_c8 = puVar10;
      FUN_180015b40(uVar11,4,"[%s@%d] ##[Global %d]## GetPointset(%s, %d) failed, error code=%s",
                    "CGlobalVarBindingHandler::ProcessPointsetBinding");
      if (local_60 < 0x10) {
        return iVar7;
      }
      operator_delete(local_78[0]);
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
        local_d8 = (undefined8 *)FUN_180006450(param_3);
        local_c0 = local_b8;
        local_c8 = (undefined8 *)local_b0;
        local_d0 = (int *)CONCAT44(local_d0._4_4_,iVar12);
        local_e0 = (undefined8 *)CONCAT44(local_e0._4_4_,param_2);
        local_e8 = CONCAT44(local_e8._4_4_,0x242);
        FUN_180015b40(&DAT_1802b2230,0,
                      "[%s@%d] ##[Global %d]## GetPointset(%s, %d), value=%llu, count=%d",
                      "CGlobalVarBindingHandler::ProcessPointsetBinding");
      }
    }
    if (!bVar3) {
      iVar7 = FUN_18009a900();
      if ((iVar7 != 0) && (cVar6 = FUN_18001dbc0(4), cVar6 != '\0')) {
        puVar8 = (undefined4 *)FUN_180006450(param_3);
        uVar9 = FUN_18001db50();
        local_d0 = (int *)CONCAT44(local_d0._4_4_,iVar7);
        local_e0 = (undefined8 *)CONCAT44(local_e0._4_4_,param_2);
        local_e8 = CONCAT44(local_e8._4_4_,0x24a);
        local_d8 = (undefined8 *)puVar8;
        FUN_180015b40(uVar9,4,
                      "[%s@%d] ##[Global %d]## pointset field name[%s] clear fail, return %x",
                      "CGlobalVarBindingHandler::ProcessPointsetBinding");
      }
      bVar3 = true;
    }
    local_d0 = (int *)CONCAT71(local_d0._1_7_,param_5);
    local_e0._0_4_ = local_b4;
    local_e8 = local_b0;
    iVar7 = FUN_180098f20(uVar11,param_2,param_3,iVar12);
    if (iVar7 != 0) break;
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
        local_d8 = (undefined8 *)FUN_180006450(param_3);
        local_c8 = (undefined8 *)local_b0;
        local_d0 = (int *)CONCAT44(local_d0._4_4_,iVar12);
        local_e0 = (undefined8 *)CONCAT44(local_e0._4_4_,param_2);
        local_e8 = CONCAT44(local_e8._4_4_,0x256);
        FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] ##[Global %d]## SetGlobalVarPointset(%s, %d, %llu)",
                      "CGlobalVarBindingHandler::ProcessPointsetBinding");
      }
    }
    iVar12 = iVar12 + 1;
    if (local_b8 <= iVar12) {
      return 0;
    }
  }
  cVar6 = FUN_18001dbc0(4);
  if (cVar6 == '\0') {
    return iVar7;
  }
  puVar10 = (undefined8 *)FUN_18008f870(local_98,iVar7);
  if (0xf < (ulonglong)puVar10[3]) {
    puVar10 = (undefined8 *)*puVar10;
  }
  if (0xf < (ulonglong)param_3[3]) {
    param_3 = (undefined8 *)*param_3;
  }
  uVar11 = FUN_18001db50();
  local_d0 = (int *)CONCAT44(local_d0._4_4_,iVar12);
  local_e0 = (undefined8 *)CONCAT44(local_e0._4_4_,param_2);
  local_e8 = CONCAT44(local_e8._4_4_,0x252);
  local_d8 = param_3;
  local_c8 = puVar10;
  FUN_180015b40(uVar11,4,"[%s@%d] ##[Global %d]## SetPointset(%s, %d) failed, error code=%s",
                "CGlobalVarBindingHandler::ProcessPointsetBinding");
  if (local_80 < 0x10) {
    return iVar7;
  }
  operator_delete(local_98[0]);
  return iVar7;
}

