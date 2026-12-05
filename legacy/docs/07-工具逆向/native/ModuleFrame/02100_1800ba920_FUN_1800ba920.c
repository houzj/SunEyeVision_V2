
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_1800ba920(undefined8 param_1,undefined4 param_2,undefined8 *param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  double dVar4;
  longlong lVar5;
  longlong *plVar6;
  char cVar7;
  int iVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  float fVar11;
  undefined1 auStack_108 [32];
  undefined8 local_e8;
  float *local_e0;
  undefined8 *local_d8;
  undefined8 local_d0;
  undefined8 *local_c8;
  undefined4 local_c0;
  float local_b8;
  undefined4 local_b4;
  undefined8 local_b0;
  void *local_a8 [3];
  ulonglong local_90;
  void *local_88 [3];
  ulonglong local_70;
  ulonglong local_68;
  
  local_b0 = 0xfffffffffffffffe;
  local_68 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  local_b8 = 0.0;
  local_b4 = 0;
  local_d8 = (undefined8 *)&local_b4;
  local_e0 = &local_b8;
  local_e8 = param_4;
  iVar8 = FUN_1800bbc80();
  if (iVar8 == 0) {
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
    plVar6 = DAT_1802b2240;
    lVar5 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar5 == 0) {
      fVar11 = local_b8;
      if (plVar6 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar6 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar6)(plVar6);
          LOCK();
          piVar2 = (int *)((longlong)plVar6 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          fVar11 = local_b8;
          if (*piVar2 == 0) {
            (**(code **)(*plVar6 + 8))(plVar6);
            fVar11 = local_b8;
          }
        }
      }
    }
    else {
      iVar8 = *(int *)(lVar5 + 0x40);
      if (plVar6 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar6 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar6)(plVar6);
          LOCK();
          piVar2 = (int *)((longlong)plVar6 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar6 + 8))(plVar6);
          }
        }
      }
      fVar11 = local_b8;
      if (iVar8 < 1) {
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
        fVar11 = local_b8;
        dVar4 = (double)local_b8;
        local_d8 = (undefined8 *)FUN_180006450(param_3);
        local_c0 = local_b4;
        local_d0 = (double)((ulonglong)local_d0._4_4_ << 0x20);
        local_e0 = (float *)CONCAT44(local_e0._4_4_,param_2);
        local_e8 = CONCAT44(local_e8._4_4_,0x98);
        local_c8 = (undefined8 *)dVar4;
        FUN_180015b40(&DAT_1802b2230,0,
                      "[%s@%d] ##[Module %d]## GetBindingFloat(%s, %d), value=%.3f, count=%d",
                      "CModuleParamBindingHandler::ProcessFloatBinding");
      }
    }
    iVar8 = FUN_1800bcac0();
    if (iVar8 == 0) {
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
      plVar6 = DAT_1802b2240;
      lVar5 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar5 == 0) {
        if (plVar6 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar6 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar6)(plVar6);
            LOCK();
            piVar2 = (int *)((longlong)plVar6 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar6 + 8))(plVar6);
            }
          }
        }
      }
      else {
        iVar3 = *(int *)(lVar5 + 0x40);
        if (plVar6 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar6 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar6)(plVar6);
            LOCK();
            piVar2 = (int *)((longlong)plVar6 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar6 + 8))(plVar6);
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
          dVar4 = (double)local_b8;
          local_d8 = (undefined8 *)FUN_180006450(param_3);
          local_e0 = (float *)CONCAT44(local_e0._4_4_,param_2);
          local_e8 = CONCAT44(local_e8._4_4_,0xa1);
          local_d0 = dVar4;
          FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] ##[Module %d]## SetModuleParamFloat(%s, %.3f)",
                        "CModuleParamBindingHandler::ProcessFloatBinding");
        }
      }
    }
    else {
      cVar7 = FUN_18001dbc0(4);
      if (cVar7 != '\0') {
        puVar10 = (undefined8 *)FUN_18008f870(local_88,iVar8);
        if (0xf < (ulonglong)puVar10[3]) {
          puVar10 = (undefined8 *)*puVar10;
        }
        if (0xf < (ulonglong)param_3[3]) {
          param_3 = (undefined8 *)*param_3;
        }
        uVar9 = FUN_18001db50();
        local_e0 = (float *)CONCAT44(local_e0._4_4_,param_2);
        local_e8 = CONCAT44(local_e8._4_4_,0x9d);
        local_d8 = param_3;
        local_d0 = (double)fVar11;
        local_c8 = puVar10;
        FUN_180015b40(uVar9,4,
                      "[%s@%d] ##[Module %d]## SetModuleParamFloat(%s, %.3f) failed, error code=%s",
                      "CModuleParamBindingHandler::ProcessFloatBinding");
        if (0xf < local_70) {
          operator_delete(local_88[0]);
        }
      }
    }
  }
  else {
    cVar7 = FUN_18001dbc0(4);
    if (cVar7 != '\0') {
      local_c8 = (undefined8 *)FUN_18008f870(local_a8,iVar8);
      if (0xf < (ulonglong)local_c8[3]) {
        local_c8 = (undefined8 *)*local_c8;
      }
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar9 = FUN_18001db50();
      local_d0 = (double)((ulonglong)local_d0._4_4_ << 0x20);
      local_e0 = (float *)CONCAT44(local_e0._4_4_,param_2);
      local_e8 = CONCAT44(local_e8._4_4_,0x94);
      local_d8 = param_3;
      FUN_180015b40(uVar9,4,"[%s@%d] ##[Module %d]## GetBindingFloat(%s, %d) failed, error code=%s",
                    "CModuleParamBindingHandler::ProcessFloatBinding");
      if (0xf < local_90) {
        operator_delete(local_a8[0]);
      }
    }
  }
  return iVar8;
}

