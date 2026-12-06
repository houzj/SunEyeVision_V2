
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8
FUN_18009dd80(longlong param_1,undefined4 param_2,undefined8 *param_3,undefined4 param_4,
             longlong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 *puVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  undefined8 **ppuVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  longlong lVar12;
  undefined8 *puVar13;
  undefined4 local_res10 [4];
  undefined4 local_res20 [2];
  undefined1 auStack_118 [32];
  longlong *local_f8;
  undefined8 *local_f0;
  int local_e8;
  int local_d8 [2];
  longlong local_d0;
  int *local_c8;
  undefined8 *local_c0;
  undefined8 *local_b8;
  undefined8 *local_b0;
  undefined8 local_a8;
  longlong *local_a0;
  longlong local_98;
  longlong *local_90;
  int local_88;
  undefined1 local_80;
  undefined7 uStack_7f;
  undefined8 local_70;
  ulonglong local_68;
  int local_60;
  ulonglong local_58;
  
  local_a8 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_118;
  local_a0 = param_5;
  local_res10[0] = param_2;
  local_res20[0] = param_4;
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
      lVar12 = param_1 + 0x28;
      local_d0 = lVar12;
      iVar6 = _Mtx_lock(lVar12);
      if (iVar6 != 0) {
        std::_Throw_C_error(iVar6);
      }
      local_d8[0] = *(int *)(*param_5 + 0x8c);
      plVar3 = (longlong *)(param_1 + 0x30);
      puVar4 = (undefined8 *)*plVar3;
      cVar5 = *(char *)((longlong)puVar4[1] + 0x19);
      puVar11 = puVar4;
      puVar13 = (undefined8 *)puVar4[1];
      while (cVar5 == '\0') {
        if (*(int *)(puVar13 + 4) < local_d8[0]) {
          puVar10 = (undefined8 *)puVar13[2];
          puVar13 = puVar11;
        }
        else {
          puVar10 = (undefined8 *)*puVar13;
        }
        puVar11 = puVar13;
        puVar13 = puVar10;
        cVar5 = *(char *)((longlong)puVar10 + 0x19);
      }
      if ((puVar11 == puVar4) || (local_d8[0] < *(int *)(puVar11 + 4))) {
        local_b0 = puVar4;
        ppuVar8 = &local_b0;
      }
      else {
        local_b8 = puVar11;
        ppuVar8 = &local_b8;
      }
      if (*ppuVar8 != puVar4) {
        cVar5 = *(char *)((longlong)puVar4[1] + 0x19);
        puVar11 = puVar4;
        puVar10 = (undefined8 *)puVar4[1];
        while (cVar5 == '\0') {
          if (*(int *)(puVar10 + 4) < local_d8[0]) {
            puVar9 = (undefined8 *)puVar10[2];
            puVar10 = puVar11;
          }
          else {
            puVar9 = (undefined8 *)*puVar10;
          }
          puVar11 = puVar10;
          puVar10 = puVar9;
          cVar5 = *(char *)((longlong)puVar9 + 0x19);
        }
        if ((puVar11 == puVar4) || (local_d8[0] < *(int *)(puVar11 + 4))) {
          local_c8 = local_d8;
          local_f8 = (longlong *)FUN_18009f410(plVar3,puVar13,&local_c8);
          FUN_18009f490(plVar3,&local_c0,puVar11,local_f8 + 4);
          puVar11 = local_c0;
        }
        puVar4 = (undefined8 *)puVar11[5];
        for (puVar13 = (undefined8 *)*puVar4; puVar13 != puVar4; puVar13 = (undefined8 *)*puVar13) {
          local_f8 = param_5;
          FUN_18009f280(&local_98,local_res10,param_3,local_res20);
          if ((((*(int *)(puVar13 + 9) == local_60) &&
               (iVar6 = FUN_180020a60(puVar13 + 5,&local_80), iVar6 == 0)) &&
              (*(int *)(puVar13 + 4) == local_88)) && (puVar13[2] == local_98)) {
            FUN_18009e590(puVar11 + 5,puVar13 + 2);
            cVar5 = FUN_18001dbc0(1);
            if (cVar5 != '\0') {
              if (0xf < (ulonglong)param_3[3]) {
                param_3 = (undefined8 *)*param_3;
              }
              uVar7 = FUN_18001db50();
              local_e8 = local_d8[0];
              local_f8 = (longlong *)CONCAT44(local_f8._4_4_,0x282);
              local_f0 = param_3;
              FUN_180015b40(uVar7,1,"[%s@%d] Remove %s from relation list in mapping module id=%d",
                            "CGlobalVarBindingMgr::RemoveModuleToGlobalVarRelation");
            }
            if (0xf < local_68) {
              operator_delete((void *)CONCAT71(uStack_7f,local_80));
            }
            local_68 = 0xf;
            local_70 = 0;
            local_80 = 0;
            lVar12 = local_d0;
            if (local_90 != (longlong *)0x0) {
              LOCK();
              plVar3 = local_90 + 1;
              *(int *)plVar3 = (int)*plVar3 + -1;
              UNLOCK();
              if ((int)*plVar3 == 0) {
                (**(code **)*local_90)(local_90);
                LOCK();
                piVar2 = (int *)((longlong)local_90 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                lVar12 = local_d0;
                if (*piVar2 == 0) {
                  (**(code **)(*local_90 + 8))(local_90);
                  lVar12 = local_d0;
                }
              }
            }
            break;
          }
          if (0xf < local_68) {
            operator_delete((void *)CONCAT71(uStack_7f,local_80));
          }
          plVar3 = local_90;
          local_68 = 0xf;
          local_70 = 0;
          local_80 = 0;
          if (local_90 != (longlong *)0x0) {
            LOCK();
            plVar1 = local_90 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*local_90)(local_90);
              LOCK();
              piVar2 = (int *)((longlong)plVar3 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar3 + 8))(plVar3);
              }
            }
          }
          lVar12 = local_d0;
        }
      }
      iVar6 = _Mtx_unlock(lVar12);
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

