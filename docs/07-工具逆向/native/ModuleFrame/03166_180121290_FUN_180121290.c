
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180121290(undefined8 param_1,int *param_2,longlong *param_3,int param_4,longlong *param_5,
                 longlong *param_6)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  char cVar4;
  int iVar5;
  int iVar6;
  undefined4 uVar7;
  int iVar8;
  undefined8 uVar9;
  longlong *plVar10;
  undefined8 *puVar11;
  undefined1 *puVar12;
  int iVar13;
  longlong lVar14;
  longlong lVar15;
  undefined8 extraout_XMM0_Qa;
  undefined8 extraout_XMM0_Qa_00;
  undefined8 extraout_XMM0_Qa_01;
  undefined8 extraout_XMM0_Qa_02;
  undefined8 extraout_XMM0_Qa_03;
  undefined8 extraout_XMM0_Qa_04;
  undefined8 extraout_XMM0_Qa_05;
  undefined1 auStack_1f8 [32];
  longlong *local_1d8;
  longlong *local_1d0;
  longlong *local_1c8;
  int local_1c0;
  int local_1b8;
  undefined1 *local_1b0;
  undefined4 local_1a8;
  undefined8 *local_1a0;
  undefined4 local_198;
  int local_194;
  longlong local_190;
  int *local_188;
  longlong *local_180;
  int local_178;
  longlong local_170;
  int local_168;
  longlong local_160;
  longlong *local_158;
  longlong *local_150;
  int *local_148;
  longlong *local_140;
  undefined *local_138;
  undefined8 local_130;
  undefined1 local_128;
  undefined7 uStack_127;
  undefined8 local_118;
  ulonglong local_110;
  undefined1 local_108;
  undefined7 uStack_107;
  undefined8 local_f8;
  ulonglong local_f0;
  undefined1 local_e8;
  undefined7 uStack_e7;
  undefined8 local_d8;
  ulonglong local_d0;
  undefined1 local_c8;
  undefined7 uStack_c7;
  undefined8 local_b8;
  ulonglong local_b0;
  undefined1 local_a8;
  undefined7 uStack_a7;
  undefined8 local_98;
  ulonglong local_90;
  void *local_88 [3];
  ulonglong local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_130 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_1f8;
  local_170 = (longlong)param_5;
  local_150 = param_6;
  if ((((param_2 == (int *)0x0) || (param_3 == (longlong *)0x0)) || (param_5 == (longlong *)0x0)) ||
     (param_6 == (longlong *)0x0)) {
    return -0x1fffffff;
  }
  iVar6 = *param_2;
  lVar15 = *(longlong *)(param_2 + 2);
  local_190 = lVar15;
  local_178 = param_4;
  local_168 = iVar6;
  if (iVar6 == -1) {
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      uVar9 = FUN_18001db50();
      local_1d8 = (longlong *)CONCAT44(local_1d8._4_4_,0x444);
      local_1d0 = param_3;
      FUN_180015b40(uVar9,4,
                    "[%s@%d] Invalid input handle, can not find any module from it, szName=%s",
                    "CUserModuleDelegate::BatchGetDouble");
    }
    return -0x1ffffffa;
  }
  local_f0 = 0xf;
  local_f8 = 0;
  local_108 = 0;
  if ((char)*param_3 == '\0') {
    lVar14 = 0;
  }
  else {
    lVar14 = -1;
    do {
      lVar14 = lVar14 + 1;
    } while (*(char *)((longlong)param_3 + lVar14) != '\0');
  }
  uVar9 = FUN_180006300(&local_108,param_3,lVar14);
  cVar4 = FUN_18012d130(uVar9,iVar6,&local_108);
  if (cVar4 != '\0') {
    uVar9 = FUN_18008ea80();
    local_1d0 = local_150;
    local_1d8 = param_5;
    iVar5 = FUN_1800cacd0(uVar9,iVar6,&local_108,param_4);
    goto LAB_180121aec;
  }
  cVar4 = FUN_18001dbc0(3);
  if (cVar4 != '\0') {
    uVar9 = FUN_18001db50();
    local_1d0 = (longlong *)CONCAT44(local_1d0._4_4_,iVar6);
    local_1d8 = (longlong *)CONCAT44(local_1d8._4_4_,0x450);
    local_1c8 = param_3;
    FUN_180015b40(uVar9,3,"[%s@%d] BatchGetDouble module[%d] param[%s] is not input param",
                  "CUserModuleDelegate::BatchGetDouble");
  }
  uVar9 = FUN_18008eac0();
  FUN_1800fb3d0(uVar9,&local_148,iVar6,&local_108);
  if (local_148 == (int *)0x0) {
    iVar6 = _stricmp((char *)param_3,"Fixture");
    if ((iVar6 == 0) || (iVar6 = _stricmp((char *)param_3,"roi"), iVar6 == 0)) {
      cVar4 = FUN_18001dbc0(0);
      if (cVar4 != '\0') {
        plVar10 = (longlong *)FUN_18008f870(local_68,param_2);
        if (0xf < (ulonglong)plVar10[3]) {
          plVar10 = (longlong *)*plVar10;
        }
        uVar9 = FUN_18001db50();
        local_1d8 = (longlong *)CONCAT44(local_1d8._4_4_,0x45d);
        local_1d0 = plVar10;
        local_1c8 = param_3;
        FUN_180015b40(uVar9,0,"[%s@%d] Can not find any subscribe record, hInput=%s, szName=%s",
                      "CUserModuleDelegate::BatchGetDouble");
        goto joined_r0x000180121535;
      }
    }
    else {
      cVar4 = FUN_18001dbc0(0);
      if (cVar4 != '\0') {
        plVar10 = (longlong *)FUN_18008f870(local_88,param_2);
        if (0xf < (ulonglong)plVar10[3]) {
          plVar10 = (longlong *)*plVar10;
        }
        uVar9 = FUN_18001db50();
        local_1d8 = (longlong *)CONCAT44(local_1d8._4_4_,0x459);
        local_1d0 = plVar10;
        local_1c8 = param_3;
        FUN_180015b40(uVar9,0,"[%s@%d] Can not find any subscribe record, hInput=%s, szName=%s",
                      "CUserModuleDelegate::BatchGetDouble");
        local_68[0] = local_88[0];
        local_50 = local_70;
joined_r0x000180121535:
        if (0xf < local_50) {
          operator_delete(local_68[0]);
        }
      }
    }
    iVar5 = -0x1ffffce5;
  }
  else {
    iVar5 = 0;
    local_198 = 0;
    iVar3 = *local_148;
    if (iVar3 == 1) {
      local_190 = 0;
      iVar5 = FUN_18012d570(0,local_148 + 1,&local_190);
      if (iVar5 == 0) {
        *param_5 = local_190;
        local_198 = 1;
      }
    }
    else if (iVar3 == 2) {
      uVar9 = FUN_18008e6f0();
      FUN_18010aa90(uVar9,&local_188,iVar6);
      if (local_188 == (int *)0x0) {
        cVar4 = FUN_18001dbc0(4);
        if (cVar4 != '\0') {
          uVar9 = FUN_18001db50();
          local_1d0 = (longlong *)CONCAT44(local_1d0._4_4_,iVar6);
          local_1d8 = (longlong *)CONCAT44(local_1d8._4_4_,0x478);
          local_1c8 = param_3;
          FUN_180015b40(uVar9,4,
                        "[%s@%d] Subscribe global value, but can not find the module, moduleId=%d, szName=%s"
                        ,"CUserModuleDelegate::BatchGetDouble");
        }
        iVar5 = -0x1ffffcfe;
      }
      else {
        iVar6 = local_188[10];
        uVar9 = FUN_18008e6f0();
        FUN_180108f30(uVar9,&local_160,iVar6);
        if (local_160 == 0) {
          cVar4 = FUN_18001dbc0(4);
          if (cVar4 != '\0') {
            uVar9 = FUN_18001db50();
            local_1d0 = (longlong *)CONCAT44(local_1d0._4_4_,iVar6);
            local_1d8 = (longlong *)CONCAT44(local_1d8._4_4_,0x481);
            local_1c8 = param_3;
            FUN_180015b40(uVar9,4,
                          "[%s@%d] Subscribe global value, but can not find the procedure, procedureId=%d, szName=%s"
                          ,"CUserModuleDelegate::BatchGetDouble");
          }
          iVar5 = -0x1ffffcea;
        }
        else {
          local_170 = 0;
          puVar11 = (undefined8 *)FUN_18001ec90(local_160,&local_c8);
          if (0xf < (ulonglong)puVar11[3]) {
            puVar11 = (undefined8 *)*puVar11;
          }
          iVar5 = FUN_18012d570(extraout_XMM0_Qa_05,puVar11,&local_170);
          if (0xf < local_b0) {
            operator_delete((void *)CONCAT71(uStack_c7,local_c8));
          }
          local_b0 = 0xf;
          local_b8 = 0;
          local_c8 = 0;
          if (iVar5 == 0) {
            *param_5 = local_170;
            local_198 = 1;
          }
        }
        plVar10 = local_158;
        if (local_158 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_158 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_158)(local_158);
            LOCK();
            piVar2 = (int *)((longlong)plVar10 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_158 + 8))();
            }
          }
        }
      }
      plVar10 = local_180;
      if (local_180 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_180 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_180)(local_180);
          LOCK();
          piVar2 = (int *)((longlong)plVar10 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_180 + 8))();
          }
        }
      }
    }
    else if (iVar3 == 3) {
      local_194 = local_148[0x23];
      local_110 = 0xf;
      local_118 = 0;
      local_128 = 0;
      if ((char)local_148[0x24] != '\0') {
        lVar14 = -1;
        do {
          lVar14 = lVar14 + 1;
        } while (*(char *)((longlong)(local_148 + 0x24) + lVar14) != '\0');
      }
      uVar9 = FUN_180006300(&local_128);
      iVar6 = 0;
      if (0 < local_178) {
        local_188 = local_148 + 1;
        do {
          piVar2 = local_188;
          uVar7 = FUN_180125150(uVar9,local_188,iVar6,lVar15);
          iVar13 = local_194;
          iVar3 = *piVar2;
          cVar4 = FUN_1800bd0b0(extraout_XMM0_Qa,local_194);
          if (cVar4 == '\0') {
            plVar10 = (longlong *)(local_170 + (longlong)iVar6 * 8);
            uVar9 = FUN_18008e7e0(local_190);
            if (plVar10 != (longlong *)0x0) {
              local_1d0 = (longlong *)&local_198;
              local_1d8 = plVar10;
              iVar5 = FUN_1800cacd0(uVar9,iVar13,&local_128,uVar7);
              uVar9 = extraout_XMM0_Qa_00;
              goto LAB_18012170f;
            }
            iVar5 = -0x1fffffff;
LAB_1801217e5:
            cVar4 = FUN_18001dbc0(4);
            uVar9 = extraout_XMM0_Qa_03;
            if (cVar4 != '\0') {
              puVar11 = (undefined8 *)FUN_18008f870(&local_a8,iVar5);
              if (0xf < (ulonglong)puVar11[3]) {
                puVar11 = (undefined8 *)*puVar11;
              }
              puVar12 = &local_128;
              if (0xf < local_110) {
                puVar12 = (undefined1 *)CONCAT71(uStack_127,local_128);
              }
              uVar9 = FUN_18001db50();
              local_1b8 = local_194;
              local_1d0 = (longlong *)CONCAT44(local_1d0._4_4_,local_168);
              local_1d8 = (longlong *)CONCAT44(local_1d8._4_4_,0x4b9);
              local_1c8 = param_3;
              local_1c0 = iVar6;
              local_1b0 = puVar12;
              local_1a8 = uVar7;
              local_1a0 = puVar11;
              uVar9 = FUN_180015b40(uVar9,4,
                                    "[%s@%d] Mapping to variable, source[%d, %s, %d] --> dst[%d, %s, %d] failed, error code=%s"
                                    ,"CUserModuleDelegate::BatchGetDouble");
              if (0xf < local_90) {
                operator_delete((void *)CONCAT71(uStack_a7,local_a8));
                uVar9 = extraout_XMM0_Qa_04;
              }
              local_90 = 0xf;
              local_98 = 0;
              local_a8 = 0;
            }
          }
          else {
            local_138 = &DAT_1802b2208;
            FUN_1801e56b0(&DAT_1802b2208);
            plVar10 = (longlong *)(local_170 + (longlong)iVar6 * 8);
            uVar9 = FUN_18008ea30();
            if (plVar10 == (longlong *)0x0) {
LAB_180121689:
              uVar9 = FUN_18008e7e0(local_190);
              if (plVar10 == (longlong *)0x0) {
                iVar5 = -0x1fffffff;
              }
              else {
                local_1d0 = (longlong *)&local_198;
                local_1d8 = plVar10;
                iVar5 = FUN_1800cacd0(uVar9,iVar13,&local_128,uVar7);
              }
            }
            else {
              local_1d0 = (longlong *)&local_198;
              local_1d8 = plVar10;
              iVar8 = FUN_1800cacd0(uVar9,iVar13,&local_128,uVar7);
              iVar5 = 0;
              iVar13 = local_194;
              if (iVar8 != 0) goto LAB_180121689;
            }
            uVar9 = FUN_1801e5770(&DAT_1802b2208);
LAB_18012170f:
            if (iVar5 == 0) {
              if (iVar3 != 1) {
                local_198 = 1;
                break;
              }
            }
            else {
              if (iVar5 != -0x1ffffcec) goto LAB_1801217e5;
              cVar4 = FUN_18001dbc0(1);
              uVar9 = extraout_XMM0_Qa_01;
              if (cVar4 != '\0') {
                puVar11 = (undefined8 *)FUN_18008f870(&local_e8,0xe0000314);
                if (0xf < (ulonglong)puVar11[3]) {
                  puVar11 = (undefined8 *)*puVar11;
                }
                puVar12 = &local_128;
                if (0xf < local_110) {
                  puVar12 = (undefined1 *)CONCAT71(uStack_127,local_128);
                }
                uVar9 = FUN_18001db50();
                local_1b8 = local_194;
                local_1d0 = (longlong *)CONCAT44(local_1d0._4_4_,local_168);
                local_1d8 = (longlong *)CONCAT44(local_1d8._4_4_,0x4b4);
                local_1c8 = param_3;
                local_1c0 = iVar6;
                local_1b0 = puVar12;
                local_1a8 = uVar7;
                local_1a0 = puVar11;
                uVar9 = FUN_180015b40(uVar9,1,
                                      "[%s@%d] Mapping to variable, source[%d, %s, %d] --> dst[%d, %s, %d] failed, error code=%s"
                                      ,"CUserModuleDelegate::BatchGetDouble");
                if (0xf < local_d0) {
                  operator_delete((void *)CONCAT71(uStack_e7,local_e8));
                  uVar9 = extraout_XMM0_Qa_02;
                }
                local_d0 = 0xf;
                local_d8 = 0;
                local_e8 = 0;
              }
            }
          }
          iVar6 = iVar6 + 1;
          lVar15 = local_190;
        } while (iVar6 < local_178);
      }
      if (0xf < local_110) {
        operator_delete((void *)CONCAT71(uStack_127,local_128));
      }
    }
    else {
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        uVar9 = FUN_18001db50();
        local_1d8 = (longlong *)CONCAT44(local_1d8._4_4_,0x4c3);
        local_1d0 = param_3;
        FUN_180015b40(uVar9,4,"[%s@%d] Subscribe parameter error, can not find any match, szName=%s"
                      ,"CUserModuleDelegate::BatchGetDouble");
      }
      local_198 = 0;
      iVar5 = -0x1ffffce4;
    }
    *(undefined4 *)local_150 = local_198;
  }
  plVar10 = local_140;
  if (local_140 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_140 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_140)(local_140);
      LOCK();
      piVar2 = (int *)((longlong)plVar10 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_140 + 8))();
      }
    }
  }
LAB_180121aec:
  if (0xf < local_f0) {
    operator_delete((void *)CONCAT71(uStack_107,local_108));
  }
  return iVar5;
}

