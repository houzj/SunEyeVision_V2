
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_18011e990(undefined8 param_1,int *param_2,longlong *param_3,undefined4 param_4,
                       int *param_5,longlong *param_6)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  char cVar5;
  uint uVar6;
  undefined4 uVar7;
  int iVar8;
  int iVar9;
  int iVar10;
  undefined8 uVar11;
  ulonglong uVar12;
  char *_Str;
  undefined1 *puVar13;
  longlong lVar14;
  undefined1 auStack_1b8 [32];
  int *local_198;
  longlong *local_190;
  longlong *local_188;
  undefined4 local_180;
  int local_178;
  undefined1 *local_170;
  undefined4 local_168;
  undefined8 *local_160;
  undefined4 local_158;
  undefined4 local_154;
  undefined4 local_150;
  longlong local_148;
  longlong *local_140;
  longlong local_138;
  longlong *local_130;
  int *local_128;
  longlong *local_120;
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
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_1b8;
  local_118 = param_6;
  if (((param_3 == (longlong *)0x0) || (param_5 == (int *)0x0)) || (param_6 == (longlong *)0x0)) {
    uVar12 = 0xe0000001;
  }
  else {
    iVar10 = *param_2;
    local_148 = *(longlong *)(param_2 + 2);
    local_150 = param_4;
    if (iVar10 == -1) {
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        uVar11 = FUN_18001db50();
        local_198 = (int *)CONCAT44(local_198._4_4_,0x15b);
        local_190 = param_3;
        FUN_180015b40(uVar11,4,
                      "[%s@%d] Invalid input handle, can not find any module from it, szName=%s",
                      "CUserModuleDelegate::GetInt");
      }
      uVar12 = 0xe0000006;
    }
    else {
      local_c8 = 0xf;
      local_d0 = 0;
      local_e0 = 0;
      if ((char)*param_3 == '\0') {
        lVar14 = 0;
      }
      else {
        lVar14 = -1;
        do {
          lVar14 = lVar14 + 1;
        } while (*(char *)((longlong)param_3 + lVar14) != '\0');
      }
      FUN_180006300(&local_e0,param_3,lVar14);
      cVar5 = FUN_18012d130();
      if (cVar5 == '\0') {
        uVar11 = FUN_18008eac0();
        FUN_1800fb3d0(uVar11,&local_128,iVar10,&local_e0);
        if (local_128 == (int *)0x0) {
          cVar5 = FUN_18001dbc0(0);
          if (cVar5 != '\0') {
            local_190 = (longlong *)FUN_18008f870(local_60,param_2);
            if (0xf < (ulonglong)local_190[3]) {
              local_190 = (longlong *)*local_190;
            }
            uVar11 = FUN_18001db50();
            local_198 = (int *)CONCAT44(local_198._4_4_,0x168);
            local_188 = param_3;
            FUN_180015b40(uVar11,0,"[%s@%d] Can not find any subscribe record, hInput=%s, szName=%s"
                          ,"CUserModuleDelegate::GetInt");
            if (0xf < local_48) {
              operator_delete(local_60[0]);
            }
          }
          uVar12 = 0xe000031b;
        }
        else {
          uVar12 = 0;
          local_158 = 0;
          iVar3 = *local_128;
          if (iVar3 == 1) {
            cVar5 = FUN_18012d410(0,local_128 + 1);
            if (cVar5 == '\0') {
              uVar12 = 0xe0000001;
              cVar5 = FUN_18001dbc0(1);
              if (cVar5 != '\0') {
                uVar11 = FUN_18001db50();
                local_190 = (longlong *)CONCAT44(local_190._4_4_,iVar10);
                local_198 = (int *)CONCAT44(local_198._4_4_,0x17d);
                local_188 = param_3;
                FUN_180015b40(uVar11,1,
                              "[%s@%d] Subscribe constant value, but not in correct integer format, moduleId=%d, szName=%s"
                              ,"CUserModuleDelegate::GetInt");
              }
            }
            else {
              iVar10 = atoi((char *)(local_128 + 1));
              *param_5 = iVar10;
              local_158 = 1;
            }
          }
          else {
            iVar9 = 0;
            if (iVar3 == 2) {
              uVar11 = FUN_18008e6f0();
              FUN_18010aa90(uVar11,&local_148,iVar10);
              if (local_148 == 0) {
                cVar5 = FUN_18001dbc0(4);
                if (cVar5 != '\0') {
                  uVar11 = FUN_18001db50();
                  local_190 = (longlong *)CONCAT44(local_190._4_4_,iVar10);
                  local_198 = (int *)CONCAT44(local_198._4_4_,0x186);
                  local_188 = param_3;
                  FUN_180015b40(uVar11,4,
                                "[%s@%d] Subscribe global value, but can not find the module, moduleId=%d, szName=%s"
                                ,"CUserModuleDelegate::GetInt");
                }
                uVar12 = 0xe0000302;
              }
              else {
                uVar7 = *(undefined4 *)(local_148 + 0x28);
                uVar11 = FUN_18008e6f0();
                FUN_180108f30(uVar11,&local_138,uVar7);
                if (local_138 == 0) {
                  cVar5 = FUN_18001dbc0(4);
                  if (cVar5 != '\0') {
                    uVar11 = FUN_18001db50();
                    local_190 = (longlong *)CONCAT44(local_190._4_4_,uVar7);
                    local_198 = (int *)CONCAT44(local_198._4_4_,399);
                    local_188 = param_3;
                    FUN_180015b40(uVar11,4,
                                  "[%s@%d] Subscribe global value, but can not find the procedure, procedureId=%d, szName=%s"
                                  ,"CUserModuleDelegate::GetInt");
                  }
                  uVar12 = 0xe0000316;
                }
                else {
                  _Str = (char *)FUN_18001ec90(local_138,&local_a0);
                  if (0xf < *(ulonglong *)(_Str + 0x18)) {
                    _Str = *(char **)_Str;
                  }
                  cVar5 = FUN_18012d410();
                  if (cVar5 == '\0') {
                    uVar12 = 0xe0000001;
                  }
                  else {
                    iVar9 = atoi(_Str);
                  }
                  if (0xf < local_88) {
                    operator_delete((void *)CONCAT71(uStack_9f,local_a0));
                  }
                  local_88 = 0xf;
                  local_90 = 0;
                  local_a0 = 0;
                  if ((int)uVar12 == 0) {
                    *param_5 = iVar9;
                    local_158 = 1;
                  }
                  else {
                    cVar5 = FUN_18001dbc0(1);
                    if (cVar5 != '\0') {
                      uVar11 = FUN_18001db50();
                      local_190 = (longlong *)CONCAT44(local_190._4_4_,iVar10);
                      local_198 = (int *)CONCAT44(local_198._4_4_,0x19d);
                      local_188 = param_3;
                      FUN_180015b40(uVar11,1,
                                    "[%s@%d] Subscribe global value, but not in correct integer format, moduleId=%d, szName=%s"
                                    ,"CUserModuleDelegate::GetInt");
                    }
                  }
                }
                plVar4 = local_130;
                if (local_130 != (longlong *)0x0) {
                  LOCK();
                  plVar1 = local_130 + 1;
                  *(int *)plVar1 = (int)*plVar1 + -1;
                  UNLOCK();
                  if ((int)*plVar1 == 0) {
                    (**(code **)*local_130)(local_130);
                    LOCK();
                    piVar2 = (int *)((longlong)plVar4 + 0xc);
                    *piVar2 = *piVar2 + -1;
                    UNLOCK();
                    if (*piVar2 == 0) {
                      (**(code **)(*local_130 + 8))();
                    }
                  }
                }
              }
              plVar4 = local_140;
              if (local_140 != (longlong *)0x0) {
                LOCK();
                plVar1 = local_140 + 1;
                *(int *)plVar1 = (int)*plVar1 + -1;
                UNLOCK();
                if ((int)*plVar1 == 0) {
                  (**(code **)*local_140)(local_140);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar4 + 0xc);
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  if (*piVar2 == 0) {
                    (**(code **)(*local_140 + 8))();
                  }
                }
              }
            }
            else if (iVar3 == 3) {
              iVar3 = local_128[0x23];
              piVar2 = local_128 + 0x24;
              local_e8 = 0xf;
              local_f0 = 0;
              local_100 = 0;
              if ((char)*piVar2 != '\0') {
                uVar12 = 0xffffffffffffffff;
                do {
                  uVar12 = uVar12 + 1;
                } while (*(char *)((longlong)piVar2 + uVar12) != '\0');
              }
              FUN_180006300(&local_100,piVar2,uVar12);
              uVar7 = FUN_180125150();
              iVar9 = local_128[1];
              local_154 = uVar7;
              cVar5 = FUN_1800bd0b0();
              if (cVar5 == '\0') {
                uVar11 = FUN_18008e7e0(local_148);
                local_190 = (longlong *)&local_158;
                local_198 = param_5;
                uVar6 = FUN_1800ca890(uVar11,iVar3,&local_100,uVar7);
              }
              else {
                local_110 = &DAT_1802b2208;
                FUN_1801e56b0(&DAT_1802b2208);
                uVar11 = FUN_18008ea30();
                local_190 = (longlong *)&local_158;
                local_198 = param_5;
                iVar8 = FUN_1800ca890(uVar11,iVar3,&local_100,uVar7);
                uVar6 = 0;
                if (iVar8 != 0) {
                  uVar11 = FUN_18008e7e0(local_148);
                  local_190 = (longlong *)&local_158;
                  local_198 = param_5;
                  uVar6 = FUN_1800ca890(uVar11,iVar3,&local_100,local_154);
                }
                FUN_1801e5770(&DAT_1802b2208);
              }
              uVar12 = (ulonglong)uVar6;
              if (uVar6 == 0) {
                if (iVar9 != 1) {
                  local_158 = 1;
                }
              }
              else if (uVar6 == 0xe0000314) {
                cVar5 = FUN_18001dbc0(1);
                if (cVar5 != '\0') {
                  local_160 = (undefined8 *)FUN_18008f870(&local_80,0xe0000314);
                  if (0xf < (ulonglong)local_160[3]) {
                    local_160 = (undefined8 *)*local_160;
                  }
                  puVar13 = &local_100;
                  if (0xf < local_e8) {
                    puVar13 = (undefined1 *)CONCAT71(uStack_ff,local_100);
                  }
                  uVar11 = FUN_18001db50();
                  local_168 = local_154;
                  local_180 = local_150;
                  local_190 = (longlong *)CONCAT44(local_190._4_4_,iVar10);
                  local_198 = (int *)CONCAT44(local_198._4_4_,0x1c3);
                  local_188 = param_3;
                  local_178 = iVar3;
                  local_170 = puVar13;
                  FUN_180015b40(uVar11,1,
                                "[%s@%d] Mapping to variable, source[%d, %s, %d] --> dst[%d, %s, %d] failed, error code=%s"
                                ,"CUserModuleDelegate::GetInt");
                  if (0xf < local_68) {
                    operator_delete((void *)CONCAT71(uStack_7f,local_80));
                  }
                  local_68 = 0xf;
                  local_70 = 0;
                  local_80 = 0;
                }
              }
              else {
                cVar5 = FUN_18001dbc0(4);
                if (cVar5 != '\0') {
                  local_160 = (undefined8 *)FUN_18008f870(&local_c0,uVar12);
                  if (0xf < (ulonglong)local_160[3]) {
                    local_160 = (undefined8 *)*local_160;
                  }
                  puVar13 = &local_100;
                  if (0xf < local_e8) {
                    puVar13 = (undefined1 *)CONCAT71(uStack_ff,local_100);
                  }
                  uVar11 = FUN_18001db50();
                  local_168 = local_154;
                  local_180 = local_150;
                  local_190 = (longlong *)CONCAT44(local_190._4_4_,iVar10);
                  local_198 = (int *)CONCAT44(local_198._4_4_,0x1c8);
                  local_188 = param_3;
                  local_178 = iVar3;
                  local_170 = puVar13;
                  FUN_180015b40(uVar11,4,
                                "[%s@%d] Mapping to variable, source[%d, %s, %d] --> dst[%d, %s, %d] failed, error code=%s"
                                ,"CUserModuleDelegate::GetInt");
                  if (0xf < local_a8) {
                    operator_delete((void *)CONCAT71(uStack_bf,local_c0));
                  }
                  local_a8 = 0xf;
                  local_b0 = 0;
                  local_c0 = 0;
                }
              }
              if (0xf < local_e8) {
                operator_delete((void *)CONCAT71(uStack_ff,local_100));
              }
            }
            else {
              cVar5 = FUN_18001dbc0(4);
              if (cVar5 != '\0') {
                uVar11 = FUN_18001db50();
                local_198 = (int *)CONCAT44(local_198._4_4_,0x1d0);
                local_190 = param_3;
                FUN_180015b40(uVar11,4,
                              "[%s@%d] Subscribe parameter error, can not find any match, szName=%s"
                              ,"CUserModuleDelegate::GetInt");
              }
              local_158 = 0;
              uVar12 = 0xe000031c;
            }
          }
          *(undefined4 *)local_118 = local_158;
        }
        plVar4 = local_120;
        if (local_120 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_120 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_120)(local_120);
            LOCK();
            piVar2 = (int *)((longlong)plVar4 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_120 + 8))();
            }
          }
        }
      }
      else {
        uVar11 = FUN_18008ea80();
        local_190 = param_6;
        local_198 = param_5;
        uVar6 = FUN_1800ca890(uVar11,iVar10,&local_e0,param_4);
        uVar12 = (ulonglong)uVar6;
      }
      if (0xf < local_c8) {
        operator_delete((void *)CONCAT71(uStack_df,local_e0));
      }
    }
  }
  return uVar12;
}

