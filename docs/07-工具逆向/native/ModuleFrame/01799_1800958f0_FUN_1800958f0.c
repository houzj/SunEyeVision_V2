
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x00018009602a) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_1800958f0(longlong param_1,undefined4 param_2,undefined8 *param_3,longlong *param_4,
                 char param_5)

{
  int *piVar1;
  undefined8 *puVar2;
  char cVar3;
  int iVar4;
  longlong lVar5;
  longlong *plVar6;
  longlong *plVar7;
  undefined8 uVar8;
  longlong *plVar9;
  longlong *plVar10;
  int iVar11;
  int iVar12;
  longlong *plVar13;
  longlong *plVar14;
  undefined1 auStack_118 [32];
  longlong *local_f8;
  longlong *local_f0;
  undefined8 *local_e8;
  int *local_e0;
  longlong *local_d8;
  int local_d0;
  undefined4 local_c8 [2];
  int local_c0;
  int local_bc;
  int local_b8;
  int local_b4;
  longlong *local_b0;
  longlong *local_a8;
  longlong *local_a0;
  undefined8 local_98;
  undefined8 local_90;
  void *local_88 [3];
  ulonglong local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_90 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_118;
  plVar14 = (longlong *)0x0;
  plVar13 = (longlong *)0x0;
  iVar11 = 0x400;
  local_b4 = 0x400;
  plVar10 = (longlong *)0x0;
  local_b0 = (longlong *)0x0;
  local_b8 = 0;
  local_bc = 0;
  local_c0 = 0;
  local_98 = 0;
  local_a0 = (longlong *)0x0;
  plVar7 = plVar14;
  plVar9 = plVar14;
  plVar6 = plVar14;
  local_c8[0] = param_2;
  local_a8 = param_4;
  if (param_5 != '\0') {
    lVar5 = FUN_18009aab0(param_1 + 0x18,local_c8);
    plVar6 = (longlong *)FUN_180007510(*(undefined8 *)(lVar5 + 0x18));
    local_a0 = plVar6;
    FUN_18003fca0(plVar6,"string");
    *(uint *)(plVar6 + 2) = *(uint *)(plVar6 + 2) | 1;
    puVar2 = (undefined8 *)plVar6[3];
    plVar7 = plVar10;
    plVar9 = plVar13;
    if (puVar2 == DAT_1802b15e8) {
      FUN_180001ac0(plVar6 + 3,param_3);
    }
    else if (puVar2 != param_3) {
      FUN_180006470(puVar2,param_3,0,0xffffffffffffffff);
    }
  }
  do {
    if ((plVar7 == (longlong *)0x0) &&
       (plVar7 = (longlong *)thunk_FUN_1801e90b0((longlong)iVar11,&DAT_1802b1a11), local_b0 = plVar7
       , plVar7 == (longlong *)0x0)) {
      cVar3 = FUN_18001dbc0(4);
      if (cVar3 != '\0') {
        uVar8 = FUN_18001db50();
        local_f8 = (longlong *)CONCAT44(local_f8._4_4_,0x18d);
        FUN_180015b40(uVar8,4,"[%s@%d] Alloc memory fail",
                      "CGlobalVarBindingHandler::ProcessStringBinding");
      }
      return -0x1ffffffd;
    }
    local_d8 = (longlong *)&local_bc;
    local_e0 = &local_b8;
    local_e8 = (undefined8 *)CONCAT44(local_e8._4_4_,iVar11);
    iVar12 = (int)plVar9;
    local_f8 = param_4;
    local_f0 = plVar7;
    iVar4 = FUN_180097a40();
    if (iVar4 == -0x1fffffee) {
      local_c0 = iVar4;
      if (plVar7 != (longlong *)0x0) {
        operator_delete__(plVar7);
      }
      iVar11 = local_b8;
      local_b4 = local_b8;
      plVar7 = (longlong *)thunk_FUN_1801e90b0((longlong)local_b8,&DAT_1802b1a11);
      local_b0 = plVar7;
      if (plVar7 == (longlong *)0x0) {
        cVar3 = FUN_18001dbc0(4);
        if (cVar3 != '\0') {
          uVar8 = FUN_18001db50();
          local_f8 = (longlong *)CONCAT44(local_f8._4_4_,0x1a2);
          FUN_180015b40(uVar8,4,"[%s@%d] Alloc memory fail",
                        "CGlobalVarBindingHandler::ProcessStringBinding");
        }
        return -0x1ffffffd;
      }
      local_d8 = (longlong *)&local_bc;
      local_e0 = &local_b8;
      local_e8 = (undefined8 *)CONCAT44(local_e8._4_4_,iVar11);
      local_f8 = local_a8;
      local_f0 = plVar7;
      iVar4 = FUN_180097a40();
    }
    local_c0 = iVar4;
    if (iVar4 != 0) {
      cVar3 = FUN_18001dbc0(4);
      if (cVar3 != '\0') {
        plVar9 = (longlong *)FUN_18008f870(local_88,iVar4);
        if (0xf < (ulonglong)plVar9[3]) {
          plVar9 = (longlong *)*plVar9;
        }
        if (0xf < (ulonglong)param_3[3]) {
          param_3 = (undefined8 *)*param_3;
        }
        uVar8 = FUN_18001db50();
        local_e0 = (int *)CONCAT44(local_e0._4_4_,iVar12);
        local_f0 = (longlong *)CONCAT44(local_f0._4_4_,local_c8[0]);
        local_f8 = (longlong *)CONCAT44(local_f8._4_4_,0x1ac);
        local_e8 = param_3;
        local_d8 = plVar9;
        FUN_180015b40(uVar8,4,"[%s@%d] ##[Global %d]## GetString(%s, %d) failed, error code=%s",
                      "CGlobalVarBindingHandler::ProcessStringBinding");
        if (0xf < local_70) {
          operator_delete(local_88[0]);
        }
      }
      break;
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
    plVar9 = DAT_1802b2240;
    lVar5 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar5 == 0) {
      if (plVar9 != (longlong *)0x0) {
        LOCK();
        plVar10 = plVar9 + 1;
        *(int *)plVar10 = (int)*plVar10 + -1;
        UNLOCK();
        if ((int)*plVar10 == 0) {
          (**(code **)*plVar9)(plVar9);
          LOCK();
          piVar1 = (int *)((longlong)plVar9 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar9 + 8))(plVar9);
          }
        }
      }
    }
    else {
      iVar11 = *(int *)(lVar5 + 0x40);
      if (plVar9 != (longlong *)0x0) {
        LOCK();
        plVar10 = plVar9 + 1;
        *(int *)plVar10 = (int)*plVar10 + -1;
        UNLOCK();
        if ((int)*plVar10 == 0) {
          (**(code **)*plVar9)(plVar9);
          LOCK();
          piVar1 = (int *)((longlong)plVar9 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar9 + 8))(plVar9);
          }
        }
      }
      if (iVar11 < 1) {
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
        local_e8 = (undefined8 *)FUN_180006450(param_3);
        local_d0 = local_bc;
        local_e0 = (int *)CONCAT44(local_e0._4_4_,iVar12);
        local_f0 = (longlong *)CONCAT44(local_f0._4_4_,local_c8[0]);
        local_f8 = (longlong *)CONCAT44(local_f8._4_4_,0x1b0);
        local_d8 = plVar7;
        FUN_180015b40(&DAT_1802b2230,0,
                      "[%s@%d] ##[Global %d]## GetString(%s, %d), value=%s, count=%d",
                      "CGlobalVarBindingHandler::ProcessStringBinding");
      }
    }
    if (param_5 != '\0') {
      piVar1 = (int *)plVar6[7];
      if (piVar1 == (int *)0x0) {
LAB_180095d6c:
        FUN_1801a3ee0(plVar6 + 5,*(int *)((longlong)plVar6 + 0x34) + 1);
LAB_180095d7b:
        *(int *)plVar6[7] = *(int *)plVar6[7] + 1;
        uVar8 = FUN_18000ddc0(plVar6[5]);
        *(undefined8 *)(plVar6[7] + 8 + (longlong)(int)plVar6[6] * 8) = uVar8;
        *(int *)(plVar6 + 6) = (int)plVar6[6] + 1;
      }
      else {
        iVar11 = (int)plVar6[6];
        if (*piVar1 <= iVar11) {
          if ((piVar1 == (int *)0x0) || (*piVar1 == *(int *)((longlong)plVar6 + 0x34)))
          goto LAB_180095d6c;
          goto LAB_180095d7b;
        }
        uVar8 = *(undefined8 *)(piVar1 + (longlong)iVar11 * 2 + 2);
        *(int *)(plVar6 + 6) = iVar11 + 1;
      }
      plVar9 = plVar14;
      if ((char)*plVar7 != '\0') {
        plVar9 = (longlong *)0xffffffffffffffff;
        do {
          plVar9 = (longlong *)((longlong)plVar9 + 1);
        } while (*(char *)((longlong)plVar7 + (longlong)plVar9) != '\0');
      }
      FUN_180006300(uVar8,plVar7,plVar9);
    }
    local_f8 = plVar7;
    iVar4 = FUN_180098480();
    local_c0 = iVar4;
    if (iVar4 != 0) {
      cVar3 = FUN_18001dbc0(4);
      if (cVar3 != '\0') {
        plVar9 = (longlong *)FUN_18008f870(local_68,iVar4);
        if (0xf < (ulonglong)plVar9[3]) {
          plVar9 = (longlong *)*plVar9;
        }
        if (0xf < (ulonglong)param_3[3]) {
          param_3 = (undefined8 *)*param_3;
        }
        uVar8 = FUN_18001db50();
        local_e0 = (int *)CONCAT44(local_e0._4_4_,iVar12);
        local_f0 = (longlong *)CONCAT44(local_f0._4_4_,local_c8[0]);
        local_f8 = (longlong *)CONCAT44(local_f8._4_4_,0x1e2);
        local_e8 = param_3;
        local_d8 = plVar9;
        FUN_180015b40(uVar8,4,
                      "[%s@%d] ##[Global %d]## SetGlobalVarString(%s, %d) failed, error code=%s",
                      "CGlobalVarBindingHandler::ProcessStringBinding");
        if (0xf < local_50) {
          operator_delete(local_68[0]);
        }
      }
      break;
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
    plVar9 = DAT_1802b2240;
    lVar5 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar5 == 0) {
      if (plVar9 != (longlong *)0x0) {
        LOCK();
        plVar6 = plVar9 + 1;
        *(int *)plVar6 = (int)*plVar6 + -1;
        UNLOCK();
        if ((int)*plVar6 == 0) {
          (**(code **)*plVar9)(plVar9);
          LOCK();
          piVar1 = (int *)((longlong)plVar9 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar9 + 8))(plVar9);
          }
        }
      }
    }
    else {
      iVar11 = *(int *)(lVar5 + 0x40);
      if (plVar9 != (longlong *)0x0) {
        LOCK();
        plVar6 = plVar9 + 1;
        *(int *)plVar6 = (int)*plVar6 + -1;
        UNLOCK();
        if ((int)*plVar6 == 0) {
          (**(code **)*plVar9)(plVar9);
          LOCK();
          piVar1 = (int *)((longlong)plVar9 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar9 + 8))(plVar9);
          }
        }
      }
      if (iVar11 < 1) {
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
        local_e8 = (undefined8 *)FUN_180006450(param_3);
        local_e0 = (int *)CONCAT44(local_e0._4_4_,iVar12);
        local_f0 = (longlong *)CONCAT44(local_f0._4_4_,local_c8[0]);
        local_f8 = (longlong *)CONCAT44(local_f8._4_4_,0x1e6);
        local_d8 = plVar7;
        FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] ##[Global %d]## SetString(%s, %d, %s)",
                      "CGlobalVarBindingHandler::ProcessStringBinding");
      }
    }
    plVar9 = (longlong *)(ulonglong)(iVar12 + 1U);
    param_4 = local_a8;
    plVar6 = local_a0;
    iVar11 = local_b4;
  } while ((int)(iVar12 + 1U) < local_bc);
  if (plVar7 != (longlong *)0x0) {
    operator_delete__(plVar7);
  }
  return iVar4;
}

