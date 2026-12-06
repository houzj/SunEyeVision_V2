
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_180095350(longlong param_1,undefined4 param_2,undefined8 *param_3,undefined8 param_4,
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
  undefined4 uVar14;
  undefined1 auStack_118 [32];
  undefined8 local_f8;
  undefined8 *local_f0;
  int *local_e8;
  int local_e0;
  undefined8 *local_d8;
  int local_d0;
  undefined4 local_c8 [2];
  int local_c0 [2];
  undefined8 local_b8;
  undefined8 local_b0;
  void *local_a8 [3];
  ulonglong local_90;
  void *local_88 [3];
  ulonglong local_70;
  ulonglong local_68;
  
  local_b0 = 0xfffffffffffffffe;
  local_68 = DAT_1802a6230 ^ (ulonglong)auStack_118;
  uVar7 = 0;
  uVar11 = 0;
  local_b8 = 0;
  local_c0[0] = 0;
  uVar12 = uVar7;
  local_c8[0] = param_2;
  if (param_5 != '\0') {
    lVar6 = FUN_18009aab0(param_1 + 0x18,local_c8);
    uVar7 = FUN_180007510(*(undefined8 *)(lVar6 + 0x18));
    FUN_18003fca0(uVar7,"double");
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
  do {
    local_e8 = local_c0;
    local_f0 = &local_b8;
    iVar10 = (int)uVar12;
    local_f8 = param_4;
    iVar5 = FUN_180097730();
    if (iVar5 != 0) {
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 == '\0') {
        return iVar5;
      }
      puVar8 = (undefined8 *)FUN_18008f870(local_88,iVar5);
      if (0xf < (ulonglong)puVar8[3]) {
        puVar8 = (undefined8 *)*puVar8;
      }
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar9 = FUN_18001db50();
      local_f0 = (undefined8 *)CONCAT44(local_f0._4_4_,local_c8[0]);
      local_f8 = CONCAT44(local_f8._4_4_,0x149);
      local_e8 = (int *)param_3;
      local_e0 = iVar10;
      local_d8 = puVar8;
      FUN_180015b40(uVar9,4,"[%s@%d] ##[Global %d]## GetFloat(%s, %d) failed, error code=%s",
                    "CGlobalVarBindingHandler::ProcessDoubleBinding");
      if (local_70 < 0x10) {
        return iVar5;
      }
      operator_delete(local_88[0]);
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
LAB_1800955bd:
      uVar13 = (undefined4)local_b8;
      uVar14 = (undefined4)((ulonglong)local_b8 >> 0x20);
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
      if (0 < iVar5) goto LAB_1800955bd;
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
      local_e8 = (int *)FUN_180006450(param_3);
      local_d0 = local_c0[0];
      uVar13 = (undefined4)local_b8;
      uVar14 = (undefined4)((ulonglong)local_b8 >> 0x20);
      local_d8 = (undefined8 *)local_b8;
      local_f0 = (undefined8 *)CONCAT44(local_f0._4_4_,local_c8[0]);
      local_f8 = CONCAT44(local_f8._4_4_,0x14d);
      local_e0 = iVar10;
      FUN_180015b40(&DAT_1802b2230,0,
                    "[%s@%d] ##[Global %d]## GetFloat(%s, %d), value=%.3f, count=%d",
                    "CGlobalVarBindingHandler::ProcessDoubleBinding");
    }
    if (param_5 != '\0') {
      if (*(int *)(uVar7 + 0x78) == *(int *)(uVar7 + 0x7c)) {
        FUN_18000efb0(uVar7 + 0x78,*(int *)(uVar7 + 0x7c) + 1);
      }
      *(ulonglong *)(*(longlong *)(uVar7 + 0x80) + 8 + (longlong)*(int *)(uVar7 + 0x78) * 8) =
           CONCAT44(uVar14,uVar13);
      *(int *)(uVar7 + 0x78) = *(int *)(uVar7 + 0x78) + 1;
    }
    local_f8._0_4_ = uVar13;
    local_f8._4_4_ = uVar14;
    iVar5 = FUN_180098a70();
    if (iVar5 != 0) {
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 == '\0') {
        return iVar5;
      }
      puVar8 = (undefined8 *)FUN_18008f870(local_a8,iVar5);
      if (0xf < (ulonglong)puVar8[3]) {
        puVar8 = (undefined8 *)*puVar8;
      }
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar9 = FUN_18001db50();
      local_f0 = (undefined8 *)CONCAT44(local_f0._4_4_,local_c8[0]);
      local_f8 = CONCAT44(local_f8._4_4_,0x159);
      local_e8 = (int *)param_3;
      local_e0 = iVar10;
      local_d8 = puVar8;
      FUN_180015b40(uVar9,4,"[%s@%d] ##[Global %d]## SetFloat(%s, %d) failed, error code=%s",
                    "CGlobalVarBindingHandler::ProcessDoubleBinding");
      if (local_90 < 0x10) {
        return iVar5;
      }
      operator_delete(local_a8[0]);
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
        local_e8 = (int *)FUN_180006450(param_3);
        local_d8 = (undefined8 *)local_b8;
        local_f0 = (undefined8 *)CONCAT44(local_f0._4_4_,local_c8[0]);
        local_f8 = CONCAT44(local_f8._4_4_,0x15d);
        local_e0 = iVar10;
        FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] ##[Global %d]## SetGlobalVarFloat(%s, %d, %.3f)",
                      "CGlobalVarBindingHandler::ProcessDoubleBinding");
      }
    }
    uVar12 = (ulonglong)(iVar10 + 1U);
    if (local_c0[0] <= (int)(iVar10 + 1U)) {
      return 0;
    }
  } while( true );
}

