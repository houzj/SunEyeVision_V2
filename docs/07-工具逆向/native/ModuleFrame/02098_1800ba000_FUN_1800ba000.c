
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1800ba000(undefined8 param_1,undefined4 param_2,undefined8 *param_3,int *param_4)

{
  int *piVar1;
  int iVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  longlong *plVar8;
  undefined1 auStack_168 [32];
  undefined4 local_148;
  undefined4 local_140;
  undefined8 *local_138;
  undefined8 *local_130;
  undefined8 *local_128;
  longlong local_118;
  longlong *local_110;
  undefined8 local_108;
  void *local_100 [3];
  ulonglong local_e8;
  void *local_e0 [3];
  ulonglong local_c8;
  void *local_c0 [3];
  ulonglong local_a8;
  void *local_a0 [3];
  ulonglong local_88;
  void *local_80 [3];
  ulonglong local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_108 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_168;
  plVar8 = *(longlong **)(param_4 + 4);
  local_118 = *(longlong *)(param_4 + 2);
  if (plVar8 != (longlong *)0x0) {
    LOCK();
    *(int *)(plVar8 + 1) = (int)plVar8[1] + 1;
    UNLOCK();
  }
  local_110 = plVar8;
  if (local_118 == 0) {
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar6 = FUN_18001db50();
      local_148 = 0x3d;
      local_140 = param_2;
      local_138 = param_3;
      FUN_180015b40(uVar6,4,"[%s@%d] Can not find any subscribe record, module id=%d, paramName=%s",
                    "CModuleParamBindingHandler::ProcessOneParamBinding");
    }
    iVar5 = -0x1ffffce5;
    goto LAB_1800ba412;
  }
  iVar2 = *param_4;
  if (iVar2 == 1) {
    iVar5 = FUN_1800ba470();
    cVar4 = FUN_18001dbc0(0);
    if (cVar4 != '\0') {
      local_130 = (undefined8 *)FUN_18008f870(local_a0,iVar5);
      if (0xf < (ulonglong)local_130[3]) {
        local_130 = (undefined8 *)*local_130;
      }
      puVar7 = param_3;
      if (0xf < (ulonglong)param_3[3]) {
        puVar7 = (undefined8 *)*param_3;
      }
      uVar6 = FUN_18001db50();
      local_148 = 0x4b;
      local_140 = param_2;
      local_138 = puVar7;
      FUN_180015b40(uVar6,0,"[%s@%d] ##[Module %d]## prepare param binding (int, %s), return %s",
                    "CModuleParamBindingHandler::ProcessOneParamBinding");
joined_r0x0001800ba383:
      if (0xf < local_88) {
        operator_delete(local_a0[0]);
      }
    }
LAB_1800ba38f:
    plVar8 = local_110;
    if (iVar5 == 0) goto LAB_1800ba412;
  }
  else {
    if (iVar2 == 2) {
      iVar5 = FUN_1800ba920();
      cVar4 = FUN_18001dbc0(0);
      if (cVar4 != '\0') {
        local_130 = (undefined8 *)FUN_18008f870(local_e0,iVar5);
        if (0xf < (ulonglong)local_130[3]) {
          local_130 = (undefined8 *)*local_130;
        }
        puVar7 = param_3;
        if (0xf < (ulonglong)param_3[3]) {
          puVar7 = (undefined8 *)*param_3;
        }
        uVar6 = FUN_18001db50();
        local_148 = 0x4f;
        local_140 = param_2;
        local_138 = puVar7;
        FUN_180015b40(uVar6,0,"[%s@%d] ##[Module %d]## prepare param binding (float, %s), return %s"
                      ,"CModuleParamBindingHandler::ProcessOneParamBinding");
        local_a0[0] = local_e0[0];
        local_88 = local_c8;
        goto joined_r0x0001800ba383;
      }
      goto LAB_1800ba38f;
    }
    if (iVar2 == 3) {
      iVar5 = FUN_1800bb2d0();
      cVar4 = FUN_18001dbc0(0);
      if (cVar4 != '\0') {
        local_130 = (undefined8 *)FUN_18008f870(local_80,iVar5);
        if (0xf < (ulonglong)local_130[3]) {
          local_130 = (undefined8 *)*local_130;
        }
        puVar7 = param_3;
        if (0xf < (ulonglong)param_3[3]) {
          puVar7 = (undefined8 *)*param_3;
        }
        uVar6 = FUN_18001db50();
        local_148 = 0x57;
        local_140 = param_2;
        local_138 = puVar7;
        FUN_180015b40(uVar6,0,
                      "[%s@%d] ##[Module %d]## prepare param binding (string, %s), return %s",
                      "CModuleParamBindingHandler::ProcessOneParamBinding");
        local_a0[0] = local_80[0];
        local_88 = local_68;
        goto joined_r0x0001800ba383;
      }
      goto LAB_1800ba38f;
    }
    if (iVar2 == 7) {
      iVar5 = FUN_1800bae00();
      cVar4 = FUN_18001dbc0(0);
      if (cVar4 != '\0') {
        local_130 = (undefined8 *)FUN_18008f870(local_100,iVar5);
        if (0xf < (ulonglong)local_130[3]) {
          local_130 = (undefined8 *)*local_130;
        }
        puVar7 = param_3;
        if (0xf < (ulonglong)param_3[3]) {
          puVar7 = (undefined8 *)*param_3;
        }
        uVar6 = FUN_18001db50();
        local_148 = 0x53;
        local_140 = param_2;
        local_138 = puVar7;
        FUN_180015b40(uVar6,0,"[%s@%d] ##[Module %d]## prepare param binding (float, %s), return %s"
                      ,"CModuleParamBindingHandler::ProcessOneParamBinding");
        local_a0[0] = local_100[0];
        local_88 = local_e8;
        goto joined_r0x0001800ba383;
      }
      goto LAB_1800ba38f;
    }
    iVar5 = -0x1fffffff;
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      local_128 = (undefined8 *)FUN_18008f870(local_c0,0xe0000001);
      if (0xf < (ulonglong)local_128[3]) {
        local_128 = (undefined8 *)*local_128;
      }
      puVar7 = param_3;
      if (0xf < (ulonglong)param_3[3]) {
        puVar7 = (undefined8 *)*param_3;
      }
      uVar6 = FUN_18001db50();
      local_138 = (undefined8 *)CONCAT44(local_138._4_4_,iVar2);
      local_148 = 0x5b;
      local_140 = param_2;
      local_130 = puVar7;
      FUN_180015b40(uVar6,4,"[%s@%d] ##[Module %d]## unknown type[%d] for param name[%s], return %s"
                    ,"CModuleParamBindingHandler::ProcessOneParamBinding");
      if (0xf < local_a8) {
        operator_delete(local_c0[0]);
      }
    }
  }
  cVar4 = FUN_18001dbc0(4);
  if (cVar4 != '\0') {
    puVar7 = (undefined8 *)FUN_18008f870(local_60,iVar5);
    if (0xf < (ulonglong)puVar7[3]) {
      puVar7 = (undefined8 *)*puVar7;
    }
    if (0xf < (ulonglong)param_3[3]) {
      param_3 = (undefined8 *)*param_3;
    }
    uVar6 = FUN_18001db50();
    local_148 = 0x61;
    local_140 = param_2;
    local_138 = param_3;
    local_130 = puVar7;
    FUN_180015b40(uVar6,4,"[%s@%d] Set module[%d] running param[%s] failed, error code=%s",
                  "CModuleParamBindingHandler::ProcessOneParamBinding");
    if (0xf < local_48) {
      operator_delete(local_60[0]);
    }
  }
LAB_1800ba412:
  plVar3 = local_110;
  if (plVar8 != (longlong *)0x0) {
    LOCK();
    plVar8 = plVar8 + 1;
    *(int *)plVar8 = (int)*plVar8 + -1;
    UNLOCK();
    if ((int)*plVar8 == 0) {
      (**(code **)*local_110)(local_110);
      LOCK();
      piVar1 = (int *)((longlong)plVar3 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_110 + 8))();
      }
    }
  }
  return iVar5;
}

