
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_180094820(longlong param_1,undefined4 param_2,undefined8 *param_3,undefined8 param_4,
                 char param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  longlong lVar6;
  ulonglong uVar7;
  undefined8 *puVar8;
  undefined8 uVar9;
  int iVar10;
  ulonglong uVar11;
  ulonglong uVar12;
  undefined4 uVar13;
  undefined1 auStack_f8 [32];
  undefined8 local_d8;
  undefined4 *local_d0;
  int *local_c8;
  int local_c0;
  undefined8 *local_b8;
  int local_b0;
  undefined4 local_a8 [2];
  undefined4 local_a0;
  int local_9c [3];
  void *local_90 [3];
  ulonglong local_78;
  void *local_70 [3];
  ulonglong local_58;
  ulonglong local_50;
  
  local_9c[1] = -2;
  local_9c[2] = -1;
  local_50 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  uVar7 = 0;
  uVar11 = 0;
  local_a0 = 0;
  local_9c[0] = 0;
  uVar12 = uVar7;
  local_a8[0] = param_2;
  if (param_5 != '\0') {
    lVar6 = FUN_18009aab0(param_1 + 0x18,local_a8);
    uVar7 = FUN_180007510(*(undefined8 *)(lVar6 + 0x18));
    FUN_18003fca0(uVar7,&DAT_180225d84);
    *(uint *)(uVar7 + 0x10) = *(uint *)(uVar7 + 0x10) | 1;
    puVar8 = *(undefined8 **)(uVar7 + 0x18);
    uVar12 = uVar11;
    if (puVar8 == DAT_1802b15e8) {
      FUN_180001ac0(uVar7 + 0x18,param_3);
    }
    else if (puVar8 != param_3) {
      FUN_180006470(puVar8,param_3,0,0xffffffffffffffff);
    }
  }
  while( true ) {
    local_c8 = local_9c;
    local_d0 = &local_a0;
    iVar10 = (int)uVar12;
    local_d8 = param_4;
    iVar5 = FUN_180097100();
    if (iVar5 != 0) {
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 == '\0') {
        return iVar5;
      }
      puVar8 = (undefined8 *)FUN_18008f870(local_70,iVar5);
      if (0xf < (ulonglong)puVar8[3]) {
        puVar8 = (undefined8 *)*puVar8;
      }
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar9 = FUN_18001db50();
      local_d0 = (undefined4 *)CONCAT44(local_d0._4_4_,local_a8[0]);
      local_d8 = CONCAT44(local_d8._4_4_,0xb2);
      local_c8 = (int *)param_3;
      local_c0 = iVar10;
      local_b8 = puVar8;
      FUN_180015b40(uVar9,4,"[%s@%d] ##[Global %d]## GetInt(%s, %d) failed, error code=%s",
                    "CGlobalVarBindingHandler::ProcessIntBinding");
      if (local_58 < 0x10) {
        return iVar5;
      }
      operator_delete(local_70[0]);
      return iVar5;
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
    plVar3 = DAT_1802b2240;
    lVar6 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar6 == 0) {
      uVar13 = local_a0;
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          uVar13 = local_a0;
          if (*piVar2 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
            uVar13 = local_a0;
          }
        }
      }
    }
    else {
      iVar5 = *(int *)(lVar6 + 0x40);
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
      uVar13 = local_a0;
      if (iVar5 < 1) {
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
        local_c8 = (int *)FUN_180006450(param_3);
        uVar13 = local_a0;
        local_b0 = local_9c[0];
        local_b8 = (undefined8 *)CONCAT44(local_b8._4_4_,local_a0);
        local_d0 = (undefined4 *)CONCAT44(local_d0._4_4_,local_a8[0]);
        local_d8 = CONCAT44(local_d8._4_4_,0xb6);
        local_c0 = iVar10;
        FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] ##[Global %d]## GetInt(%s, %d), value=%d, count=%d",
                      "CGlobalVarBindingHandler::ProcessIntBinding");
      }
    }
    if (param_5 != '\0') {
      if (*(int *)(uVar7 + 0x68) == *(int *)(uVar7 + 0x6c)) {
        FUN_18000ee00(uVar7 + 0x68,*(int *)(uVar7 + 0x6c) + 1);
      }
      *(undefined4 *)(*(longlong *)(uVar7 + 0x70) + 8 + (longlong)*(int *)(uVar7 + 0x68) * 4) =
           uVar13;
      *(int *)(uVar7 + 0x68) = *(int *)(uVar7 + 0x68) + 1;
    }
    local_d8._0_4_ = uVar13;
    iVar5 = FUN_180098750();
    if (iVar5 != 0) break;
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
    plVar3 = DAT_1802b2240;
    lVar6 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar6 == 0) {
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
    }
    else {
      iVar5 = *(int *)(lVar6 + 0x40);
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
      if (iVar5 < 1) {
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
        local_c8 = (int *)FUN_180006450(param_3);
        local_b8 = (undefined8 *)CONCAT44(local_b8._4_4_,local_a0);
        local_d0 = (undefined4 *)CONCAT44(local_d0._4_4_,local_a8[0]);
        local_d8 = CONCAT44(local_d8._4_4_,0xd7);
        local_c0 = iVar10;
        FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] ##[Global %d]## SetGlobalVarInt(%s, %d, %d)",
                      "CGlobalVarBindingHandler::ProcessIntBinding");
      }
    }
    uVar12 = (ulonglong)(iVar10 + 1U);
    if (local_9c[0] <= (int)(iVar10 + 1U)) {
      return 0;
    }
  }
  cVar4 = FUN_18001dbc0(4);
  if (cVar4 == '\0') {
    return iVar5;
  }
  puVar8 = (undefined8 *)FUN_18008f870(local_90,iVar5);
  if (0xf < (ulonglong)puVar8[3]) {
    puVar8 = (undefined8 *)*puVar8;
  }
  if (0xf < (ulonglong)param_3[3]) {
    param_3 = (undefined8 *)*param_3;
  }
  uVar9 = FUN_18001db50();
  local_d0 = (undefined4 *)CONCAT44(local_d0._4_4_,local_a8[0]);
  local_d8 = CONCAT44(local_d8._4_4_,0xd3);
  local_c8 = (int *)param_3;
  local_c0 = iVar10;
  local_b8 = puVar8;
  FUN_180015b40(uVar9,4,"[%s@%d] ##[Global %d]## SetInt(%s, %d) failed, error code=%s",
                "CGlobalVarBindingHandler::ProcessIntBinding");
  if (local_78 < 0x10) {
    return iVar5;
  }
  operator_delete(local_90[0]);
  return iVar5;
}

