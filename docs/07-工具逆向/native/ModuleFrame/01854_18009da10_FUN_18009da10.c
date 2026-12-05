
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8
FUN_18009da10(longlong param_1,undefined4 param_2,undefined8 *param_3,undefined4 param_4,
             longlong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 *puVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  longlong lVar11;
  undefined1 auStack_138 [32];
  longlong *local_118;
  undefined8 *local_110;
  int local_108;
  int local_f8 [2];
  undefined4 local_f0 [2];
  undefined4 local_e8 [2];
  int *local_e0;
  longlong local_d8;
  undefined8 *local_d0;
  int *local_c8;
  undefined8 *local_c0;
  undefined8 local_b8;
  longlong *local_b0;
  undefined1 local_a8 [16];
  undefined1 local_98 [8];
  longlong *local_90;
  undefined1 local_80;
  undefined7 uStack_7f;
  undefined8 local_70;
  ulonglong local_68;
  ulonglong local_58;
  
  local_b8 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_138;
  local_b0 = param_5;
  local_f0[0] = param_2;
  local_e8[0] = param_4;
  if ((int *)*param_5 == (int *)0x0) {
    plVar3 = (longlong *)param_5[1];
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
    uVar7 = 0xe0000001;
  }
  else {
    if (*(int *)*param_5 == 3) {
      lVar11 = param_1 + 0x28;
      local_d8 = lVar11;
      iVar6 = _Mtx_lock(lVar11);
      if (iVar6 != 0) {
        std::_Throw_C_error(iVar6);
      }
      local_f8[0] = *(int *)(*param_5 + 0x8c);
      local_118 = param_5;
      local_e0 = (int *)FUN_18009f280(local_98,local_f0,param_3,local_e8);
      puVar4 = *(undefined8 **)(param_1 + 0x30);
      cVar5 = *(char *)((longlong)puVar4[1] + 0x19);
      puVar10 = puVar4;
      puVar9 = (undefined8 *)puVar4[1];
      while (cVar5 == '\0') {
        if (*(int *)(puVar9 + 4) < local_f8[0]) {
          puVar8 = (undefined8 *)puVar9[2];
          puVar9 = puVar10;
        }
        else {
          puVar8 = (undefined8 *)*puVar9;
        }
        puVar10 = puVar9;
        puVar9 = puVar8;
        cVar5 = *(char *)((longlong)puVar8 + 0x19);
      }
      if ((puVar10 == puVar4) || (local_f8[0] < *(int *)(puVar10 + 4))) {
        local_c8 = local_f8;
        local_118 = (longlong *)FUN_18009f410(param_1 + 0x30,puVar9,&local_c8);
        FUN_18009f490(param_1 + 0x30,&local_d0,puVar10,local_118 + 4);
        puVar10 = local_d0;
      }
      FUN_18009e520(puVar10 + 5,local_e0);
      if (0xf < local_68) {
        operator_delete((void *)CONCAT71(uStack_7f,local_80));
      }
      local_68 = 0xf;
      local_70 = 0;
      local_80 = 0;
      if (local_90 != (longlong *)0x0) {
        LOCK();
        plVar3 = local_90 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        lVar11 = local_d8;
        if ((int)*plVar3 == 0) {
          (**(code **)*local_90)(local_90);
          LOCK();
          piVar2 = (int *)((longlong)local_90 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          lVar11 = local_d8;
          if (*piVar2 == 0) {
            (**(code **)(*local_90 + 8))(local_90);
            lVar11 = local_d8;
          }
        }
      }
      puVar4 = *(undefined8 **)(param_1 + 0x40);
      cVar5 = *(char *)((longlong)puVar4[1] + 0x19);
      puVar10 = puVar4;
      puVar9 = (undefined8 *)puVar4[1];
      while (cVar5 == '\0') {
        if (*(int *)(puVar9 + 4) < local_f8[0]) {
          puVar8 = (undefined8 *)puVar9[2];
          puVar9 = puVar10;
        }
        else {
          puVar8 = (undefined8 *)*puVar9;
        }
        puVar10 = puVar9;
        puVar9 = puVar8;
        cVar5 = *(char *)((longlong)puVar8 + 0x19);
      }
      if ((puVar10 == puVar4) || (local_f8[0] < *(int *)(puVar10 + 4))) {
        local_e0 = local_f8;
        local_118 = (longlong *)FUN_18009f6e0(param_1 + 0x40,local_f8[0],&local_e0);
        FUN_18009f760(param_1 + 0x40,&local_c0,puVar10,local_118 + 4);
        puVar10 = local_c0;
      }
      local_118 = (longlong *)CONCAT71(local_118._1_7_,DAT_1802b2205);
      FUN_180071bb0(puVar10 + 5,local_a8,0,local_f0);
      cVar5 = FUN_18001dbc0(1);
      if (cVar5 != '\0') {
        if (0xf < (ulonglong)param_3[3]) {
          param_3 = (undefined8 *)*param_3;
        }
        uVar7 = FUN_18001db50();
        local_108 = local_f8[0];
        local_118 = (longlong *)CONCAT44(local_118._4_4_,0x266);
        local_110 = param_3;
        FUN_180015b40(uVar7,1,"[%s@%d] Insert %s into relation list in mapping module id=%d",
                      "CGlobalVarBindingMgr::InsertModuleToGlobalVarRelation");
      }
      iVar6 = _Mtx_unlock(lVar11);
      if (iVar6 != 0) {
        std::_Throw_C_error(iVar6);
      }
    }
    plVar3 = (longlong *)param_5[1];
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
    uVar7 = 0;
  }
  return uVar7;
}

