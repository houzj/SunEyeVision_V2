
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18011d850(undefined8 param_1,int *param_2,int *param_3,undefined4 param_4,char *param_5,
                 int param_6,int *param_7,undefined4 *param_8)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  undefined4 uVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  longlong lVar9;
  int iVar10;
  undefined1 *puVar11;
  longlong lVar12;
  int iVar13;
  undefined1 auStack_1c8 [32];
  char *local_1a8;
  int *local_1a0;
  int *local_198;
  undefined4 *local_190;
  int local_188;
  undefined1 *local_180;
  undefined4 local_178;
  undefined8 *local_170;
  undefined4 local_168;
  undefined4 local_164;
  int local_160;
  longlong local_158;
  longlong *local_150;
  undefined4 local_148;
  longlong local_140;
  longlong *local_138;
  int local_130;
  undefined4 *local_128;
  int *local_120;
  longlong *local_118;
  undefined *local_110;
  undefined8 local_108;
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
  
  local_108 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_1c8;
  local_128 = param_8;
  if ((((param_3 == (int *)0x0) || (param_5 == (char *)0x0)) || (param_7 == (int *)0x0)) ||
     (param_8 == (undefined4 *)0x0)) {
    iVar7 = -0x1fffffff;
  }
  else {
    iVar3 = *param_2;
    local_158 = *(longlong *)(param_2 + 2);
    local_148 = param_4;
    if (iVar3 == -1) {
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 != '\0') {
        uVar8 = FUN_18001db50();
        local_1a8 = (char *)CONCAT44(local_1a8._4_4_,0x25);
        local_1a0 = param_3;
        FUN_180015b40(uVar8,4,
                      "[%s@%d] Invalid input handle, can not find any module from it, szName=%s",
                      "CUserModuleDelegate::GetString");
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
        uVar8 = FUN_18008eac0();
        FUN_1800fb3d0(uVar8,&local_120,iVar3,&local_c0);
        if (local_120 == (int *)0x0) {
          cVar6 = FUN_18001dbc0(0);
          if (cVar6 != '\0') {
            local_1a0 = (int *)FUN_18008f870(local_60,param_2);
            if (0xf < *(ulonglong *)(local_1a0 + 6)) {
              local_1a0 = *(int **)local_1a0;
            }
            uVar8 = FUN_18001db50();
            local_1a8 = (char *)CONCAT44(local_1a8._4_4_,0x32);
            local_198 = param_3;
            FUN_180015b40(uVar8,0,"[%s@%d] Can not find any subscribe record, hInput=%s, szName=%s",
                          "CUserModuleDelegate::GetString");
            if (0xf < local_48) {
              operator_delete(local_60[0]);
            }
          }
          iVar7 = -0x1ffffce5;
        }
        else {
          iVar7 = 0;
          local_168 = 0;
          iVar10 = *local_120;
          if (iVar10 == 1) {
            lVar12 = -1;
            do {
              lVar9 = lVar12;
              lVar12 = lVar9 + 1;
            } while (*(char *)((longlong)local_120 + lVar9 + 5) != '\0');
            *param_7 = (int)lVar9 + 2;
            if ((int)(lVar9 + 1) < param_6) {
              sprintf_s(param_5,(longlong)param_6,"%s");
              local_168 = 1;
            }
            else {
              cVar6 = FUN_18001dbc0(4);
              if (cVar6 != '\0') {
                uVar8 = FUN_18001db50();
                local_1a8 = (char *)CONCAT44(local_1a8._4_4_,0x41);
                local_1a0 = param_3;
                FUN_180015b40(uVar8,4,
                              "[%s@%d] Subscribe constant value, but buffer is not enough, szName=%s"
                              ,"CUserModuleDelegate::GetString");
              }
              iVar7 = -0x1fffffee;
            }
          }
          else if (iVar10 == 2) {
            uVar8 = FUN_18008e6f0();
            FUN_18010aa90(uVar8,&local_158,iVar3);
            if (local_158 == 0) {
              cVar6 = FUN_18001dbc0(4);
              if (cVar6 != '\0') {
                uVar8 = FUN_18001db50();
                local_1a0 = (int *)CONCAT44(local_1a0._4_4_,iVar3);
                local_1a8 = (char *)CONCAT44(local_1a8._4_4_,0x51);
                local_198 = param_3;
                FUN_180015b40(uVar8,4,
                              "[%s@%d] Subscribe global value, but can not find the module, moduleId=%d, szName=%s"
                              ,"CUserModuleDelegate::GetString");
              }
              iVar7 = -0x1ffffcfe;
            }
            else {
              uVar4 = *(undefined4 *)(local_158 + 0x28);
              uVar8 = FUN_18008e6f0();
              FUN_180108f30(uVar8,&local_140,uVar4);
              if (local_140 == 0) {
                cVar6 = FUN_18001dbc0(4);
                if (cVar6 != '\0') {
                  uVar8 = FUN_18001db50();
                  local_1a0 = (int *)CONCAT44(local_1a0._4_4_,uVar4);
                  local_1a8 = (char *)CONCAT44(local_1a8._4_4_,0x5b);
                  local_198 = param_3;
                  FUN_180015b40(uVar8,4,
                                "[%s@%d] Subscribe global value, but can not find the procedure, procedureId=%d, szName=%s"
                                ,"CUserModuleDelegate::GetString");
                }
                iVar7 = -0x1ffffcea;
              }
              else {
                FUN_18001ec90(local_140,&local_e0);
                *param_7 = (int)local_d0 + 1;
                if ((int)local_d0 < param_6) {
                  sprintf_s(param_5,(longlong)param_6,"%s");
                  local_168 = 1;
                }
                else {
                  cVar6 = FUN_18001dbc0(4);
                  if (cVar6 != '\0') {
                    uVar8 = FUN_18001db50();
                    local_1a8 = (char *)CONCAT44(local_1a8._4_4_,0x65);
                    local_1a0 = param_3;
                    FUN_180015b40(uVar8,4,
                                  "[%s@%d] Subscribe global value, but buffer is not enough, szName=%s"
                                  ,"CUserModuleDelegate::GetString");
                  }
                  iVar7 = -0x1fffffee;
                }
                if (0xf < local_c8) {
                  operator_delete((void *)CONCAT71(uStack_df,local_e0));
                }
                local_c8 = 0xf;
                local_d0 = 0;
                local_e0 = 0;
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
          else if (iVar10 == 3) {
            iVar7 = local_120[0x23];
            local_e8 = 0xf;
            local_f0 = 0;
            local_100 = 0;
            if ((char)local_120[0x24] != '\0') {
              lVar12 = -1;
              do {
                lVar12 = lVar12 + 1;
              } while (*(char *)((longlong)(local_120 + 0x24) + lVar12) != '\0');
            }
            local_160 = iVar7;
            FUN_180006300(&local_100);
            local_164 = FUN_180125150();
            iVar10 = local_120[1];
            local_130 = iVar10;
            cVar6 = FUN_1800bd0b0();
            if (cVar6 == '\0') {
              uVar8 = FUN_18008e7e0(local_158);
              local_190 = &local_168;
              local_198 = param_7;
              local_1a0 = (int *)CONCAT44(local_1a0._4_4_,param_6);
              local_1a8 = param_5;
              iVar7 = FUN_1800ca390(uVar8,iVar7,&local_100,local_164);
              iVar13 = local_160;
            }
            else {
              local_110 = &DAT_1802b2208;
              FUN_1801e56b0(&DAT_1802b2208);
              uVar8 = FUN_18008ea30();
              uVar4 = local_164;
              local_190 = &local_168;
              local_198 = param_7;
              local_1a0 = (int *)CONCAT44(local_1a0._4_4_,param_6);
              local_1a8 = param_5;
              iVar7 = FUN_1800ca390(uVar8,iVar7,&local_100,local_164);
              iVar13 = local_160;
              if ((iVar7 != 0) && (iVar7 != -0x1fffffee)) {
                uVar8 = FUN_18008e7e0(local_158);
                iVar13 = local_160;
                local_190 = &local_168;
                local_198 = param_7;
                local_1a0 = (int *)CONCAT44(local_1a0._4_4_,param_6);
                local_1a8 = param_5;
                iVar7 = FUN_1800ca390(uVar8,local_160,&local_100,uVar4);
              }
              FUN_1801e5770(&DAT_1802b2208);
              iVar10 = local_130;
            }
            if (iVar7 == 0) {
              if (iVar10 != 1) {
                local_168 = 1;
              }
            }
            else if (iVar7 == -0x1ffffcec) {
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
                uVar8 = FUN_18001db50();
                local_178 = local_164;
                local_190 = (undefined4 *)CONCAT44(local_190._4_4_,local_148);
                local_1a0 = (int *)CONCAT44(local_1a0._4_4_,iVar3);
                local_1a8 = (char *)CONCAT44(local_1a8._4_4_,0x92);
                local_198 = param_3;
                local_188 = iVar13;
                local_180 = puVar11;
                FUN_180015b40(uVar8,1,
                              "[%s@%d] Mapping to variable, source[%d, %s, %d] --> dst[%d, %s, %d] failed, error code=%s"
                              ,"CUserModuleDelegate::GetString");
                if (0xf < local_68) {
                  operator_delete((void *)CONCAT71(uStack_7f,local_80));
                }
                local_68 = 0xf;
                local_70 = 0;
                local_80 = 0;
              }
            }
            else {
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
                uVar8 = FUN_18001db50();
                local_178 = local_164;
                local_190 = (undefined4 *)CONCAT44(local_190._4_4_,local_148);
                local_1a0 = (int *)CONCAT44(local_1a0._4_4_,iVar3);
                local_1a8 = (char *)CONCAT44(local_1a8._4_4_,0x97);
                local_198 = param_3;
                local_188 = iVar13;
                local_180 = puVar11;
                FUN_180015b40(uVar8,4,
                              "[%s@%d] Mapping to variable, source[%d, %s, %d] --> dst[%d, %s, %d] failed, error code=%s"
                              ,"CUserModuleDelegate::GetString");
                if (0xf < local_88) {
                  operator_delete((void *)CONCAT71(uStack_9f,local_a0));
                }
                local_88 = 0xf;
                local_90 = 0;
                local_a0 = 0;
              }
            }
            if (0xf < local_e8) {
              operator_delete((void *)CONCAT71(uStack_ff,local_100));
            }
          }
          else {
            cVar6 = FUN_18001dbc0(4);
            if (cVar6 != '\0') {
              uVar8 = FUN_18001db50();
              local_1a8 = (char *)CONCAT44(local_1a8._4_4_,0x9f);
              local_1a0 = param_3;
              FUN_180015b40(uVar8,4,
                            "[%s@%d] Subscribe parameter error, can not find any match, szName=%s",
                            "CUserModuleDelegate::GetString");
            }
            local_168 = 0;
            iVar7 = -0x1ffffce4;
          }
          *local_128 = local_168;
        }
        plVar5 = local_118;
        if (local_118 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_118 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_118)(local_118);
            LOCK();
            piVar2 = (int *)((longlong)plVar5 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_118 + 8))();
            }
          }
        }
      }
      else {
        uVar8 = FUN_18008ea80();
        local_190 = local_128;
        local_198 = param_7;
        local_1a0 = (int *)CONCAT44(local_1a0._4_4_,param_6);
        local_1a8 = param_5;
        iVar7 = FUN_1800ca390(uVar8,iVar3,&local_c0,param_4);
      }
      if (0xf < local_a8) {
        operator_delete((void *)CONCAT71(uStack_bf,local_c0));
      }
    }
  }
  return iVar7;
}

