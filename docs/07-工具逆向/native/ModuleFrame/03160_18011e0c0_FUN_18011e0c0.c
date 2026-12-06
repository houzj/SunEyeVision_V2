
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18011e0c0(undefined8 param_1,int *param_2,int *param_3,longlong *param_4,int param_5,
                 int *param_6,int *param_7)

{
  longlong *plVar1;
  longlong lVar2;
  longlong lVar3;
  int *piVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  int iVar8;
  undefined8 uVar9;
  int *piVar10;
  undefined1 *puVar11;
  longlong lVar12;
  int iVar13;
  undefined1 auStack_1c8 [32];
  longlong local_1a8;
  int *local_1a0;
  int *local_198;
  int *local_190;
  int local_188;
  undefined1 *local_180;
  undefined4 local_178;
  undefined8 *local_170;
  int local_168;
  int local_164;
  undefined4 local_160;
  int *local_158;
  longlong *local_150;
  longlong local_148;
  longlong *local_140;
  int local_138;
  int *local_130;
  int *local_128;
  longlong *local_120;
  int *local_118;
  undefined8 local_110;
  undefined *local_108;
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
  undefined1 local_80;
  undefined7 uStack_7f;
  undefined8 local_70;
  ulonglong local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_110 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_1c8;
  local_130 = param_6;
  local_118 = param_7;
  if ((((param_2 == (int *)0x0) || (param_3 == (int *)0x0)) || (param_4 == (longlong *)0x0)) ||
     ((param_6 == (int *)0x0 || (param_7 == (int *)0x0)))) {
    iVar7 = -0x1fffffff;
  }
  else {
    iVar13 = *param_2;
    local_148 = *(longlong *)(param_2 + 2);
    local_138 = iVar13;
    if (iVar13 == -1) {
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 != '\0') {
        uVar9 = FUN_18001db50();
        local_1a8 = CONCAT44(local_1a8._4_4_,0xba);
        local_1a0 = param_3;
        FUN_180015b40(uVar9,4,
                      "[%s@%d] Invalid input handle, can not find any module from it, szName=%s",
                      "CUserModuleDelegate::BatchGetString");
      }
      iVar7 = -0x1ffffffa;
    }
    else {
      local_a8 = 0xf;
      local_b0 = 0;
      local_c0 = 0;
      if ((char)*param_3 == '\0') {
        lVar12 = 0;
      }
      else {
        lVar12 = -1;
        do {
          lVar12 = lVar12 + 1;
        } while (*(char *)((longlong)param_3 + lVar12) != '\0');
      }
      FUN_180006300(&local_c0,param_3,lVar12);
      cVar6 = FUN_18012d130();
      if (cVar6 == '\0') {
        cVar6 = FUN_18001dbc0(3);
        if (cVar6 != '\0') {
          uVar9 = FUN_18001db50();
          local_1a0 = (int *)CONCAT44(local_1a0._4_4_,iVar13);
          local_1a8 = CONCAT44(local_1a8._4_4_,0xc5);
          local_198 = param_3;
          FUN_180015b40(uVar9,3,"[%s@%d] BatchGetString module[%d] param[%s] is not input param",
                        "CUserModuleDelegate::BatchGetString");
        }
        uVar9 = FUN_18008eac0();
        FUN_1800fb3d0(uVar9,&local_128,iVar13,&local_c0);
        if (local_128 == (int *)0x0) {
          cVar6 = FUN_18001dbc0(0);
          if (cVar6 != '\0') {
            piVar10 = (int *)FUN_18008f870(local_60,param_2);
            if (0xf < *(ulonglong *)(piVar10 + 6)) {
              piVar10 = *(int **)piVar10;
            }
            uVar9 = FUN_18001db50();
            local_1a8 = CONCAT44(local_1a8._4_4_,0xcb);
            local_1a0 = piVar10;
            local_198 = param_3;
            FUN_180015b40(uVar9,0,"[%s@%d] Can not find any subscribe record, hInput=%s, szName=%s",
                          "CUserModuleDelegate::BatchGetString");
            if (0xf < local_48) {
              operator_delete(local_60[0]);
            }
          }
          iVar7 = -0x1ffffce5;
        }
        else {
          iVar7 = 0;
          local_168 = 0;
          iVar8 = *local_128;
          if (iVar8 == 1) {
            lVar12 = -1;
            do {
              lVar2 = lVar12 + 1;
              lVar3 = lVar12 + 5;
              lVar12 = lVar2;
            } while (*(char *)((longlong)local_128 + lVar3) != '\0');
            iVar13 = (int)lVar2 + 1;
            if (*param_6 < iVar13) {
              *param_6 = iVar13;
              cVar6 = FUN_18001dbc0(4);
              if (cVar6 != '\0') {
                uVar9 = FUN_18001db50();
                local_1a8 = CONCAT44(local_1a8._4_4_,0xda);
                local_1a0 = param_3;
                FUN_180015b40(uVar9,4,
                              "[%s@%d] Subscribe constant value, but buffer is not enough, szName=%s"
                              ,"CUserModuleDelegate::BatchGetString");
              }
              iVar7 = -0x1fffffee;
            }
            else {
              sprintf_s((char *)*param_4,(longlong)*param_6,"%s");
              local_168 = 1;
            }
          }
          else if (iVar8 == 2) {
            uVar9 = FUN_18008e6f0();
            FUN_18010aa90(uVar9,&local_158,iVar13);
            if (local_158 == (int *)0x0) {
              cVar6 = FUN_18001dbc0(4);
              if (cVar6 != '\0') {
                uVar9 = FUN_18001db50();
                local_1a0 = (int *)CONCAT44(local_1a0._4_4_,iVar13);
                local_1a8 = CONCAT44(local_1a8._4_4_,0xea);
                local_198 = param_3;
                FUN_180015b40(uVar9,4,
                              "[%s@%d] Subscribe global value, but can not find the module, moduleId=%d, szName=%s"
                              ,"CUserModuleDelegate::BatchGetString");
              }
              iVar7 = -0x1ffffcfe;
            }
            else {
              iVar13 = local_158[10];
              uVar9 = FUN_18008e6f0();
              FUN_180108f30(uVar9,&local_148,iVar13);
              if (local_148 == 0) {
                cVar6 = FUN_18001dbc0(4);
                if (cVar6 != '\0') {
                  uVar9 = FUN_18001db50();
                  local_1a0 = (int *)CONCAT44(local_1a0._4_4_,iVar13);
                  local_1a8 = CONCAT44(local_1a8._4_4_,0xf4);
                  local_198 = param_3;
                  FUN_180015b40(uVar9,4,
                                "[%s@%d] Subscribe global value, but can not find the procedure, procedureId=%d, szName=%s"
                                ,"CUserModuleDelegate::BatchGetString");
                }
                iVar7 = -0x1ffffcea;
              }
              else {
                FUN_18001ec90(local_148,&local_e0);
                if (*param_6 < (int)local_d0 + 1) {
                  *param_6 = (int)local_d0 + 1;
                  cVar6 = FUN_18001dbc0(4);
                  if (cVar6 != '\0') {
                    uVar9 = FUN_18001db50();
                    local_1a8 = CONCAT44(local_1a8._4_4_,0xfe);
                    local_1a0 = param_3;
                    FUN_180015b40(uVar9,4,
                                  "[%s@%d] Subscribe global value, but buffer is not enough, szName=%s"
                                  ,"CUserModuleDelegate::BatchGetString");
                  }
                  iVar7 = -0x1fffffee;
                }
                else {
                  sprintf_s((char *)*param_4,(longlong)*param_6,"%s");
                  local_168 = 1;
                }
                if (0xf < local_c8) {
                  operator_delete((void *)CONCAT71(uStack_df,local_e0));
                }
                local_c8 = 0xf;
                local_d0 = 0;
                local_e0 = 0;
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
                  piVar10 = (int *)((longlong)plVar5 + 0xc);
                  *piVar10 = *piVar10 + -1;
                  UNLOCK();
                  if (*piVar10 == 0) {
                    (**(code **)(*local_140 + 8))();
                  }
                }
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
                piVar10 = (int *)((longlong)plVar5 + 0xc);
                *piVar10 = *piVar10 + -1;
                UNLOCK();
                if (*piVar10 == 0) {
                  (**(code **)(*local_150 + 8))();
                }
              }
            }
          }
          else if (iVar8 == 3) {
            local_164 = local_128[0x23];
            local_e8 = 0xf;
            local_f0 = 0;
            local_100 = 0;
            if ((char)local_128[0x24] != '\0') {
              lVar12 = -1;
              do {
                lVar12 = lVar12 + 1;
              } while (*(char *)((longlong)(local_128 + 0x24) + lVar12) != '\0');
            }
            FUN_180006300(&local_100);
            piVar10 = local_130;
            iVar13 = 0;
            if (0 < param_5) {
              local_158 = local_128 + 1;
              do {
                piVar4 = local_158;
                local_160 = FUN_180125150();
                local_130 = (int *)CONCAT44(local_130._4_4_,*piVar4);
                cVar6 = FUN_1800bd0b0();
                if (cVar6 == '\0') {
                  lVar12 = *param_4;
                  uVar9 = FUN_18008e7e0(local_148);
                  if (lVar12 != 0) {
                    local_190 = &local_168;
                    local_198 = piVar10;
                    local_1a0 = (int *)CONCAT44(local_1a0._4_4_,param_5);
                    local_1a8 = lVar12;
                    iVar7 = FUN_1800ca390(uVar9,local_164,&local_100,local_160);
                    goto LAB_18011e4d9;
                  }
                  iVar7 = -0x1fffffff;
LAB_18011e5d1:
                  cVar6 = FUN_18001dbc0(4);
                  if (cVar6 != '\0') {
                    local_170 = (undefined8 *)FUN_18008f870(&local_a0,iVar7);
                    if (0xf < (ulonglong)local_170[3]) {
                      local_170 = (undefined8 *)*local_170;
                    }
                    puVar11 = &local_100;
                    if (0xf < local_e8) {
                      puVar11 = (undefined1 *)CONCAT71(uStack_ff,local_100);
                    }
                    uVar9 = FUN_18001db50();
                    local_178 = local_160;
                    local_188 = local_164;
                    local_190 = (int *)CONCAT44(local_190._4_4_,iVar13);
                    local_1a0 = (int *)CONCAT44(local_1a0._4_4_,local_138);
                    local_1a8 = CONCAT44(local_1a8._4_4_,0x134);
                    local_198 = param_3;
                    local_180 = puVar11;
                    FUN_180015b40(uVar9,4,
                                  "[%s@%d] Mapping to variable, source[%d, %s, %d] --> dst[%d, %s, %d] failed, error code=%s"
                                  ,"CUserModuleDelegate::BatchGetString");
                    if (0xf < local_88) {
                      operator_delete((void *)CONCAT71(uStack_9f,local_a0));
                    }
                    local_88 = 0xf;
                    local_90 = 0;
                    local_a0 = 0;
                  }
                  break;
                }
                local_108 = &DAT_1802b2208;
                FUN_1801e56b0(&DAT_1802b2208);
                lVar12 = *param_4;
                uVar9 = FUN_18008ea30();
                if (lVar12 == 0) {
LAB_18011e43e:
                  lVar12 = *param_4;
                  uVar9 = FUN_18008e7e0(local_148);
                  if (lVar12 == 0) {
                    iVar7 = -0x1fffffff;
                  }
                  else {
                    local_190 = &local_168;
                    local_198 = piVar10;
                    local_1a0 = (int *)CONCAT44(local_1a0._4_4_,param_5);
                    local_1a8 = lVar12;
                    iVar7 = FUN_1800ca390(uVar9,local_164,&local_100,local_160);
                  }
                }
                else {
                  local_190 = &local_168;
                  local_198 = piVar10;
                  local_1a0 = (int *)CONCAT44(local_1a0._4_4_,param_5);
                  local_1a8 = lVar12;
                  iVar8 = FUN_1800ca390(uVar9,local_164,&local_100,local_160);
                  iVar7 = 0;
                  if (iVar8 != 0) goto LAB_18011e43e;
                }
                FUN_1801e5770(&DAT_1802b2208);
LAB_18011e4d9:
                if (iVar7 != 0) {
                  if (iVar7 != -0x1ffffcec) goto LAB_18011e5d1;
                  cVar6 = FUN_18001dbc0(1);
                  if (cVar6 != '\0') {
                    local_170 = (undefined8 *)FUN_18008f870(&local_80,0xe0000314);
                    if (0xf < (ulonglong)local_170[3]) {
                      local_170 = (undefined8 *)*local_170;
                    }
                    puVar11 = &local_100;
                    if (0xf < local_e8) {
                      puVar11 = (undefined1 *)CONCAT71(uStack_ff,local_100);
                    }
                    uVar9 = FUN_18001db50();
                    local_178 = local_160;
                    local_188 = local_164;
                    local_190 = (int *)CONCAT44(local_190._4_4_,iVar13);
                    local_1a0 = (int *)CONCAT44(local_1a0._4_4_,local_138);
                    local_1a8 = CONCAT44(local_1a8._4_4_,0x12f);
                    local_198 = param_3;
                    local_180 = puVar11;
                    FUN_180015b40(uVar9,1,
                                  "[%s@%d] Mapping to variable, source[%d, %s, %d] --> dst[%d, %s, %d] failed, error code=%s"
                                  ,"CUserModuleDelegate::BatchGetString");
                    if (0xf < local_68) {
                      operator_delete((void *)CONCAT71(uStack_7f,local_80));
                    }
                    local_68 = 0xf;
                    local_70 = 0;
                    local_80 = 0;
                  }
                  break;
                }
                if ((int)local_130 != 1) {
                  local_168 = 1;
                  break;
                }
                iVar13 = iVar13 + 1;
                param_4 = param_4 + 1;
              } while (iVar13 < param_5);
            }
            if (0xf < local_e8) {
              operator_delete((void *)CONCAT71(uStack_ff,local_100));
            }
          }
          else {
            cVar6 = FUN_18001dbc0(4);
            if (cVar6 != '\0') {
              uVar9 = FUN_18001db50();
              local_1a8 = CONCAT44(local_1a8._4_4_,0x13f);
              local_1a0 = param_3;
              FUN_180015b40(uVar9,4,
                            "[%s@%d] Subscribe parameter error, can not find any match, szName=%s",
                            "CUserModuleDelegate::BatchGetString");
            }
            local_168 = 0;
            iVar7 = -0x1ffffce4;
          }
          *local_118 = local_168;
        }
        plVar5 = local_120;
        if (local_120 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_120 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_120)(local_120);
            LOCK();
            piVar10 = (int *)((longlong)plVar5 + 0xc);
            *piVar10 = *piVar10 + -1;
            UNLOCK();
            if (*piVar10 == 0) {
              (**(code **)(*local_120 + 8))();
            }
          }
        }
      }
      else {
        uVar9 = FUN_18008ea80();
        local_198 = param_7;
        local_1a0 = param_6;
        local_1a8 = CONCAT44(local_1a8._4_4_,param_5);
        iVar7 = FUN_1800ca660(uVar9,iVar13,&local_c0,param_4);
      }
      if (0xf < local_a8) {
        operator_delete((void *)CONCAT71(uStack_bf,local_c0));
      }
    }
  }
  return iVar7;
}

