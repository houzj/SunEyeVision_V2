
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180120aa0(undefined8 param_1,int *param_2,longlong *param_3,undefined4 param_4,
                 ulonglong *param_5,longlong *param_6)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  int iVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  int iVar8;
  undefined4 uVar9;
  int iVar10;
  undefined8 uVar11;
  undefined8 *puVar12;
  undefined1 *puVar13;
  longlong lVar14;
  undefined8 extraout_XMM0_Qa;
  undefined8 extraout_XMM0_Qa_00;
  undefined1 auStack_1e8 [32];
  ulonglong *local_1c8;
  longlong *local_1c0;
  longlong *local_1b8;
  undefined4 local_1b0;
  int local_1a8;
  undefined1 *local_1a0;
  undefined4 local_198;
  undefined8 *local_190;
  undefined4 local_188;
  undefined4 local_184;
  ulonglong local_180;
  ulonglong local_178;
  longlong local_170;
  longlong *local_168;
  longlong local_160;
  longlong *local_158;
  longlong *local_150;
  int *local_148;
  longlong *local_140;
  undefined8 local_138;
  undefined *local_130;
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
  
  local_138 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_1e8;
  local_180 = CONCAT44(local_180._4_4_,param_4);
  local_150 = param_6;
  if (((param_3 == (longlong *)0x0) || (param_5 == (ulonglong *)0x0)) ||
     (param_6 == (longlong *)0x0)) {
    return -0x1fffffff;
  }
  iVar8 = *param_2;
  local_178 = *(ulonglong *)(param_2 + 2);
  if (iVar8 == -1) {
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      uVar11 = FUN_18001db50();
      local_1c8 = (ulonglong *)CONCAT44(local_1c8._4_4_,0x3b2);
      local_1c0 = param_3;
      FUN_180015b40(uVar11,4,
                    "[%s@%d] Invalid input handle, can not find any module from it, szName=%s",
                    "CUserModuleDelegate::GetDouble");
    }
    return -0x1ffffffa;
  }
  local_f0 = 0xf;
  lVar14 = 0;
  local_f8 = 0;
  local_108 = 0;
  if ((char)*param_3 != '\0') {
    lVar14 = -1;
    do {
      lVar14 = lVar14 + 1;
    } while (*(char *)((longlong)param_3 + lVar14) != '\0');
  }
  uVar11 = FUN_180006300(&local_108,param_3,lVar14);
  cVar6 = FUN_18012d130(uVar11,iVar8,&local_108);
  if (cVar6 != '\0') {
    uVar11 = FUN_18008ea80();
    local_1c0 = local_150;
    local_1c8 = param_5;
    iVar7 = FUN_1800cacd0(uVar11,iVar8,&local_108,param_4);
    goto LAB_180121246;
  }
  uVar11 = FUN_18008eac0();
  FUN_1800fb3d0(uVar11,&local_148,iVar8,&local_108);
  if (local_148 == (int *)0x0) {
    iVar8 = _stricmp((char *)param_3,"Fixture");
    if ((iVar8 == 0) || (iVar8 = _stricmp((char *)param_3,"roi"), iVar8 == 0)) {
      cVar6 = FUN_18001dbc0(0);
      if (cVar6 != '\0') {
        local_1c0 = (longlong *)FUN_18008f870(local_68,param_2);
        if (0xf < (ulonglong)local_1c0[3]) {
          local_1c0 = (longlong *)*local_1c0;
        }
        uVar11 = FUN_18001db50();
        local_1c8 = (ulonglong *)CONCAT44(local_1c8._4_4_,0x3c7);
        local_1b8 = param_3;
        FUN_180015b40(uVar11,0,"[%s@%d] Can not find any subscribe record, hInput=%s, szName=%s",
                      "CUserModuleDelegate::GetDouble");
        goto joined_r0x000180120cf4;
      }
    }
    else {
      cVar6 = FUN_18001dbc0(0);
      if (cVar6 != '\0') {
        local_1c0 = (longlong *)FUN_18008f870(local_88,param_2);
        if (0xf < (ulonglong)local_1c0[3]) {
          local_1c0 = (longlong *)*local_1c0;
        }
        uVar11 = FUN_18001db50();
        local_1c8 = (ulonglong *)CONCAT44(local_1c8._4_4_,0x3c3);
        local_1b8 = param_3;
        FUN_180015b40(uVar11,0,"[%s@%d] Can not find any subscribe record, hInput=%s, szName=%s",
                      "CUserModuleDelegate::GetDouble");
        local_68[0] = local_88[0];
        local_50 = local_70;
joined_r0x000180120cf4:
        if (0xf < local_50) {
          operator_delete(local_68[0]);
        }
      }
    }
    iVar7 = -0x1ffffce5;
  }
  else {
    local_188 = 0;
    iVar7 = *local_148;
    if (iVar7 == 1) {
      local_180 = 0;
      iVar7 = FUN_18012d570(0,local_148 + 1,&local_180);
      if (iVar7 == 0) {
        *param_5 = local_180;
        local_188 = 1;
      }
    }
    else if (iVar7 == 2) {
      uVar11 = FUN_18008e6f0();
      FUN_18010aa90(uVar11,&local_170,iVar8);
      if (local_170 == 0) {
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 != '\0') {
          uVar11 = FUN_18001db50();
          local_1c0 = (longlong *)CONCAT44(local_1c0._4_4_,iVar8);
          local_1c8 = (ulonglong *)CONCAT44(local_1c8._4_4_,0x3e2);
          local_1b8 = param_3;
          FUN_180015b40(uVar11,4,
                        "[%s@%d] Subscribe global value, but can not find the module, moduleId=%d, szName=%s"
                        ,"CUserModuleDelegate::GetDouble");
        }
        iVar7 = -0x1ffffcfe;
      }
      else {
        uVar9 = *(undefined4 *)(local_170 + 0x28);
        uVar11 = FUN_18008e6f0();
        FUN_180108f30(uVar11,&local_160,uVar9);
        if (local_160 == 0) {
          cVar6 = FUN_18001dbc0(4);
          if (cVar6 != '\0') {
            uVar11 = FUN_18001db50();
            local_1c0 = (longlong *)CONCAT44(local_1c0._4_4_,uVar9);
            local_1c8 = (ulonglong *)CONCAT44(local_1c8._4_4_,0x3eb);
            local_1b8 = param_3;
            FUN_180015b40(uVar11,4,
                          "[%s@%d] Subscribe global value, but can not find the procedure, procedureId=%d, szName=%s"
                          ,"CUserModuleDelegate::GetDouble");
          }
          iVar7 = -0x1ffffcea;
        }
        else {
          local_178 = 0;
          puVar12 = (undefined8 *)FUN_18001ec90(local_160,&local_e8);
          if (0xf < (ulonglong)puVar12[3]) {
            puVar12 = (undefined8 *)*puVar12;
          }
          iVar7 = FUN_18012d570(extraout_XMM0_Qa_00,puVar12,&local_178);
          if (0xf < local_d0) {
            operator_delete((void *)CONCAT71(uStack_e7,local_e8));
          }
          local_d0 = 0xf;
          local_d8 = 0;
          local_e8 = 0;
          if (iVar7 == 0) {
            *param_5 = local_178;
            local_188 = 1;
          }
        }
        plVar5 = local_158;
        if (local_158 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_158 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_158)(local_158);
            LOCK();
            piVar2 = (int *)((longlong)plVar5 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_158 + 8))();
            }
          }
        }
      }
      plVar5 = local_168;
      if (local_168 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_168 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_168)(local_168);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_168 + 8))();
          }
        }
      }
    }
    else if (iVar7 == 3) {
      iVar3 = local_148[0x23];
      piVar2 = local_148 + 0x24;
      local_110 = 0xf;
      local_118 = 0;
      local_128 = 0;
      if ((char)*piVar2 == '\0') {
        lVar14 = 0;
      }
      else {
        lVar14 = -1;
        do {
          lVar14 = lVar14 + 1;
        } while (*(char *)((longlong)piVar2 + lVar14) != '\0');
      }
      uVar11 = FUN_180006300(&local_128,piVar2,lVar14);
      uVar9 = FUN_180125150(uVar11,local_148 + 1,local_180 & 0xffffffff,local_178);
      iVar4 = local_148[1];
      local_184 = uVar9;
      cVar6 = FUN_1800bd0b0(extraout_XMM0_Qa,iVar3);
      if (cVar6 == '\0') {
        uVar11 = FUN_18008e7e0(local_178);
        local_1c0 = (longlong *)&local_188;
        local_1c8 = param_5;
        iVar7 = FUN_1800cacd0(uVar11,iVar3,&local_128,uVar9);
      }
      else {
        local_130 = &DAT_1802b2208;
        FUN_1801e56b0(&DAT_1802b2208);
        uVar11 = FUN_18008ea30();
        local_1c0 = (longlong *)&local_188;
        local_1c8 = param_5;
        iVar10 = FUN_1800cacd0(uVar11,iVar3,&local_128,uVar9);
        iVar7 = 0;
        if (iVar10 != 0) {
          uVar11 = FUN_18008e7e0(local_178);
          local_1c0 = (longlong *)&local_188;
          local_1c8 = param_5;
          iVar7 = FUN_1800cacd0(uVar11,iVar3,&local_128,local_184);
        }
        FUN_1801e5770(&DAT_1802b2208);
      }
      if (iVar7 == 0) {
        if (iVar4 != 1) {
          local_188 = 1;
        }
      }
      else if (iVar7 == -0x1ffffcec) {
        cVar6 = FUN_18001dbc0(1);
        if (cVar6 != '\0') {
          local_190 = (undefined8 *)FUN_18008f870(&local_c8,0xe0000314);
          if (0xf < (ulonglong)local_190[3]) {
            local_190 = (undefined8 *)*local_190;
          }
          puVar13 = &local_128;
          if (0xf < local_110) {
            puVar13 = (undefined1 *)CONCAT71(uStack_127,local_128);
          }
          uVar11 = FUN_18001db50();
          local_198 = local_184;
          local_1b0 = (undefined4)local_180;
          local_1c0 = (longlong *)CONCAT44(local_1c0._4_4_,iVar8);
          local_1c8 = (ulonglong *)CONCAT44(local_1c8._4_4_,0x41b);
          local_1b8 = param_3;
          local_1a8 = iVar3;
          local_1a0 = puVar13;
          FUN_180015b40(uVar11,1,
                        "[%s@%d] Mapping to variable, source[%d, %s, %d] --> dst[%d, %s, %d] failed, error code=%s"
                        ,"CUserModuleDelegate::GetDouble");
          if (0xf < local_b0) {
            operator_delete((void *)CONCAT71(uStack_c7,local_c8));
          }
          local_b0 = 0xf;
          local_b8 = 0;
          local_c8 = 0;
        }
      }
      else {
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 != '\0') {
          local_190 = (undefined8 *)FUN_18008f870(&local_a8,iVar7);
          if (0xf < (ulonglong)local_190[3]) {
            local_190 = (undefined8 *)*local_190;
          }
          puVar13 = &local_128;
          if (0xf < local_110) {
            puVar13 = (undefined1 *)CONCAT71(uStack_127,local_128);
          }
          uVar11 = FUN_18001db50();
          local_198 = local_184;
          local_1b0 = (undefined4)local_180;
          local_1c0 = (longlong *)CONCAT44(local_1c0._4_4_,iVar8);
          local_1c8 = (ulonglong *)CONCAT44(local_1c8._4_4_,0x420);
          local_1b8 = param_3;
          local_1a8 = iVar3;
          local_1a0 = puVar13;
          FUN_180015b40(uVar11,4,
                        "[%s@%d] Mapping to variable, source[%d, %s, %d] --> dst[%d, %s, %d] failed, error code=%s"
                        ,"CUserModuleDelegate::GetDouble");
          if (0xf < local_90) {
            operator_delete((void *)CONCAT71(uStack_a7,local_a8));
          }
          local_90 = 0xf;
          local_98 = 0;
          local_a8 = 0;
        }
      }
      if (0xf < local_110) {
        operator_delete((void *)CONCAT71(uStack_127,local_128));
      }
    }
    else {
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 != '\0') {
        uVar11 = FUN_18001db50();
        local_1c8 = (ulonglong *)CONCAT44(local_1c8._4_4_,0x428);
        local_1c0 = param_3;
        FUN_180015b40(uVar11,4,
                      "[%s@%d] Subscribe parameter error, can not find any match, szName=%s",
                      "CUserModuleDelegate::GetDouble");
      }
      local_188 = 0;
      iVar7 = -0x1ffffce4;
    }
    *(undefined4 *)local_150 = local_188;
  }
  plVar5 = local_140;
  if (local_140 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_140 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_140)(local_140);
      LOCK();
      piVar2 = (int *)((longlong)plVar5 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_140 + 8))();
      }
    }
  }
LAB_180121246:
  if (0xf < local_f0) {
    operator_delete((void *)CONCAT71(uStack_107,local_108));
  }
  return iVar7;
}

