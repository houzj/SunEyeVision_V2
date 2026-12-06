
undefined8 FUN_1800ce290(longlong param_1,int param_2,int *param_3,longlong *param_4)

{
  longlong *plVar1;
  int *piVar2;
  undefined1 uVar3;
  undefined8 *puVar4;
  void *pvVar5;
  longlong *plVar6;
  longlong lVar7;
  char cVar8;
  int iVar9;
  undefined8 uVar10;
  void **ppvVar11;
  longlong lVar12;
  longlong extraout_RAX;
  longlong lVar13;
  undefined8 uVar14;
  undefined8 *puVar15;
  undefined8 **ppuVar16;
  undefined8 *puVar17;
  undefined8 *puVar18;
  longlong *plVar19;
  int iVar20;
  int local_res10 [2];
  int *local_res18;
  longlong *local_res20;
  undefined8 in_stack_ffffffffffffff48;
  undefined4 uVar21;
  int local_98;
  void *local_90;
  undefined8 local_88;
  longlong *local_80;
  void **local_78;
  undefined8 local_70;
  undefined8 *local_68;
  undefined8 *local_60;
  undefined8 local_58;
  longlong *local_50;
  undefined8 local_48;
  
  local_48 = 0xfffffffffffffffe;
  if (((param_3 == (int *)0x0) || (param_4 == (longlong *)0x0)) || (*param_4 == 0)) {
    uVar10 = 0xe0000001;
  }
  else {
    puVar4 = *(undefined8 **)(param_1 + 0x88);
    cVar8 = *(char *)((longlong)puVar4[1] + 0x19);
    puVar18 = puVar4;
    puVar15 = (undefined8 *)puVar4[1];
    while (cVar8 == '\0') {
      if (*(int *)(puVar15 + 4) < param_2) {
        puVar17 = (undefined8 *)puVar15[2];
        puVar15 = puVar18;
      }
      else {
        puVar17 = (undefined8 *)*puVar15;
      }
      puVar18 = puVar15;
      puVar15 = puVar17;
      cVar8 = *(char *)((longlong)puVar17 + 0x19);
    }
    if ((puVar18 == puVar4) || (param_2 < *(int *)(puVar18 + 4))) {
      local_60 = puVar4;
      ppuVar16 = &local_60;
    }
    else {
      local_68 = puVar18;
      ppuVar16 = &local_68;
    }
    local_res10[0] = param_2;
    local_res18 = param_3;
    local_res20 = param_4;
    if (*ppuVar16 == puVar4) {
      cVar8 = FUN_18001dbc0(4);
      if (cVar8 != '\0') {
        uVar10 = FUN_18001db50();
        FUN_180015b40(uVar10,4,"[%s@%d] Module id is not correct, id=%d",
                      "CModuleRstCache::QueryModuleHistoryResultEx",0x589,local_res10[0]);
      }
      uVar10 = 0xe0000007;
    }
    else {
      local_70 = (*ppuVar16)[5];
      iVar9 = _Mtx_lock();
      if (iVar9 != 0) {
        std::_Throw_C_error(iVar9);
      }
      iVar9 = 0;
      param_4[1] = 0;
      local_98 = 0;
      ppvVar11 = (void **)FUN_1800cf480(param_1 + 0x60,local_res10);
      local_88 = 0;
      local_78 = ppvVar11;
      local_90 = (void *)FUN_18009af20();
      if (*(char *)((longlong)param_3 + 9) != '\0') {
        if (&stack0x00000000 != (undefined1 *)0x90) {
          FUN_1800cdc30(param_3[3],ppvVar11,&local_90);
        }
        ppvVar11 = &local_90;
        local_78 = ppvVar11;
      }
      if (*param_3 < (int)ppvVar11[1]) {
        plVar19 = (longlong *)*param_4;
        local_80 = plVar19;
        puVar4 = *ppvVar11;
        iVar20 = iVar9;
        for (puVar18 = (undefined8 *)*puVar4;
            uVar21 = (undefined4)((ulonglong)in_stack_ffffffffffffff48 >> 0x20), puVar18 != puVar4;
            puVar18 = (undefined8 *)*puVar18) {
          if (iVar9 < *param_3) {
            iVar9 = iVar9 + 1;
          }
          else {
            if (param_3[1] <= iVar20) break;
            plVar6 = (longlong *)puVar18[3];
            local_58 = puVar18[2];
            if (plVar6 != (longlong *)0x0) {
              LOCK();
              *(int *)(plVar6 + 1) = (int)plVar6[1] + 1;
              UNLOCK();
            }
            lVar7 = *plVar19;
            local_50 = plVar6;
            lVar12 = FUN_18001f260();
            lVar13 = local_80[1];
            plVar19 = local_80;
            if (lVar13 == 0x7fffffffffffffe) {
              std::_Xlength_error("list<T> too long");
              lVar13 = extraout_RAX;
            }
            plVar19[1] = lVar13 + 1;
            *(longlong *)(lVar7 + 8) = lVar12;
            **(longlong **)(lVar12 + 8) = lVar12;
            iVar20 = local_98 + 1;
            local_98 = iVar20;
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
                plVar19 = local_80;
                if (*piVar2 == 0) {
                  (**(code **)(*plVar6 + 8))(plVar6);
                  plVar19 = local_80;
                }
              }
            }
          }
        }
        *(int *)(param_4 + 1) = (int)plVar19[1];
        *(int *)((longlong)param_4 + 0xc) = (int)local_78[1];
        uVar10 = 0;
        cVar8 = FUN_18001dbc0(1);
        if (cVar8 != '\0') {
          uVar3 = *(undefined1 *)((longlong)param_3 + 9);
          uVar14 = FUN_18001db50();
          FUN_180015b40(uVar14,1,
                        "[%s@%d] Query history V44 result for module[%d] return %d result(s), totalNum is %d, by runCount[%d] run count[%u]"
                        ,"CModuleRstCache::QueryModuleHistoryResultEx",0x5ca,local_res10[0],
                        CONCAT44(uVar21,(int)param_4[1]),*(undefined4 *)((longlong)param_4 + 0xc),
                        uVar3,param_3[3]);
        }
        FUN_1800cfd50(&local_90);
        operator_delete(local_90);
        iVar9 = _Mtx_unlock(local_70);
        if (iVar9 != 0) {
          std::_Throw_C_error(iVar9);
        }
      }
      else {
        cVar8 = FUN_18001dbc0(4);
        if (cVar8 != '\0') {
          pvVar5 = ppvVar11[1];
          uVar3 = *(undefined1 *)((longlong)param_3 + 9);
          uVar10 = FUN_18001db50();
          FUN_180015b40(uVar10,4,
                        "[%s@%d] The index[%d] big than history size[%llu], byCount[%d] run count[%u]"
                        ,"CModuleRstCache::QueryModuleHistoryResultEx",0x5a2,*param_3,pvVar5,uVar3,
                        param_3[3]);
        }
        *(int *)((longlong)param_4 + 0xc) = (int)ppvVar11[1];
        *(undefined4 *)(param_4 + 1) = 0;
        FUN_1800cfd50(&local_90);
        operator_delete(local_90);
        iVar9 = _Mtx_unlock(local_70);
        if (iVar9 != 0) {
          std::_Throw_C_error(iVar9);
        }
        uVar10 = 0;
      }
    }
  }
  return uVar10;
}

