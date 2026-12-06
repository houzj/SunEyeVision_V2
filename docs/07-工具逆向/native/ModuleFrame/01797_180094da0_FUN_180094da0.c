
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_180094da0(longlong param_1,undefined4 param_2,undefined8 *param_3,undefined8 param_4,
                 char param_5)

{
  longlong *plVar1;
  int *piVar2;
  double dVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  longlong lVar7;
  ulonglong uVar8;
  undefined8 *puVar9;
  undefined8 uVar10;
  int iVar11;
  ulonglong uVar12;
  ulonglong uVar13;
  float fVar14;
  undefined1 auStack_118 [32];
  undefined8 local_f8;
  float *local_f0;
  int *local_e8;
  int local_e0;
  undefined8 *local_d8;
  int local_d0;
  undefined4 local_c8 [2];
  float local_c0;
  int local_bc [3];
  void *local_b0 [3];
  ulonglong local_98;
  void *local_90 [3];
  ulonglong local_78;
  ulonglong local_70;
  
  local_bc[1] = -2;
  local_bc[2] = -1;
  local_70 = DAT_1802a6230 ^ (ulonglong)auStack_118;
  uVar8 = 0;
  uVar12 = 0;
  local_c0 = 0.0;
  local_bc[0] = 0;
  uVar13 = uVar8;
  local_c8[0] = param_2;
  if (param_5 != '\0') {
    lVar7 = FUN_18009aab0(param_1 + 0x18,local_c8);
    uVar8 = FUN_180007510(*(undefined8 *)(lVar7 + 0x18));
    FUN_18003fca0(uVar8,"float");
    *(uint *)(uVar8 + 0x10) = *(uint *)(uVar8 + 0x10) | 1;
    puVar9 = *(undefined8 **)(uVar8 + 0x18);
    uVar13 = uVar12;
    if (puVar9 == DAT_1802b15e8) {
      FUN_180001ac0(uVar8 + 0x18,param_3);
    }
    else if (puVar9 != param_3) {
      FUN_180006470(puVar9,param_3,0,0xffffffffffffffff);
    }
  }
  while( true ) {
    local_e8 = local_bc;
    local_f0 = &local_c0;
    iVar11 = (int)uVar13;
    local_f8 = param_4;
    iVar6 = FUN_180097410();
    if (iVar6 != 0) {
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 == '\0') {
        return iVar6;
      }
      puVar9 = (undefined8 *)FUN_18008f870(local_90,iVar6);
      if (0xf < (ulonglong)puVar9[3]) {
        puVar9 = (undefined8 *)*puVar9;
      }
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar10 = FUN_18001db50();
      local_f0 = (float *)CONCAT44(local_f0._4_4_,local_c8[0]);
      local_f8 = CONCAT44(local_f8._4_4_,0xff);
      local_e8 = (int *)param_3;
      local_e0 = iVar11;
      local_d8 = puVar9;
      FUN_180015b40(uVar10,4,"[%s@%d] ##[Global %d]## GetFloat(%s, %d) failed, error code=%s",
                    "CGlobalVarBindingHandler::ProcessFloatBinding");
      if (local_78 < 0x10) {
        return iVar6;
      }
      operator_delete(local_90[0]);
      return iVar6;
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
    plVar4 = DAT_1802b2240;
    lVar7 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar7 == 0) {
      fVar14 = local_c0;
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar4 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          fVar14 = local_c0;
          if (*piVar2 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
            fVar14 = local_c0;
          }
        }
      }
    }
    else {
      iVar6 = *(int *)(lVar7 + 0x40);
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar4 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
          }
        }
      }
      fVar14 = local_c0;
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
        fVar14 = local_c0;
        dVar3 = (double)local_c0;
        local_e8 = (int *)FUN_180006450(param_3);
        local_d0 = local_bc[0];
        local_f0 = (float *)CONCAT44(local_f0._4_4_,local_c8[0]);
        local_f8 = CONCAT44(local_f8._4_4_,0x103);
        local_e0 = iVar11;
        local_d8 = (undefined8 *)dVar3;
        FUN_180015b40(&DAT_1802b2230,0,
                      "[%s@%d] ##[Global %d]## GetFloat(%s, %d), value=%.3f, count=%d",
                      "CGlobalVarBindingHandler::ProcessFloatBinding");
      }
    }
    if (param_5 != '\0') {
      if (*(int *)(uVar8 + 0x40) == *(int *)(uVar8 + 0x44)) {
        FUN_18000ee00(uVar8 + 0x40,*(int *)(uVar8 + 0x44) + 1);
      }
      *(float *)(*(longlong *)(uVar8 + 0x48) + 8 + (longlong)*(int *)(uVar8 + 0x40) * 4) = fVar14;
      *(int *)(uVar8 + 0x40) = *(int *)(uVar8 + 0x40) + 1;
    }
    local_f8._0_4_ = fVar14;
    iVar6 = FUN_1800988e0();
    if (iVar6 != 0) break;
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
    plVar4 = DAT_1802b2240;
    lVar7 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar7 == 0) {
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar4 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
          }
        }
      }
    }
    else {
      iVar6 = *(int *)(lVar7 + 0x40);
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar4 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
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
        dVar3 = (double)local_c0;
        local_e8 = (int *)FUN_180006450(param_3);
        local_f0 = (float *)CONCAT44(local_f0._4_4_,local_c8[0]);
        local_f8 = CONCAT44(local_f8._4_4_,0x124);
        local_e0 = iVar11;
        local_d8 = (undefined8 *)dVar3;
        FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] ##[Global %d]## SetGlobalVarFloat(%s, %d, %.3f)",
                      "CGlobalVarBindingHandler::ProcessFloatBinding");
      }
    }
    uVar13 = (ulonglong)(iVar11 + 1U);
    if (local_bc[0] <= (int)(iVar11 + 1U)) {
      return 0;
    }
  }
  cVar5 = FUN_18001dbc0(4);
  if (cVar5 == '\0') {
    return iVar6;
  }
  puVar9 = (undefined8 *)FUN_18008f870(local_b0,iVar6);
  if (0xf < (ulonglong)puVar9[3]) {
    puVar9 = (undefined8 *)*puVar9;
  }
  if (0xf < (ulonglong)param_3[3]) {
    param_3 = (undefined8 *)*param_3;
  }
  uVar10 = FUN_18001db50();
  local_f0 = (float *)CONCAT44(local_f0._4_4_,local_c8[0]);
  local_f8 = CONCAT44(local_f8._4_4_,0x120);
  local_e8 = (int *)param_3;
  local_e0 = iVar11;
  local_d8 = puVar9;
  FUN_180015b40(uVar10,4,"[%s@%d] ##[Global %d]## SetFloat(%s, %d) failed, error code=%s",
                "CGlobalVarBindingHandler::ProcessFloatBinding");
  if (local_98 < 0x10) {
    return iVar6;
  }
  operator_delete(local_b0[0]);
  return iVar6;
}

