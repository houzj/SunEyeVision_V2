
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18011fa00(undefined8 param_1,int *param_2,longlong *param_3,undefined4 param_4,
                 undefined4 *param_5,longlong *param_6)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  int iVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  int iVar8;
  int iVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  undefined1 *puVar12;
  longlong lVar13;
  undefined4 uVar14;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined1 auStack_1d8 [32];
  undefined4 *local_1b8;
  longlong *local_1b0;
  longlong *local_1a8;
  undefined4 local_1a0;
  int local_198;
  undefined1 *local_190;
  undefined4 local_188;
  undefined8 *local_180;
  undefined4 local_178;
  undefined4 local_174;
  undefined4 local_170 [2];
  longlong local_168;
  longlong *local_160;
  longlong local_158;
  longlong *local_150;
  longlong *local_148;
  int *local_140;
  longlong *local_138;
  undefined8 local_130;
  undefined *local_128;
  undefined1 local_120;
  undefined7 uStack_11f;
  undefined8 local_110;
  ulonglong local_108;
  undefined1 local_100;
  undefined7 uStack_ff;
  undefined8 local_f0;
  ulonglong local_e8;
  undefined1 local_e0;
  undefined7 uStack_df;
  undefined8 local_d0;
  ulonglong local_c8;
  undefined1 local_c0;
  undefined7 uStack_bf;
  undefined8 local_b0;
  ulonglong local_a8;
  undefined1 local_a0;
  undefined7 uStack_9f;
  undefined8 local_90;
  ulonglong local_88;
  void *local_80 [3];
  ulonglong local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_130 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_1d8;
  local_148 = param_6;
  if (((param_3 == (longlong *)0x0) || (param_5 == (undefined4 *)0x0)) ||
     (param_6 == (longlong *)0x0)) {
    return -0x1fffffff;
  }
  iVar8 = *param_2;
  local_168 = *(longlong *)(param_2 + 2);
  local_170[0] = param_4;
  if (iVar8 == -1) {
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      uVar10 = FUN_18001db50();
      local_1b8 = (undefined4 *)CONCAT44(local_1b8._4_4_,0x285);
      local_1b0 = param_3;
      FUN_180015b40(uVar10,4,
                    "[%s@%d] Invalid input handle, can not find any module from it, szName=%s",
                    "CUserModuleDelegate::GetFloat");
    }
    return -0x1ffffffa;
  }
  local_e8 = 0xf;
  lVar13 = 0;
  local_f0 = 0;
  local_100 = 0;
  if ((char)*param_3 != '\0') {
    lVar13 = -1;
    do {
      lVar13 = lVar13 + 1;
    } while (*(char *)((longlong)param_3 + lVar13) != '\0');
  }
  uVar14 = FUN_180006300(&local_100,param_3,lVar13);
  cVar6 = FUN_18012d130(uVar14,iVar8,&local_100);
  if (cVar6 != '\0') {
    uVar10 = FUN_18008ea80();
    local_1b0 = local_148;
    local_1b8 = param_5;
    iVar7 = FUN_1800caab0(uVar10,iVar8,&local_100,param_4);
    goto LAB_1801201a8;
  }
  uVar10 = FUN_18008eac0();
  FUN_1800fb3d0(uVar10,&local_140,iVar8,&local_100);
  if (local_140 == (int *)0x0) {
    iVar8 = _stricmp((char *)param_3,"Fixture");
    if ((iVar8 == 0) || (iVar8 = _stricmp((char *)param_3,"roi"), iVar8 == 0)) {
      cVar6 = FUN_18001dbc0(0);
      if (cVar6 != '\0') {
        local_1b0 = (longlong *)FUN_18008f870(local_60,param_2);
        if (0xf < (ulonglong)local_1b0[3]) {
          local_1b0 = (longlong *)*local_1b0;
        }
        uVar10 = FUN_18001db50();
        local_1b8 = (undefined4 *)CONCAT44(local_1b8._4_4_,0x29a);
        local_1a8 = param_3;
        FUN_180015b40(uVar10,0,"[%s@%d] Can not find any subscribe record, hInput=%s, szName=%s",
                      "CUserModuleDelegate::GetFloat");
        goto joined_r0x00018011fc51;
      }
    }
    else {
      cVar6 = FUN_18001dbc0(0);
      if (cVar6 != '\0') {
        local_1b0 = (longlong *)FUN_18008f870(local_80,param_2);
        if (0xf < (ulonglong)local_1b0[3]) {
          local_1b0 = (longlong *)*local_1b0;
        }
        uVar10 = FUN_18001db50();
        local_1b8 = (undefined4 *)CONCAT44(local_1b8._4_4_,0x296);
        local_1a8 = param_3;
        FUN_180015b40(uVar10,0,"[%s@%d] Can not find any subscribe record, hInput=%s, szName=%s",
                      "CUserModuleDelegate::GetFloat");
        local_60[0] = local_80[0];
        local_48 = local_68;
joined_r0x00018011fc51:
        if (0xf < local_48) {
          operator_delete(local_60[0]);
        }
      }
    }
    iVar7 = -0x1ffffce5;
  }
  else {
    local_178 = 0;
    iVar7 = *local_140;
    if (iVar7 == 1) {
      local_174 = 0;
      iVar7 = FUN_18012d4a0(0,local_140 + 1,&local_174);
      if (iVar7 == 0) {
        *param_5 = local_174;
        local_178 = 1;
      }
    }
    else if (iVar7 == 2) {
      uVar10 = FUN_18008e6f0();
      FUN_18010aa90(uVar10,&local_168,iVar8);
      if (local_168 == 0) {
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 != '\0') {
          uVar10 = FUN_18001db50();
          local_1b0 = (longlong *)CONCAT44(local_1b0._4_4_,iVar8);
          local_1b8 = (undefined4 *)CONCAT44(local_1b8._4_4_,0x2b5);
          local_1a8 = param_3;
          FUN_180015b40(uVar10,4,
                        "[%s@%d] Subscribe global value, but can not find the module, moduleId=%d, szName=%s"
                        ,"CUserModuleDelegate::GetFloat");
        }
        iVar7 = -0x1ffffcfe;
      }
      else {
        uVar14 = *(undefined4 *)(local_168 + 0x28);
        uVar10 = FUN_18008e6f0();
        FUN_180108f30(uVar10,&local_158,uVar14);
        if (local_158 == 0) {
          cVar6 = FUN_18001dbc0(4);
          if (cVar6 != '\0') {
            uVar10 = FUN_18001db50();
            local_1b0 = (longlong *)CONCAT44(local_1b0._4_4_,uVar14);
            local_1b8 = (undefined4 *)CONCAT44(local_1b8._4_4_,0x2be);
            local_1a8 = param_3;
            FUN_180015b40(uVar10,4,
                          "[%s@%d] Subscribe global value, but can not find the procedure, procedureId=%d, szName=%s"
                          ,"CUserModuleDelegate::GetFloat");
          }
          iVar7 = -0x1ffffcea;
        }
        else {
          local_170[0] = 0;
          puVar11 = (undefined8 *)FUN_18001ec90(local_158,&local_e0);
          if (0xf < (ulonglong)puVar11[3]) {
            puVar11 = (undefined8 *)*puVar11;
          }
          iVar7 = FUN_18012d4a0(extraout_XMM0_Da_00,puVar11,local_170);
          if (0xf < local_c8) {
            operator_delete((void *)CONCAT71(uStack_df,local_e0));
          }
          local_c8 = 0xf;
          local_d0 = 0;
          local_e0 = 0;
          if (iVar7 == 0) {
            *param_5 = local_170[0];
            local_178 = 1;
          }
        }
        plVar5 = local_150;
        if (local_150 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_150 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_150)(local_150);
            LOCK();
            piVar2 = (int *)((longlong)plVar5 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_150 + 8))();
            }
          }
        }
      }
      plVar5 = local_160;
      if (local_160 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_160 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_160)(local_160);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_160 + 8))();
          }
        }
      }
    }
    else if (iVar7 == 3) {
      iVar3 = local_140[0x23];
      piVar2 = local_140 + 0x24;
      local_108 = 0xf;
      local_110 = 0;
      local_120 = 0;
      if ((char)*piVar2 == '\0') {
        lVar13 = 0;
      }
      else {
        lVar13 = -1;
        do {
          lVar13 = lVar13 + 1;
        } while (*(char *)((longlong)piVar2 + lVar13) != '\0');
      }
      uVar14 = FUN_180006300(&local_120,piVar2,lVar13);
      uVar14 = FUN_180125150(uVar14,local_140 + 1,local_170[0],local_168);
      iVar4 = local_140[1];
      local_174 = uVar14;
      cVar6 = FUN_1800bd0b0(extraout_XMM0_Da,iVar3);
      if (cVar6 == '\0') {
        uVar10 = FUN_18008e7e0(local_168);
        local_1b0 = (longlong *)&local_178;
        local_1b8 = param_5;
        iVar7 = FUN_1800caab0(uVar10,iVar3,&local_120,uVar14);
      }
      else {
        local_128 = &DAT_1802b2208;
        FUN_1801e56b0(&DAT_1802b2208);
        uVar10 = FUN_18008ea30();
        local_1b0 = (longlong *)&local_178;
        local_1b8 = param_5;
        iVar9 = FUN_1800caab0(uVar10,iVar3,&local_120,uVar14);
        iVar7 = 0;
        if (iVar9 != 0) {
          uVar10 = FUN_18008e7e0(local_168);
          local_1b0 = (longlong *)&local_178;
          local_1b8 = param_5;
          iVar7 = FUN_1800caab0(uVar10,iVar3,&local_120,local_174);
        }
        FUN_1801e5770(&DAT_1802b2208);
      }
      if (iVar7 == 0) {
        if (iVar4 != 1) {
          local_178 = 1;
        }
      }
      else if (iVar7 == -0x1ffffcec) {
        cVar6 = FUN_18001dbc0(1);
        if (cVar6 != '\0') {
          local_180 = (undefined8 *)FUN_18008f870(&local_c0,0xe0000314);
          if (0xf < (ulonglong)local_180[3]) {
            local_180 = (undefined8 *)*local_180;
          }
          puVar12 = &local_120;
          if (0xf < local_108) {
            puVar12 = (undefined1 *)CONCAT71(uStack_11f,local_120);
          }
          uVar10 = FUN_18001db50();
          local_188 = local_174;
          local_1a0 = local_170[0];
          local_1b0 = (longlong *)CONCAT44(local_1b0._4_4_,iVar8);
          local_1b8 = (undefined4 *)CONCAT44(local_1b8._4_4_,0x2ee);
          local_1a8 = param_3;
          local_198 = iVar3;
          local_190 = puVar12;
          FUN_180015b40(uVar10,1,
                        "[%s@%d] Mapping to variable, source[%d, %s, %d] --> dst[%d, %s, %d] failed, error code=%s"
                        ,"CUserModuleDelegate::GetFloat");
          if (0xf < local_a8) {
            operator_delete((void *)CONCAT71(uStack_bf,local_c0));
          }
          local_a8 = 0xf;
          local_b0 = 0;
          local_c0 = 0;
        }
      }
      else {
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 != '\0') {
          local_180 = (undefined8 *)FUN_18008f870(&local_a0,iVar7);
          if (0xf < (ulonglong)local_180[3]) {
            local_180 = (undefined8 *)*local_180;
          }
          puVar12 = &local_120;
          if (0xf < local_108) {
            puVar12 = (undefined1 *)CONCAT71(uStack_11f,local_120);
          }
          uVar10 = FUN_18001db50();
          local_188 = local_174;
          local_1a0 = local_170[0];
          local_1b0 = (longlong *)CONCAT44(local_1b0._4_4_,iVar8);
          local_1b8 = (undefined4 *)CONCAT44(local_1b8._4_4_,0x2f3);
          local_1a8 = param_3;
          local_198 = iVar3;
          local_190 = puVar12;
          FUN_180015b40(uVar10,4,
                        "[%s@%d] Mapping to variable, source[%d, %s, %d] --> dst[%d, %s, %d] failed, error code=%s"
                        ,"CUserModuleDelegate::GetFloat");
          if (0xf < local_88) {
            operator_delete((void *)CONCAT71(uStack_9f,local_a0));
          }
          local_88 = 0xf;
          local_90 = 0;
          local_a0 = 0;
        }
      }
      if (0xf < local_108) {
        operator_delete((void *)CONCAT71(uStack_11f,local_120));
      }
    }
    else {
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 != '\0') {
        uVar10 = FUN_18001db50();
        local_1b8 = (undefined4 *)CONCAT44(local_1b8._4_4_,0x2fb);
        local_1b0 = param_3;
        FUN_180015b40(uVar10,4,
                      "[%s@%d] Subscribe parameter error, can not find any match, szName=%s",
                      "CUserModuleDelegate::GetFloat");
      }
      local_178 = 0;
      iVar7 = -0x1ffffce4;
    }
    *(undefined4 *)local_148 = local_178;
  }
  plVar5 = local_138;
  if (local_138 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_138 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_138)(local_138);
      LOCK();
      piVar2 = (int *)((longlong)plVar5 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_138 + 8))();
      }
    }
  }
LAB_1801201a8:
  if (0xf < local_e8) {
    operator_delete((void *)CONCAT71(uStack_ff,local_100));
  }
  return iVar7;
}

