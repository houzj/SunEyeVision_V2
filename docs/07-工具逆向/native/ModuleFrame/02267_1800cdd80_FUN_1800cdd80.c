
longlong FUN_1800cdd80(longlong param_1,int param_2,int *param_3,undefined8 *param_4)

{
  longlong *plVar1;
  int *piVar2;
  undefined1 uVar3;
  int *piVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  longlong lVar9;
  void **ppvVar10;
  void *pvVar11;
  undefined8 **ppuVar12;
  longlong lVar13;
  undefined8 *puVar14;
  undefined8 *puVar15;
  undefined8 *puVar16;
  undefined8 *puVar17;
  longlong lVar18;
  int iVar19;
  undefined4 extraout_XMM0_Da;
  int local_res10 [2];
  int *local_res18;
  undefined8 *local_res20;
  undefined8 *in_stack_fffffffffffffed8;
  undefined4 uVar20;
  undefined8 in_stack_fffffffffffffee8;
  undefined4 uVar21;
  int local_f8;
  int local_f4;
  int local_f0;
  void *local_e8;
  undefined8 local_e0;
  undefined4 local_d8 [2];
  undefined8 local_d0;
  longlong *plStack_c8;
  undefined8 local_c0;
  void **local_b8;
  undefined8 *local_b0;
  undefined8 local_a8;
  undefined8 *local_a0;
  undefined8 local_98;
  undefined8 local_90;
  undefined8 uStack_88;
  undefined4 local_80;
  undefined4 local_78;
  undefined8 local_70;
  undefined8 uStack_68;
  undefined1 local_60 [32];
  longlong *local_40;
  
  uVar20 = (undefined4)((ulonglong)in_stack_fffffffffffffed8 >> 0x20);
  local_98 = 0xfffffffffffffffe;
  if ((param_3 == (int *)0x0) || (param_4 == (undefined8 *)0x0)) {
    lVar9 = 0xe0000001;
  }
  else {
    puVar16 = *(undefined8 **)(param_1 + 0x88);
    cVar6 = *(char *)((longlong)puVar16[1] + 0x19);
    puVar14 = puVar16;
    puVar15 = (undefined8 *)puVar16[1];
    while (cVar6 == '\0') {
      if (*(int *)(puVar15 + 4) < param_2) {
        puVar17 = (undefined8 *)puVar15[2];
        puVar15 = puVar14;
      }
      else {
        puVar17 = (undefined8 *)*puVar15;
      }
      puVar14 = puVar15;
      puVar15 = puVar17;
      cVar6 = *(char *)((longlong)puVar17 + 0x19);
    }
    if ((puVar14 == puVar16) || (param_2 < *(int *)(puVar14 + 4))) {
      local_a0 = puVar16;
      ppuVar12 = &local_a0;
    }
    else {
      local_b0 = puVar14;
      ppuVar12 = &local_b0;
    }
    local_res10[0] = param_2;
    local_res18 = param_3;
    local_res20 = param_4;
    if (*ppuVar12 == puVar16) {
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 != '\0') {
        uVar8 = FUN_18001db50();
        FUN_180015b40(uVar8,4,"[%s@%d] Module id is not correct, id=%d",
                      "CModuleRstCache::QueryModuleHistoryResult",CONCAT44(uVar20,0x527),
                      local_res10[0]);
      }
      lVar9 = 0xe0000007;
    }
    else {
      local_c0 = (*ppuVar12)[5];
      iVar7 = _Mtx_lock();
      if (iVar7 != 0) {
        std::_Throw_C_error(iVar7);
      }
      iVar7 = 0;
      param_4[100] = 0;
      local_f4 = 0;
      local_f0 = 0;
      ppvVar10 = (void **)FUN_1800cf480(param_1 + 0x60,local_res10);
      local_e0 = 0;
      local_b8 = ppvVar10;
      local_e8 = (void *)FUN_18009af20(extraout_XMM0_Da,0,0);
      if (*(char *)((longlong)param_3 + 9) != '\0') {
        if (&stack0x00000000 != (undefined1 *)0xe8) {
          FUN_1800cdc30(param_3[3],ppvVar10,&local_e8);
        }
        ppvVar10 = &local_e8;
        local_b8 = ppvVar10;
      }
      uVar20 = (undefined4)((ulonglong)in_stack_fffffffffffffed8 >> 0x20);
      if (*param_3 < (int)ppvVar10[1]) {
        local_90 = 0;
        uStack_88 = 0;
        local_80 = 0;
        local_78 = 0;
        local_70 = 0;
        uStack_68 = 0;
        FUN_1800cf660(param_1 + 0x70,(longlong)param_3[1],&local_90);
        FUN_1800cdbc0(&local_90);
        piVar4 = local_res18;
        puVar16 = *ppvVar10;
        puVar14 = (undefined8 *)*puVar16;
        while( true ) {
          uVar20 = (undefined4)((ulonglong)in_stack_fffffffffffffed8 >> 0x20);
          uVar21 = (undefined4)((ulonglong)in_stack_fffffffffffffee8 >> 0x20);
          lVar9 = 0;
          if (puVar14 == puVar16) break;
          if (local_f4 < *param_3) {
            local_f4 = local_f4 + 1;
          }
          else {
            if (param_3[1] <= iVar7) break;
            iVar19 = *(int *)(puVar14 + 4);
            lVar9 = (longlong)iVar7 * 0x30 + *(longlong *)(param_1 + 0x70);
            local_f8 = iVar19;
            if ((*(longlong *)(lVar9 + 0x20) == 0) || (*(int *)(lVar9 + 0x18) < iVar19)) {
              local_a8 = 0;
              local_d8[0] = 0;
              pvVar11 = operator_new((longlong)iVar19);
              local_d0 = 0;
              plStack_c8 = (longlong *)0x0;
              FUN_180071f20(&local_d0,pvVar11,(ulonglong)piVar4 & 0xff);
              in_stack_fffffffffffffed8 = &local_a8;
              uVar8 = FUN_1800d0f30(local_60,&local_d0,&local_f8,local_d8,in_stack_fffffffffffffed8)
              ;
              FUN_1800d0f80(lVar9,uVar8);
              plVar5 = local_40;
              if (local_40 != (longlong *)0x0) {
                LOCK();
                plVar1 = local_40 + 1;
                *(int *)plVar1 = (int)*plVar1 + -1;
                UNLOCK();
                iVar19 = local_f8;
                if ((int)*plVar1 == 0) {
                  (**(code **)*local_40)(local_40);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar5 + 0xc);
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  iVar19 = local_f8;
                  if (*piVar2 == 0) {
                    (**(code **)(*plVar5 + 8))(plVar5);
                    iVar19 = local_f8;
                  }
                }
              }
              plVar5 = plStack_c8;
              if (plStack_c8 != (longlong *)0x0) {
                LOCK();
                plVar1 = plStack_c8 + 1;
                *(int *)plVar1 = (int)*plVar1 + -1;
                UNLOCK();
                iVar19 = local_f8;
                if ((int)*plVar1 == 0) {
                  (**(code **)*plStack_c8)(plStack_c8);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar5 + 0xc);
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  iVar19 = local_f8;
                  if (*piVar2 == 0) {
                    (**(code **)(*plStack_c8 + 8))();
                    iVar19 = local_f8;
                  }
                }
              }
            }
            memcpy(*(void **)(lVar9 + 0x20),(void *)puVar14[6],(longlong)iVar19);
            *(int *)(lVar9 + 0x10) = iVar19;
            iVar7 = local_f0 + 1;
            param_3 = local_res18;
            local_f0 = iVar7;
          }
          puVar14 = (undefined8 *)*puVar14;
        }
        lVar18 = (longlong)iVar7;
        lVar13 = lVar9;
        puVar16 = param_4;
        if (0 < iVar7) {
          do {
            *puVar16 = *(undefined8 *)(lVar13 + 0x20 + *(longlong *)(param_1 + 0x70));
            *(undefined4 *)(puVar16 + 1) =
                 *(undefined4 *)(lVar13 + 0x10 + *(longlong *)(param_1 + 0x70));
            *(int *)(param_4 + 100) = *(int *)(param_4 + 100) + 1;
            lVar18 = lVar18 + -1;
            lVar13 = lVar13 + 0x30;
            puVar16 = puVar16 + 2;
          } while (lVar18 != 0);
        }
        *(char *)(param_4 + 0x65) = (char)param_3[2];
        *(int *)((longlong)param_4 + 0x324) = (int)local_b8[1];
        cVar6 = FUN_18001dbc0(1);
        if (cVar6 != '\0') {
          uVar8 = FUN_18001db50();
          FUN_180015b40(uVar8,1,
                        "[%s@%d] Query history result for module[%d] return %d result(s), totalNum is %d"
                        ,"CModuleRstCache::QueryModuleHistoryResult",CONCAT44(uVar20,0x57a),
                        local_res10[0],CONCAT44(uVar21,*(undefined4 *)(param_4 + 100)),
                        *(undefined4 *)((longlong)param_4 + 0x324));
        }
        FUN_1800cfd50(&local_e8);
        operator_delete(local_e8);
        iVar7 = _Mtx_unlock(local_c0);
        if (iVar7 != 0) {
          std::_Throw_C_error(iVar7);
        }
      }
      else {
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 != '\0') {
          pvVar11 = ppvVar10[1];
          uVar3 = *(undefined1 *)((longlong)param_3 + 9);
          uVar8 = FUN_18001db50();
          FUN_180015b40(uVar8,4,
                        "[%s@%d] The index[%d] big than history size[%llu], byCount[%d] run count[%u]"
                        ,"CModuleRstCache::QueryModuleHistoryResult",CONCAT44(uVar20,0x542),*param_3
                        ,pvVar11,uVar3,param_3[3]);
        }
        FUN_1800cfd50(&local_e8);
        operator_delete(local_e8);
        iVar7 = _Mtx_unlock(local_c0);
        if (iVar7 != 0) {
          std::_Throw_C_error(iVar7);
        }
        lVar9 = 0xe0000315;
      }
    }
  }
  return lVar9;
}

