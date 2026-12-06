
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8
FUN_1800be3b0(longlong param_1,int param_2,longlong *param_3,undefined4 param_4,longlong *param_5,
             longlong *param_6)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  ulonglong uVar4;
  longlong lVar5;
  code *pcVar6;
  ulonglong uVar7;
  char cVar8;
  int iVar9;
  uint uVar10;
  undefined8 uVar11;
  undefined8 **ppuVar12;
  undefined8 uVar13;
  longlong *plVar14;
  longlong lVar15;
  undefined8 *puVar16;
  undefined8 *puVar17;
  undefined8 *puVar18;
  undefined8 *puVar19;
  longlong lVar20;
  ulonglong _Size;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_1a8 [32];
  longlong *local_188;
  int local_180;
  longlong *local_178;
  int local_170;
  undefined8 local_168;
  int local_158 [2];
  int local_150;
  longlong *local_148;
  longlong *local_140;
  undefined4 local_138 [2];
  undefined4 local_130;
  longlong *local_128;
  longlong local_120;
  undefined8 *local_118;
  longlong *local_110;
  undefined8 *local_108;
  undefined8 *local_100;
  int *local_f8;
  undefined8 *local_f0;
  undefined8 *local_e8;
  undefined8 local_e0;
  longlong *plStack_d8;
  undefined8 local_d0;
  longlong *local_c8;
  longlong local_c0 [2];
  ulonglong local_b0;
  ulonglong local_a8;
  undefined1 local_98 [8];
  longlong *local_90;
  undefined1 local_80;
  undefined7 uStack_7f;
  undefined8 local_70;
  ulonglong local_68;
  ulonglong local_58;
  
  local_d0 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_1a8;
  local_148 = param_5;
  local_c8 = param_5;
  local_158[0] = param_2;
  local_140 = param_3;
  local_138[0] = param_4;
  if (*param_5 == 0) {
    plVar14 = (longlong *)param_5[1];
    if (plVar14 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar14 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar14)(plVar14);
        LOCK();
        piVar2 = (int *)((longlong)plVar14 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar14 + 8))(plVar14);
        }
      }
    }
    uVar11 = 0xe0000001;
  }
  else {
    local_a8 = 0xf;
    local_b0 = 0;
    local_c0[0]._0_1_ = 0;
    FUN_180006300(local_c0,&DAT_18021cf35,0);
    local_150 = -1;
    local_130 = 0;
    local_e0 = 0;
    plStack_d8 = (longlong *)0x0;
    if (*(int *)*param_5 != 0) {
      lVar20 = param_1 + 0x20;
      local_120 = lVar20;
      iVar9 = _Mtx_lock(lVar20);
      if (iVar9 != 0) {
        std::_Throw_C_error(iVar9);
      }
      iVar9 = *(int *)(*local_148 + 0x8c);
      puVar3 = (undefined8 *)*param_6;
      cVar8 = *(char *)((longlong)puVar3[1] + 0x19);
      puVar19 = puVar3;
      puVar18 = (undefined8 *)puVar3[1];
      while (cVar8 == '\0') {
        if (*(int *)((longlong)puVar18 + 0x1c) < iVar9) {
          puVar16 = (undefined8 *)puVar18[2];
          puVar18 = puVar19;
        }
        else {
          puVar16 = (undefined8 *)*puVar18;
        }
        puVar19 = puVar18;
        puVar18 = puVar16;
        cVar8 = *(char *)((longlong)puVar16 + 0x19);
      }
      if ((puVar19 == puVar3) || (iVar9 < *(int *)((longlong)puVar19 + 0x1c))) {
        local_118 = puVar3;
        ppuVar12 = &local_118;
      }
      else {
        local_108 = puVar19;
        ppuVar12 = &local_108;
      }
      if (*ppuVar12 != puVar3) {
        *(undefined4 *)(*local_148 + 0x8c) = *(undefined4 *)(*ppuVar12 + 4);
      }
      local_128 = (longlong *)(param_1 + 0x28);
      puVar3 = (undefined8 *)*local_128;
      cVar8 = *(char *)((longlong)puVar3[1] + 0x19);
      puVar19 = puVar3;
      puVar18 = (undefined8 *)puVar3[1];
      while (cVar8 == '\0') {
        if (*(int *)(puVar18 + 4) < local_158[0]) {
          puVar16 = (undefined8 *)puVar18[2];
          puVar18 = puVar19;
        }
        else {
          puVar16 = (undefined8 *)*puVar18;
        }
        puVar19 = puVar18;
        puVar18 = puVar16;
        cVar8 = *(char *)((longlong)puVar16 + 0x19);
      }
      if ((puVar19 == puVar3) || (local_158[0] < *(int *)(puVar19 + 4))) {
        local_f0 = puVar3;
        ppuVar12 = &local_f0;
      }
      else {
        local_e8 = puVar19;
        ppuVar12 = &local_e8;
      }
      if (*ppuVar12 != puVar3) {
        cVar8 = *(char *)((longlong)puVar3[1] + 0x19);
        puVar19 = puVar3;
        puVar16 = (undefined8 *)puVar3[1];
        while (cVar8 == '\0') {
          if (*(int *)(puVar16 + 4) < local_158[0]) {
            puVar17 = (undefined8 *)puVar16[2];
            puVar16 = puVar19;
          }
          else {
            puVar17 = (undefined8 *)*puVar16;
          }
          puVar19 = puVar16;
          puVar16 = puVar17;
          cVar8 = *(char *)((longlong)puVar17 + 0x19);
        }
        if ((puVar19 == puVar3) || (local_158[0] < *(int *)(puVar19 + 4))) {
          local_f8 = local_158;
          local_188 = (longlong *)FUN_18009f410(local_128,puVar18,&local_f8);
          FUN_18009f490(local_128,&local_100,puVar19,local_188 + 4);
          puVar19 = local_100;
        }
        local_110 = puVar19 + 5;
        puVar3 = (undefined8 *)*local_110;
        for (puVar19 = (undefined8 *)*puVar3; puVar19 != puVar3; puVar19 = (undefined8 *)*puVar19) {
          local_150 = *(int *)(puVar19 + 9);
          if (local_c0 != puVar19 + 5) {
            FUN_180006470(local_c0,puVar19 + 5,0,0xffffffffffffffff);
          }
          local_130 = *(undefined4 *)(puVar19 + 4);
          FUN_18007dd70(&local_e0,puVar19 + 2);
          cVar8 = FUN_18001dbc0(1);
          if (cVar8 != '\0') {
            plVar14 = local_c0;
            if (0xf < local_a8) {
              plVar14 = (longlong *)CONCAT71(local_c0[0]._1_7_,(undefined1)local_c0[0]);
            }
            uVar11 = FUN_180006450(param_3);
            uVar13 = FUN_18001db50();
            local_170 = local_158[0];
            local_180 = local_150;
            local_188 = (longlong *)CONCAT44(local_188._4_4_,0x14c);
            local_178 = plVar14;
            local_168 = uVar11;
            FUN_180015b40(uVar13,1,
                          "[%s@%d] Exsit binding mapping relation, MouduleIDTemp[%d],strParamNameTemp[%s], MouduleID[%d],strParamName[%s]"
                          ,"CModuleParamBindingMgr::InsertModuleToBindingParamRelation");
            param_3 = local_140;
          }
          uVar7 = local_b0;
          if (local_150 == local_158[0]) {
            plVar14 = local_c0;
            if (0xf < local_a8) {
              plVar14 = (longlong *)CONCAT71(local_c0[0]._1_7_,(undefined1)local_c0[0]);
            }
            uVar4 = param_3[2];
            if (0xf < (ulonglong)param_3[3]) {
              param_3 = (longlong *)*param_3;
            }
            _Size = local_b0;
            if (uVar4 < local_b0) {
              _Size = uVar4;
            }
            if (_Size == 0) {
              uVar10 = 0;
            }
            else {
              uVar10 = memcmp(param_3,plVar14,_Size);
            }
            if (uVar10 == 0) {
              if (uVar4 < uVar7) goto LAB_1800be6f0;
              uVar10 = (uint)(uVar4 != uVar7);
            }
            if (uVar10 == 0) {
              FUN_18009e590(local_110,puVar19 + 2);
              param_3 = local_140;
              break;
            }
          }
LAB_1800be6f0:
          param_3 = local_140;
        }
      }
      local_188 = local_148;
      uVar11 = FUN_18009f280(local_98,local_158,param_3,local_138);
      plVar14 = (longlong *)FUN_18009e2f0(local_128,local_158);
      lVar5 = *plVar14;
      lVar15 = FUN_18009f9b0(extraout_XMM0_Da,lVar5,*(undefined8 *)(lVar5 + 8),uVar11);
      if (plVar14[1] == 0x333333333333332) {
        std::_Xlength_error("list<T> too long");
        pcVar6 = (code *)swi(3);
        uVar11 = (*pcVar6)();
        return uVar11;
      }
      plVar14[1] = plVar14[1] + 1;
      *(longlong *)(lVar5 + 8) = lVar15;
      **(longlong **)(lVar15 + 8) = lVar15;
      if (0xf < local_68) {
        operator_delete((void *)CONCAT71(uStack_7f,local_80));
      }
      local_68 = 0xf;
      local_70 = 0;
      local_80 = 0;
      if (local_90 != (longlong *)0x0) {
        LOCK();
        plVar14 = local_90 + 1;
        *(int *)plVar14 = (int)*plVar14 + -1;
        UNLOCK();
        lVar20 = local_120;
        if ((int)*plVar14 == 0) {
          (**(code **)*local_90)(local_90);
          LOCK();
          piVar2 = (int *)((longlong)local_90 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          lVar20 = local_120;
          if (*piVar2 == 0) {
            (**(code **)(*local_90 + 8))(local_90);
            lVar20 = local_120;
          }
        }
      }
      cVar8 = FUN_18001dbc0(1);
      if (cVar8 != '\0') {
        if (0xf < (ulonglong)param_3[3]) {
          param_3 = (longlong *)*param_3;
        }
        uVar11 = FUN_18001db50();
        local_180 = local_158[0];
        local_188 = (longlong *)CONCAT44(local_188._4_4_,0x158);
        local_178 = param_3;
        FUN_180015b40(uVar11,1,"[%s@%d] Insert (%d, %s) into binding mapping relation list",
                      "CModuleParamBindingMgr::InsertModuleToBindingParamRelation");
      }
      iVar9 = _Mtx_unlock(lVar20);
      param_5 = local_148;
      if (iVar9 != 0) {
        std::_Throw_C_error(iVar9);
        param_5 = local_148;
      }
    }
    plVar14 = plStack_d8;
    if (plStack_d8 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_d8 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_d8)(plStack_d8);
        LOCK();
        piVar2 = (int *)((longlong)plVar14 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar14 + 8))(plVar14);
        }
      }
    }
    if (0xf < local_a8) {
      operator_delete((void *)CONCAT71(local_c0[0]._1_7_,(undefined1)local_c0[0]));
    }
    local_a8 = 0xf;
    local_b0 = 0;
    local_c0[0]._0_1_ = 0;
    plVar14 = (longlong *)param_5[1];
    if (plVar14 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar14 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar14)(plVar14);
        LOCK();
        piVar2 = (int *)((longlong)plVar14 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar14 + 8))(plVar14);
        }
      }
    }
    uVar11 = 0;
  }
  return uVar11;
}

