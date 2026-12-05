
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_1800bde50(longlong param_1,int param_2,int param_3,int param_4,void *param_5,int *param_6,
             undefined4 *param_7)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  int *piVar11;
  int *piVar12;
  undefined4 uVar13;
  int *piVar14;
  longlong *plVar15;
  int iVar16;
  longlong lVar17;
  int *piVar18;
  int iVar19;
  undefined4 uVar20;
  undefined1 auStack_128 [32];
  longlong local_108;
  int local_100;
  int *local_f8;
  undefined8 *local_f0;
  undefined8 *local_e8;
  int local_d8 [2];
  int *local_d0;
  undefined8 local_c8;
  int local_c0;
  int local_bc;
  int local_b8;
  longlong local_b0;
  int *local_a8;
  undefined4 *local_a0;
  undefined8 local_98;
  undefined1 local_90;
  undefined7 uStack_8f;
  undefined8 local_80;
  ulonglong local_78;
  void *local_70 [3];
  ulonglong local_58;
  ulonglong local_50;
  
  local_98 = 0xfffffffffffffffe;
  local_50 = DAT_1802a6230 ^ (ulonglong)auStack_128;
  local_a8 = param_6;
  local_a0 = param_7;
  if (((param_5 == (void *)0x0) || (param_6 == (int *)0x0)) || (param_7 == (undefined4 *)0x0)) {
    return 0xe0000001;
  }
  lVar17 = param_1 + 8;
  local_d8[0] = param_2;
  local_bc = param_3;
  local_b8 = param_4;
  local_b0 = lVar17;
  iVar7 = _Mtx_lock(lVar17);
  if (iVar7 != 0) {
    std::_Throw_C_error(iVar7);
  }
  local_c8 = (ulonglong)local_c8._4_4_ << 0x20;
  iVar7 = 0;
  iVar16 = 0;
  memset(param_5,0,(longlong)param_4 * 0x298);
  plVar1 = (longlong *)(param_1 + 0x10);
  piVar2 = (int *)*plVar1;
  cVar6 = *(char *)((longlong)*(int **)(piVar2 + 2) + 0x19);
  local_d0 = piVar2;
  piVar18 = *(int **)(piVar2 + 2);
  while (cVar6 == '\0') {
    if (piVar18[8] < local_d8[0]) {
      piVar12 = *(int **)(piVar18 + 4);
      piVar18 = local_d0;
    }
    else {
      piVar12 = *(int **)piVar18;
    }
    local_d0 = piVar18;
    piVar18 = piVar12;
    cVar6 = *(char *)((longlong)piVar12 + 0x19);
  }
  if ((local_d0 == piVar2) || (local_d8[0] < local_d0[8])) {
    local_d0 = piVar2;
  }
  iVar19 = iVar16;
  if (local_d0 == piVar2) {
    cVar6 = FUN_18001dbc0(2);
    iVar19 = iVar7;
    if (cVar6 != '\0') {
      uVar8 = FUN_18001db50();
      local_100 = local_d8[0];
      local_108 = CONCAT44(local_108._4_4_,0x98);
      FUN_180015b40(uVar8,2,"[%s@%d] None binding record found for module %d",
                    "CModuleParamBindingMgr::GetModuleParamBindingList");
      iVar19 = iVar16;
    }
  }
  else {
    cVar6 = *(char *)((longlong)*(int **)(piVar2 + 2) + 0x19);
    piVar12 = piVar2;
    piVar14 = *(int **)(piVar2 + 2);
    while (cVar6 == '\0') {
      if (piVar14[8] < local_d8[0]) {
        piVar11 = *(int **)(piVar14 + 4);
        piVar14 = piVar12;
      }
      else {
        piVar11 = *(int **)piVar14;
      }
      piVar12 = piVar14;
      piVar14 = piVar11;
      cVar6 = *(char *)((longlong)piVar11 + 0x19);
    }
    if ((piVar12 == piVar2) || (local_d8[0] < piVar12[8])) {
      local_d0 = local_d8;
      local_108 = FUN_18007eaf0(plVar1,piVar18,&local_d0);
      FUN_18007eb70(plVar1,&local_d0,piVar12,local_108 + 0x20);
      piVar12 = local_d0;
    }
    lVar3 = *(longlong *)(piVar12 + 0xc);
    if (lVar3 == 0) {
      cVar6 = FUN_18001dbc0(2);
      if (cVar6 != '\0') {
        uVar8 = FUN_18001db50();
        local_100 = local_d8[0];
        local_108 = CONCAT44(local_108._4_4_,0x9f);
        FUN_180015b40(uVar8,2,"[%s@%d] Binding list is empty for module %d",
                      "CModuleParamBindingMgr::GetModuleParamBindingList");
      }
    }
    else {
      local_c8 = lVar3;
      if ((int)lVar3 <= param_3) {
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 == '\0') {
          uVar13 = (undefined4)local_c8;
        }
        else {
          uVar8 = FUN_18001db50();
          uVar13 = (undefined4)local_c8;
          local_f8 = (int *)CONCAT44(local_f8._4_4_,uVar13);
          local_108 = CONCAT44(local_108._4_4_,0xa7);
          local_100 = param_3;
          FUN_180015b40(uVar8,4,
                        "[%s@%d] Request start index out of range, start index=%d, totalNum=%d",
                        "CModuleParamBindingMgr::GetModuleParamBindingList");
        }
        uVar20 = 0xe0000014;
        goto LAB_1800be278;
      }
      plVar1 = *(longlong **)(piVar12 + 10);
      plVar15 = (longlong *)*plVar1;
      if (plVar15 != plVar1) {
        local_d0 = (int *)((longlong)param_5 + 4);
        iVar16 = 0;
        iVar19 = iVar7;
        iVar7 = local_d8[0];
        do {
          piVar2 = local_d0;
          if (iVar16 < param_3) {
            iVar16 = iVar16 + 1;
          }
          else {
            lVar17 = local_b0;
            if (local_b8 <= iVar19) break;
            local_d0[-1] = iVar7;
            local_d0[0x20] = (int)plVar15[8];
            sprintf_s((char *)local_d0,0x80,"%s");
            FUN_18007d820();
            local_d0 = piVar2 + 0xa6;
            iVar19 = iVar19 + 1;
            local_c0 = iVar19;
            cVar6 = FUN_18001dbc0(2);
            param_3 = local_bc;
            iVar7 = local_d8[0];
            if (cVar6 != '\0') {
              puVar9 = (undefined8 *)FUN_180107500(local_70,piVar2 + 0x21);
              puVar10 = (undefined8 *)FUN_180107710(&local_90,(int)plVar15[8]);
              if (0xf < (ulonglong)puVar9[3]) {
                puVar9 = (undefined8 *)*puVar9;
              }
              if (0xf < (ulonglong)puVar10[3]) {
                puVar10 = (undefined8 *)*puVar10;
              }
              uVar8 = FUN_18001db50();
              iVar19 = local_c0;
              local_100 = local_c0;
              local_108 = CONCAT44(local_108._4_4_,0xc6);
              local_f8 = piVar2;
              local_f0 = puVar10;
              local_e8 = puVar9;
              FUN_180015b40(uVar8,2,"[%s@%d] [%d] param name=%s, type=%s,\n%s",
                            "CModuleParamBindingMgr::GetModuleParamBindingList");
              if (0xf < local_78) {
                operator_delete((void *)CONCAT71(uStack_8f,local_90));
              }
              local_78 = 0xf;
              local_80 = 0;
              local_90 = 0;
              param_3 = local_bc;
              iVar7 = local_d8[0];
              if (0xf < local_58) {
                operator_delete(local_70[0]);
                param_3 = local_bc;
                iVar7 = local_d8[0];
              }
            }
          }
          if (*(char *)((longlong)plVar15 + 0x19) == '\0') {
            plVar4 = (longlong *)plVar15[2];
            if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
              cVar6 = *(char *)(*plVar4 + 0x19);
              plVar15 = plVar4;
              plVar4 = (longlong *)*plVar4;
              while (cVar6 == '\0') {
                cVar6 = *(char *)(*plVar4 + 0x19);
                plVar15 = plVar4;
                plVar4 = (longlong *)*plVar4;
              }
            }
            else {
              cVar6 = *(char *)(plVar15[1] + 0x19);
              plVar5 = (longlong *)plVar15[1];
              plVar4 = plVar15;
              while ((plVar15 = plVar5, cVar6 == '\0' && (plVar4 == (longlong *)plVar15[2]))) {
                cVar6 = *(char *)(plVar15[1] + 0x19);
                plVar5 = (longlong *)plVar15[1];
                plVar4 = plVar15;
              }
            }
          }
          lVar17 = local_b0;
        } while (plVar15 != plVar1);
      }
    }
  }
  uVar20 = 0;
  uVar13 = (undefined4)local_c8;
  iVar7 = iVar19;
LAB_1800be278:
  *local_a8 = iVar7;
  *local_a0 = uVar13;
  iVar7 = _Mtx_unlock(lVar17);
  if (iVar7 != 0) {
    std::_Throw_C_error(iVar7);
  }
  return uVar20;
}

