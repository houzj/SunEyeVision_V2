
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1801201f0(undefined8 param_1,int *param_2,longlong *param_3,int param_4,int *param_5,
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
  undefined8 uVar10;
  longlong *plVar11;
  undefined8 *puVar12;
  undefined1 *puVar13;
  int iVar14;
  longlong lVar15;
  undefined4 uVar16;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined4 extraout_XMM0_Da_02;
  undefined4 extraout_XMM0_Da_03;
  undefined4 extraout_XMM0_Da_04;
  undefined4 extraout_XMM0_Da_05;
  undefined1 auStack_1e8 [32];
  int *local_1c8;
  longlong *local_1c0;
  longlong *local_1b8;
  int local_1b0;
  int local_1a8;
  undefined1 *local_1a0;
  undefined4 local_198;
  undefined8 *local_190;
  undefined4 local_188;
  int local_184;
  int local_180;
  int local_17c;
  int *local_178;
  longlong *local_170;
  int *local_168;
  longlong *local_160;
  undefined8 local_158;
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
  local_168 = param_5;
  local_150 = param_6;
  if ((((param_2 == (int *)0x0) || (param_3 == (longlong *)0x0)) || (param_5 == (int *)0x0)) ||
     (param_6 == (longlong *)0x0)) {
    return -0x1fffffff;
  }
  iVar6 = *param_2;
  uVar9 = *(undefined8 *)(param_2 + 2);
  local_184 = iVar6;
  local_180 = param_4;
  local_158 = uVar9;
  if (iVar6 == -1) {
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      uVar9 = FUN_18001db50();
      local_1c8 = (int *)CONCAT44(local_1c8._4_4_,0x317);
      local_1c0 = param_3;
      FUN_180015b40(uVar9,4,
                    "[%s@%d] Invalid input handle, can not find any module from it, szName=%s",
                    "CUserModuleDelegate::BatchGetFloat");
    }
    return -0x1ffffffa;
  }
  local_f0 = 0xf;
  local_f8 = 0;
  local_108 = 0;
  if ((char)*param_3 == '\0') {
    lVar15 = 0;
  }
  else {
    lVar15 = -1;
    do {
      lVar15 = lVar15 + 1;
    } while (*(char *)((longlong)param_3 + lVar15) != '\0');
  }
  uVar16 = FUN_180006300(&local_108,param_3,lVar15);
  cVar4 = FUN_18012d130(uVar16,iVar6,&local_108);
  if (cVar4 != '\0') {
    uVar9 = FUN_18008ea80();
    local_1c0 = local_150;
    local_1c8 = param_5;
    iVar5 = FUN_1800cabd0(uVar9,iVar6,&local_108,param_4);
    goto LAB_180120a4f;
  }
  cVar4 = FUN_18001dbc0(3);
  if (cVar4 != '\0') {
    uVar10 = FUN_18001db50();
    local_1c0 = (longlong *)CONCAT44(local_1c0._4_4_,iVar6);
    local_1c8 = (int *)CONCAT44(local_1c8._4_4_,0x323);
    local_1b8 = param_3;
    FUN_180015b40(uVar10,3,"[%s@%d] BatchGetFloat module[%d] param[%s] is not input param",
                  "CUserModuleDelegate::BatchGetFloat");
  }
  uVar10 = FUN_18008eac0();
  FUN_1800fb3d0(uVar10,&local_148,iVar6,&local_108);
  if (local_148 == (int *)0x0) {
    iVar6 = _stricmp((char *)param_3,"Fixture");
    if ((iVar6 == 0) || (iVar6 = _stricmp((char *)param_3,"roi"), iVar6 == 0)) {
      cVar4 = FUN_18001dbc0(0);
      if (cVar4 != '\0') {
        plVar11 = (longlong *)FUN_18008f870(local_68,param_2);
        if (0xf < (ulonglong)plVar11[3]) {
          plVar11 = (longlong *)*plVar11;
        }
        uVar9 = FUN_18001db50();
        local_1c8 = (int *)CONCAT44(local_1c8._4_4_,0x330);
        local_1c0 = plVar11;
        local_1b8 = param_3;
        FUN_180015b40(uVar9,0,"[%s@%d] Can not find any subscribe record, hInput=%s, szName=%s",
                      "CUserModuleDelegate::BatchGetFloat");
        goto joined_r0x000180120492;
      }
    }
    else {
      cVar4 = FUN_18001dbc0(0);
      if (cVar4 != '\0') {
        plVar11 = (longlong *)FUN_18008f870(local_88,param_2);
        if (0xf < (ulonglong)plVar11[3]) {
          plVar11 = (longlong *)*plVar11;
        }
        uVar9 = FUN_18001db50();
        local_1c8 = (int *)CONCAT44(local_1c8._4_4_,0x32c);
        local_1c0 = plVar11;
        local_1b8 = param_3;
        FUN_180015b40(uVar9,0,"[%s@%d] Can not find any subscribe record, hInput=%s, szName=%s",
                      "CUserModuleDelegate::BatchGetFloat");
        local_68[0] = local_88[0];
        local_50 = local_70;
joined_r0x000180120492:
        if (0xf < local_50) {
          operator_delete(local_68[0]);
        }
      }
    }
    iVar5 = -0x1ffffce5;
  }
  else {
    iVar5 = 0;
    local_188 = 0;
    iVar3 = *local_148;
    if (iVar3 == 1) {
      local_184 = 0;
      iVar5 = FUN_18012d4a0(0,local_148 + 1,&local_184);
      if (iVar5 == 0) {
        *param_5 = local_184;
        local_188 = 1;
      }
    }
    else if (iVar3 == 2) {
      uVar9 = FUN_18008e6f0();
      FUN_18010aa90(uVar9,&local_178,iVar6);
      if (local_178 == (int *)0x0) {
        cVar4 = FUN_18001dbc0(4);
        if (cVar4 != '\0') {
          uVar9 = FUN_18001db50();
          local_1c0 = (longlong *)CONCAT44(local_1c0._4_4_,iVar6);
          local_1c8 = (int *)CONCAT44(local_1c8._4_4_,0x34b);
          local_1b8 = param_3;
          FUN_180015b40(uVar9,4,
                        "[%s@%d] Subscribe global value, but can not find the module, moduleId=%d, szName=%s"
                        ,"CUserModuleDelegate::BatchGetFloat");
        }
        iVar5 = -0x1ffffcfe;
      }
      else {
        iVar6 = local_178[10];
        uVar9 = FUN_18008e6f0();
        FUN_180108f30(uVar9,&local_168,iVar6);
        if (local_168 == (int *)0x0) {
          cVar4 = FUN_18001dbc0(4);
          if (cVar4 != '\0') {
            uVar9 = FUN_18001db50();
            local_1c0 = (longlong *)CONCAT44(local_1c0._4_4_,iVar6);
            local_1c8 = (int *)CONCAT44(local_1c8._4_4_,0x354);
            local_1b8 = param_3;
            FUN_180015b40(uVar9,4,
                          "[%s@%d] Subscribe global value, but can not find the procedure, procedureId=%d, szName=%s"
                          ,"CUserModuleDelegate::BatchGetFloat");
          }
          iVar5 = -0x1ffffcea;
        }
        else {
          local_180 = 0;
          puVar12 = (undefined8 *)FUN_18001ec90(local_168,&local_c8);
          if (0xf < (ulonglong)puVar12[3]) {
            puVar12 = (undefined8 *)*puVar12;
          }
          iVar5 = FUN_18012d4a0(extraout_XMM0_Da_05,puVar12,&local_180);
          if (0xf < local_b0) {
            operator_delete((void *)CONCAT71(uStack_c7,local_c8));
          }
          local_b0 = 0xf;
          local_b8 = 0;
          local_c8 = 0;
          if (iVar5 == 0) {
            *param_5 = local_180;
            local_188 = 1;
          }
        }
        plVar11 = local_160;
        if (local_160 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_160 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_160)(local_160);
            LOCK();
            piVar2 = (int *)((longlong)plVar11 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_160 + 8))();
            }
          }
        }
      }
      plVar11 = local_170;
      if (local_170 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_170 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_170)(local_170);
          LOCK();
          piVar2 = (int *)((longlong)plVar11 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_170 + 8))();
          }
        }
      }
    }
    else if (iVar3 == 3) {
      local_17c = local_148[0x23];
      local_110 = 0xf;
      local_118 = 0;
      local_128 = 0;
      if ((char)local_148[0x24] != '\0') {
        lVar15 = -1;
        do {
          lVar15 = lVar15 + 1;
        } while (*(char *)((longlong)(local_148 + 0x24) + lVar15) != '\0');
      }
      uVar16 = FUN_180006300(&local_128);
      iVar6 = 0;
      if (0 < local_180) {
        local_178 = local_148 + 1;
        do {
          piVar2 = local_178;
          uVar7 = FUN_180125150(uVar16,local_178,iVar6,uVar9);
          iVar14 = local_17c;
          iVar3 = *piVar2;
          cVar4 = FUN_1800bd0b0(extraout_XMM0_Da,local_17c);
          if (cVar4 == '\0') {
            piVar2 = local_168 + iVar6;
            uVar9 = FUN_18008e7e0(local_158);
            if (piVar2 != (int *)0x0) {
              local_1c0 = (longlong *)&local_188;
              local_1c8 = piVar2;
              iVar5 = FUN_1800caab0(uVar9,iVar14,&local_128,uVar7);
              uVar16 = extraout_XMM0_Da_00;
              goto LAB_18012066d;
            }
            iVar5 = -0x1fffffff;
LAB_180120744:
            cVar4 = FUN_18001dbc0(4);
            uVar16 = extraout_XMM0_Da_03;
            if (cVar4 != '\0') {
              puVar12 = (undefined8 *)FUN_18008f870(&local_a8,iVar5);
              if (0xf < (ulonglong)puVar12[3]) {
                puVar12 = (undefined8 *)*puVar12;
              }
              puVar13 = &local_128;
              if (0xf < local_110) {
                puVar13 = (undefined1 *)CONCAT71(uStack_127,local_128);
              }
              uVar9 = FUN_18001db50();
              local_1a8 = local_17c;
              local_1c0 = (longlong *)CONCAT44(local_1c0._4_4_,local_184);
              local_1c8 = (int *)CONCAT44(local_1c8._4_4_,0x38c);
              local_1b8 = param_3;
              local_1b0 = iVar6;
              local_1a0 = puVar13;
              local_198 = uVar7;
              local_190 = puVar12;
              uVar16 = FUN_180015b40(uVar9,4,
                                     "[%s@%d] Mapping to variable, source[%d, %s, %d] --> dst[%d, %s, %d] failed, error code=%s"
                                     ,"CUserModuleDelegate::BatchGetFloat");
              if (0xf < local_90) {
                operator_delete((void *)CONCAT71(uStack_a7,local_a8));
                uVar16 = extraout_XMM0_Da_04;
              }
              local_90 = 0xf;
              local_98 = 0;
              local_a8 = 0;
            }
          }
          else {
            local_130 = &DAT_1802b2208;
            FUN_1801e56b0(&DAT_1802b2208);
            piVar2 = local_168 + iVar6;
            uVar9 = FUN_18008ea30();
            if (piVar2 == (int *)0x0) {
LAB_1801205e9:
              uVar9 = FUN_18008e7e0(local_158);
              if (piVar2 == (int *)0x0) {
                iVar5 = -0x1fffffff;
              }
              else {
                local_1c0 = (longlong *)&local_188;
                local_1c8 = piVar2;
                iVar5 = FUN_1800caab0(uVar9,iVar14,&local_128,uVar7);
              }
            }
            else {
              local_1c0 = (longlong *)&local_188;
              local_1c8 = piVar2;
              iVar8 = FUN_1800caab0(uVar9,iVar14,&local_128,uVar7);
              iVar5 = 0;
              iVar14 = local_17c;
              if (iVar8 != 0) goto LAB_1801205e9;
            }
            uVar16 = FUN_1801e5770(&DAT_1802b2208);
LAB_18012066d:
            if (iVar5 == 0) {
              if (iVar3 != 1) {
                local_188 = 1;
                break;
              }
            }
            else {
              if (iVar5 != -0x1ffffcec) goto LAB_180120744;
              cVar4 = FUN_18001dbc0(1);
              uVar16 = extraout_XMM0_Da_01;
              if (cVar4 != '\0') {
                puVar12 = (undefined8 *)FUN_18008f870(&local_e8,0xe0000314);
                if (0xf < (ulonglong)puVar12[3]) {
                  puVar12 = (undefined8 *)*puVar12;
                }
                puVar13 = &local_128;
                if (0xf < local_110) {
                  puVar13 = (undefined1 *)CONCAT71(uStack_127,local_128);
                }
                uVar9 = FUN_18001db50();
                local_1a8 = local_17c;
                local_1c0 = (longlong *)CONCAT44(local_1c0._4_4_,local_184);
                local_1c8 = (int *)CONCAT44(local_1c8._4_4_,0x387);
                local_1b8 = param_3;
                local_1b0 = iVar6;
                local_1a0 = puVar13;
                local_198 = uVar7;
                local_190 = puVar12;
                uVar16 = FUN_180015b40(uVar9,1,
                                       "[%s@%d] Mapping to variable, source[%d, %s, %d] --> dst[%d, %s, %d] failed, error code=%s"
                                       ,"CUserModuleDelegate::BatchGetFloat");
                if (0xf < local_d0) {
                  operator_delete((void *)CONCAT71(uStack_e7,local_e8));
                  uVar16 = extraout_XMM0_Da_02;
                }
                local_d0 = 0xf;
                local_d8 = 0;
                local_e8 = 0;
              }
            }
          }
          iVar6 = iVar6 + 1;
          uVar9 = local_158;
        } while (iVar6 < local_180);
      }
      if (0xf < local_110) {
        operator_delete((void *)CONCAT71(uStack_127,local_128));
      }
    }
    else {
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        uVar9 = FUN_18001db50();
        local_1c8 = (int *)CONCAT44(local_1c8._4_4_,0x396);
        local_1c0 = param_3;
        FUN_180015b40(uVar9,4,"[%s@%d] Subscribe parameter error, can not find any match, szName=%s"
                      ,"CUserModuleDelegate::BatchGetFloat");
      }
      local_188 = 0;
      iVar5 = -0x1ffffce4;
    }
    *(undefined4 *)local_150 = local_188;
  }
  plVar11 = local_140;
  if (local_140 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_140 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_140)(local_140);
      LOCK();
      piVar2 = (int *)((longlong)plVar11 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_140 + 8))();
      }
    }
  }
LAB_180120a4f:
  if (0xf < local_f0) {
    operator_delete((void *)CONCAT71(uStack_107,local_108));
  }
  return iVar5;
}

