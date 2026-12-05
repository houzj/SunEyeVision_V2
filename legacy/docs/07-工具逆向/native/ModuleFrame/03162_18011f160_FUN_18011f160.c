
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18011f160(undefined8 param_1,int *param_2,longlong *param_3,int param_4,int *param_5,
                 longlong *param_6)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  int iVar4;
  undefined4 uVar5;
  int iVar6;
  int iVar7;
  undefined8 uVar8;
  longlong *plVar9;
  undefined8 *puVar10;
  char *_Str;
  undefined1 *puVar11;
  int iVar12;
  longlong lVar13;
  int iVar14;
  undefined1 auStack_1c8 [32];
  int *local_1a8;
  longlong *local_1a0;
  longlong *local_198;
  int local_190;
  int local_188;
  undefined1 *local_180;
  undefined4 local_178;
  undefined8 *local_170;
  undefined4 local_168;
  int local_164;
  int *local_160;
  longlong *local_158;
  int local_150;
  int local_14c;
  int *local_148;
  longlong *local_140;
  undefined8 local_138;
  longlong *local_130;
  int *local_128;
  longlong *local_120;
  undefined8 local_118;
  undefined *local_110;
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
  undefined1 local_88;
  undefined7 uStack_87;
  undefined8 local_78;
  ulonglong local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_118 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_1c8;
  local_148 = param_5;
  local_130 = param_6;
  if ((((param_2 == (int *)0x0) || (param_3 == (longlong *)0x0)) || (param_5 == (int *)0x0)) ||
     (param_6 == (longlong *)0x0)) {
    iVar4 = -0x1fffffff;
  }
  else {
    iVar14 = *param_2;
    local_138 = *(undefined8 *)(param_2 + 2);
    local_150 = iVar14;
    local_14c = param_4;
    if (iVar14 == -1) {
      cVar3 = FUN_18001dbc0(4);
      if (cVar3 != '\0') {
        uVar8 = FUN_18001db50();
        local_1a8 = (int *)CONCAT44(local_1a8._4_4_,0x1ec);
        local_1a0 = param_3;
        FUN_180015b40(uVar8,4,
                      "[%s@%d] Invalid input handle, can not find any module from it, szName=%s",
                      "CUserModuleDelegate::BatchGetInt");
      }
      iVar4 = -0x1ffffffa;
    }
    else {
      local_d0 = 0xf;
      local_d8 = 0;
      local_e8 = 0;
      if ((char)*param_3 == '\0') {
        lVar13 = 0;
      }
      else {
        lVar13 = -1;
        do {
          lVar13 = lVar13 + 1;
        } while (*(char *)((longlong)param_3 + lVar13) != '\0');
      }
      FUN_180006300(&local_e8,param_3,lVar13);
      cVar3 = FUN_18012d130();
      if (cVar3 == '\0') {
        cVar3 = FUN_18001dbc0(3);
        if (cVar3 != '\0') {
          uVar8 = FUN_18001db50();
          local_1a0 = (longlong *)CONCAT44(local_1a0._4_4_,iVar14);
          local_1a8 = (int *)CONCAT44(local_1a8._4_4_,0x1f7);
          local_198 = param_3;
          FUN_180015b40(uVar8,3,"[%s@%d] BatchGetInt module[%d] param[%s] is not input param",
                        "CUserModuleDelegate::BatchGetInt");
        }
        uVar8 = FUN_18008eac0();
        FUN_1800fb3d0(uVar8,&local_128,iVar14,&local_e8);
        if (local_128 == (int *)0x0) {
          cVar3 = FUN_18001dbc0(0);
          if (cVar3 != '\0') {
            plVar9 = (longlong *)FUN_18008f870(local_68,param_2);
            if (0xf < (ulonglong)plVar9[3]) {
              plVar9 = (longlong *)*plVar9;
            }
            uVar8 = FUN_18001db50();
            local_1a8 = (int *)CONCAT44(local_1a8._4_4_,0x1fd);
            local_1a0 = plVar9;
            local_198 = param_3;
            FUN_180015b40(uVar8,0,"[%s@%d] Can not find any subscribe record, hInput=%s, szName=%s",
                          "CUserModuleDelegate::BatchGetInt");
            if (0xf < local_50) {
              operator_delete(local_68[0]);
            }
          }
          iVar4 = -0x1ffffce5;
        }
        else {
          iVar4 = 0;
          local_168 = 0;
          iVar7 = *local_128;
          if (iVar7 == 1) {
            cVar3 = FUN_18012d410(0,local_128 + 1);
            if (cVar3 == '\0') {
              iVar4 = -0x1fffffff;
              cVar3 = FUN_18001dbc0(1);
              if (cVar3 != '\0') {
                uVar8 = FUN_18001db50();
                local_1a0 = (longlong *)CONCAT44(local_1a0._4_4_,iVar14);
                local_1a8 = (int *)CONCAT44(local_1a8._4_4_,0x212);
                local_198 = param_3;
                FUN_180015b40(uVar8,1,
                              "[%s@%d] Subscribe constant value, but not in correct integer format, moduleId=%d, szName=%s"
                              ,"CUserModuleDelegate::BatchGetInt");
              }
            }
            else {
              iVar14 = atoi((char *)(local_128 + 1));
              *param_5 = iVar14;
              local_168 = 1;
            }
          }
          else if (iVar7 == 2) {
            uVar8 = FUN_18008e6f0();
            FUN_18010aa90(uVar8,&local_160,iVar14);
            if (local_160 == (int *)0x0) {
              cVar3 = FUN_18001dbc0(4);
              if (cVar3 != '\0') {
                uVar8 = FUN_18001db50();
                local_1a0 = (longlong *)CONCAT44(local_1a0._4_4_,iVar14);
                local_1a8 = (int *)CONCAT44(local_1a8._4_4_,0x21b);
                local_198 = param_3;
                FUN_180015b40(uVar8,4,
                              "[%s@%d] Subscribe global value, but can not find the module, moduleId=%d, szName=%s"
                              ,"CUserModuleDelegate::BatchGetInt");
              }
              iVar4 = -0x1ffffcfe;
            }
            else {
              iVar4 = local_160[10];
              uVar8 = FUN_18008e6f0();
              FUN_180108f30(uVar8,&local_148,iVar4);
              if (local_148 == (int *)0x0) {
                cVar3 = FUN_18001dbc0(4);
                if (cVar3 != '\0') {
                  uVar8 = FUN_18001db50();
                  local_1a0 = (longlong *)CONCAT44(local_1a0._4_4_,iVar4);
                  local_1a8 = (int *)CONCAT44(local_1a8._4_4_,0x224);
                  local_198 = param_3;
                  FUN_180015b40(uVar8,4,
                                "[%s@%d] Subscribe global value, but can not find the procedure, procedureId=%d, szName=%s"
                                ,"CUserModuleDelegate::BatchGetInt");
                }
                iVar4 = -0x1ffffcea;
              }
              else {
                iVar7 = 0;
                _Str = (char *)FUN_18001ec90(local_148,&local_a8);
                if (0xf < *(ulonglong *)(_Str + 0x18)) {
                  _Str = *(char **)_Str;
                }
                cVar3 = FUN_18012d410();
                if (cVar3 == '\0') {
                  iVar4 = -0x1fffffff;
                }
                else {
                  iVar7 = atoi(_Str);
                  iVar4 = 0;
                }
                if (0xf < local_90) {
                  operator_delete((void *)CONCAT71(uStack_a7,local_a8));
                }
                local_90 = 0xf;
                local_98 = 0;
                local_a8 = 0;
                if (iVar4 == 0) {
                  *param_5 = iVar7;
                  local_168 = 1;
                }
                else {
                  cVar3 = FUN_18001dbc0(1);
                  if (cVar3 != '\0') {
                    uVar8 = FUN_18001db50();
                    local_1a0 = (longlong *)CONCAT44(local_1a0._4_4_,iVar14);
                    local_1a8 = (int *)CONCAT44(local_1a8._4_4_,0x232);
                    local_198 = param_3;
                    FUN_180015b40(uVar8,1,
                                  "[%s@%d] Subscribe global value, but not in correct integer format, moduleId=%d, szName=%s"
                                  ,"CUserModuleDelegate::BatchGetInt");
                  }
                }
              }
              plVar9 = local_140;
              if (local_140 != (longlong *)0x0) {
                LOCK();
                plVar1 = local_140 + 1;
                *(int *)plVar1 = (int)*plVar1 + -1;
                UNLOCK();
                if ((int)*plVar1 == 0) {
                  (**(code **)*local_140)(local_140);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar9 + 0xc);
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  if (*piVar2 == 0) {
                    (**(code **)(*local_140 + 8))();
                  }
                }
              }
            }
            plVar9 = local_158;
            if (local_158 != (longlong *)0x0) {
              LOCK();
              plVar1 = local_158 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*local_158)(local_158);
                LOCK();
                piVar2 = (int *)((longlong)plVar9 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*local_158 + 8))();
                }
              }
            }
          }
          else if (iVar7 == 3) {
            local_164 = local_128[0x23];
            local_f0 = 0xf;
            local_f8 = 0;
            local_108 = 0;
            if ((char)local_128[0x24] != '\0') {
              lVar13 = -1;
              do {
                lVar13 = lVar13 + 1;
              } while (*(char *)((longlong)(local_128 + 0x24) + lVar13) != '\0');
            }
            FUN_180006300(&local_108);
            iVar14 = 0;
            if (0 < local_14c) {
              local_160 = local_128 + 1;
              do {
                piVar2 = local_160;
                uVar5 = FUN_180125150();
                iVar12 = local_164;
                iVar7 = *piVar2;
                cVar3 = FUN_1800bd0b0();
                if (cVar3 == '\0') {
                  piVar2 = local_148 + iVar14;
                  uVar8 = FUN_18008e7e0(local_138);
                  if (piVar2 != (int *)0x0) {
                    local_1a0 = (longlong *)&local_168;
                    local_1a8 = piVar2;
                    iVar4 = FUN_1800ca890(uVar8,iVar12,&local_108,uVar5);
                    goto LAB_18011f54d;
                  }
                  iVar4 = -0x1fffffff;
LAB_18011f624:
                  cVar3 = FUN_18001dbc0(4);
                  if (cVar3 != '\0') {
                    puVar10 = (undefined8 *)FUN_18008f870(&local_88,iVar4);
                    if (0xf < (ulonglong)puVar10[3]) {
                      puVar10 = (undefined8 *)*puVar10;
                    }
                    puVar11 = &local_108;
                    if (0xf < local_f0) {
                      puVar11 = (undefined1 *)CONCAT71(uStack_107,local_108);
                    }
                    uVar8 = FUN_18001db50();
                    local_188 = local_164;
                    local_1a0 = (longlong *)CONCAT44(local_1a0._4_4_,local_150);
                    local_1a8 = (int *)CONCAT44(local_1a8._4_4_,0x260);
                    local_198 = param_3;
                    local_190 = iVar14;
                    local_180 = puVar11;
                    local_178 = uVar5;
                    local_170 = puVar10;
                    FUN_180015b40(uVar8,4,
                                  "[%s@%d] Mapping to variable, source[%d, %s, %d] --> dst[%d, %s, %d] failed, error code=%s"
                                  ,"CUserModuleDelegate::BatchGetInt");
                    if (0xf < local_70) {
                      operator_delete((void *)CONCAT71(uStack_87,local_88));
                    }
                    local_70 = 0xf;
                    local_78 = 0;
                    local_88 = 0;
                  }
                }
                else {
                  local_110 = &DAT_1802b2208;
                  FUN_1801e56b0(&DAT_1802b2208);
                  piVar2 = local_148 + iVar14;
                  uVar8 = FUN_18008ea30();
                  if (piVar2 == (int *)0x0) {
LAB_18011f4c9:
                    uVar8 = FUN_18008e7e0(local_138);
                    if (piVar2 == (int *)0x0) {
                      iVar4 = -0x1fffffff;
                    }
                    else {
                      local_1a0 = (longlong *)&local_168;
                      local_1a8 = piVar2;
                      iVar4 = FUN_1800ca890(uVar8,iVar12,&local_108,uVar5);
                    }
                  }
                  else {
                    local_1a0 = (longlong *)&local_168;
                    local_1a8 = piVar2;
                    iVar6 = FUN_1800ca890(uVar8,iVar12,&local_108,uVar5);
                    iVar4 = 0;
                    iVar12 = local_164;
                    if (iVar6 != 0) goto LAB_18011f4c9;
                  }
                  FUN_1801e5770(&DAT_1802b2208);
LAB_18011f54d:
                  if (iVar4 == 0) {
                    if (iVar7 != 1) {
                      local_168 = 1;
                      break;
                    }
                  }
                  else {
                    if (iVar4 != -0x1ffffcec) goto LAB_18011f624;
                    cVar3 = FUN_18001dbc0(1);
                    if (cVar3 != '\0') {
                      puVar10 = (undefined8 *)FUN_18008f870(&local_c8,0xe0000314);
                      if (0xf < (ulonglong)puVar10[3]) {
                        puVar10 = (undefined8 *)*puVar10;
                      }
                      puVar11 = &local_108;
                      if (0xf < local_f0) {
                        puVar11 = (undefined1 *)CONCAT71(uStack_107,local_108);
                      }
                      uVar8 = FUN_18001db50();
                      local_188 = local_164;
                      local_1a0 = (longlong *)CONCAT44(local_1a0._4_4_,local_150);
                      local_1a8 = (int *)CONCAT44(local_1a8._4_4_,0x25b);
                      local_198 = param_3;
                      local_190 = iVar14;
                      local_180 = puVar11;
                      local_178 = uVar5;
                      local_170 = puVar10;
                      FUN_180015b40(uVar8,1,
                                    "[%s@%d] Mapping to variable, source[%d, %s, %d] --> dst[%d, %s, %d] failed, error code=%s"
                                    ,"CUserModuleDelegate::BatchGetInt");
                      if (0xf < local_b0) {
                        operator_delete((void *)CONCAT71(uStack_c7,local_c8));
                      }
                      local_b0 = 0xf;
                      local_b8 = 0;
                      local_c8 = 0;
                    }
                  }
                }
                iVar14 = iVar14 + 1;
              } while (iVar14 < local_14c);
            }
            if (0xf < local_f0) {
              operator_delete((void *)CONCAT71(uStack_107,local_108));
            }
          }
          else {
            cVar3 = FUN_18001dbc0(4);
            if (cVar3 != '\0') {
              uVar8 = FUN_18001db50();
              local_1a8 = (int *)CONCAT44(local_1a8._4_4_,0x269);
              local_1a0 = param_3;
              FUN_180015b40(uVar8,4,
                            "[%s@%d] Subscribe parameter error, can not find any match, szName=%s",
                            "CUserModuleDelegate::BatchGetInt");
            }
            local_168 = 0;
            iVar4 = -0x1ffffce4;
          }
          *(undefined4 *)local_130 = local_168;
        }
        plVar9 = local_120;
        if (local_120 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_120 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_120)(local_120);
            LOCK();
            piVar2 = (int *)((longlong)plVar9 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_120 + 8))();
            }
          }
        }
      }
      else {
        uVar8 = FUN_18008ea80();
        local_1a0 = local_130;
        local_1a8 = param_5;
        iVar4 = FUN_1800ca9b0(uVar8,iVar14,&local_e8,param_4);
      }
      if (0xf < local_d0) {
        operator_delete((void *)CONCAT71(uStack_e7,local_e8));
      }
    }
  }
  return iVar4;
}

