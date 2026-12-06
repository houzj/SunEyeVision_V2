
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18012e5e0(undefined8 param_1,int *param_2,int param_3,longlong *param_4,int *param_5)

{
  longlong *plVar1;
  int *piVar2;
  ulonglong uVar3;
  int iVar4;
  char cVar5;
  int iVar6;
  int iVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  char *_Str;
  int *piVar10;
  longlong lVar11;
  longlong *plVar12;
  undefined4 uVar13;
  undefined1 auStack_1c8 [32];
  longlong *local_1a8;
  undefined8 local_1a0;
  longlong *local_198;
  int local_190;
  longlong local_188;
  int local_178;
  int local_174;
  int *local_170;
  longlong *local_168;
  int local_160;
  longlong local_158;
  longlong *local_150;
  undefined8 local_148;
  longlong *plStack_140;
  undefined8 local_138;
  longlong *plStack_130;
  longlong local_128;
  longlong *local_120;
  longlong local_118;
  longlong *local_110;
  undefined8 local_108;
  undefined8 local_100;
  undefined1 local_f8 [8];
  longlong *local_f0;
  longlong *local_e0;
  undefined1 local_d8 [8];
  longlong *local_d0;
  undefined1 local_c8 [8];
  longlong *local_c0;
  undefined1 local_b8 [8];
  longlong *local_b0;
  undefined *local_a8;
  undefined1 local_a0 [8];
  longlong *local_98;
  undefined *local_90;
  undefined8 local_88;
  undefined8 local_80;
  undefined8 local_70;
  ulonglong local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  undefined8 local_50;
  ulonglong local_48;
  ulonglong local_40;
  
  local_88 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_1c8;
  iVar7 = *param_2;
  uVar8 = *(undefined8 *)(param_2 + 2);
  local_178 = param_3;
  local_100 = uVar8;
  if (iVar7 == -1) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      if (0xf < (ulonglong)param_4[3]) {
        param_4 = (longlong *)*param_4;
      }
      uVar8 = FUN_18001db50();
      local_1a8 = (longlong *)CONCAT44(local_1a8._4_4_,0x1040);
      local_1a0 = param_4;
      FUN_180015b40(uVar8,4,
                    "[%s@%d] Invalid input handle, can not find any module from it, szName=%s",
                    "CUserModuleDelegate::PrepareGroupOutputSubscribe");
    }
    return -0x1ffffffa;
  }
  if ((DAT_1802b3cd8 & 1) == 0) {
    DAT_1802b3cd8 = DAT_1802b3cd8 | 1;
    FUN_1800fb080();
    atexit(FUN_180202fd0);
  }
  FUN_1800fb3d0(&DAT_1802b3ce0,&local_170,iVar7,param_4);
  piVar10 = local_170;
  if (local_170 == (int *)0x0) {
    cVar5 = FUN_18001dbc0(1);
    if (cVar5 != '\0') {
      if (0xf < (ulonglong)param_4[3]) {
        param_4 = (longlong *)*param_4;
      }
      uVar8 = FUN_18001db50();
      local_1a0 = (longlong *)CONCAT44(local_1a0._4_4_,iVar7);
      local_1a8 = (longlong *)CONCAT44(local_1a8._4_4_,0x1047);
      local_198 = param_4;
      FUN_180015b40(uVar8,1,"[%s@%d] Can not find any subscribe record, id=%d, szName=%s",
                    "CUserModuleDelegate::PrepareGroupOutputSubscribe");
    }
    iVar6 = -0x1ffffce5;
    goto LAB_18012f196;
  }
  uVar8 = FUN_18008e7e0(uVar8);
  uVar13 = FUN_1800cb190(uVar8,local_f8,iVar7);
  plVar12 = (longlong *)(param_5 + 2);
  local_1a8 = plVar12;
  iVar6 = FUN_18012e090(uVar13,param_3,param_4,local_f8);
  if (iVar6 == 0) {
    *param_5 = local_178;
    if (plVar12 != param_4) {
      FUN_180006470(plVar12,param_4,0,0xffffffffffffffff);
    }
    param_5[0x26] = *piVar10;
    local_68 = 0xf;
    lVar11 = 0;
    local_70 = 0;
    local_80._0_1_ = '\0';
    iVar6 = *piVar10;
    if (iVar6 < 1) {
LAB_18012f0fa:
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        if (0xf < (ulonglong)param_4[3]) {
          param_4 = (longlong *)*param_4;
        }
        uVar8 = FUN_18001db50();
        local_1a8 = (longlong *)CONCAT44(local_1a8._4_4_,0x110e);
        local_1a0 = param_4;
        FUN_180015b40(uVar8,4,"[%s@%d] Subscribe parameter error, can not find any match, szName=%s"
                      ,"CUserModuleDelegate::PrepareGroupOutputSubscribe");
      }
      iVar6 = -0x1ffffce4;
    }
    else if (iVar6 < 3) {
      if (iVar6 == 1) {
        piVar10 = piVar10 + 1;
        if ((char)*piVar10 != '\0') {
          lVar11 = -1;
          do {
            lVar11 = lVar11 + 1;
          } while (*(char *)((longlong)piVar10 + lVar11) != '\0');
        }
        FUN_180006300(&local_80,piVar10,lVar11);
LAB_18012ef2c:
        iVar6 = 0;
        if (local_178 == 1) {
          _Str = (char *)&local_80;
          if (0xf < local_68) {
            _Str = (char *)CONCAT71(local_80._1_7_,(char)local_80);
          }
          iVar7 = atoi(_Str);
          param_5[0x27] = iVar7;
        }
        else if (local_178 == 2) {
          local_174 = 0;
          puVar9 = &local_80;
          if (0xf < local_68) {
            puVar9 = (undefined8 *)CONCAT71(local_80._1_7_,(char)local_80);
          }
          iVar6 = FUN_18012d4a0(0,puVar9,&local_174);
          if (iVar6 == 0) {
            param_5[0x28] = local_174;
          }
          else {
            cVar5 = FUN_18001dbc0(4);
            if (cVar5 != '\0') {
              if (0xf < (ulonglong)param_4[3]) {
                param_4 = (longlong *)*param_4;
              }
              uVar8 = FUN_18001db50();
              local_1a8 = (longlong *)CONCAT44(local_1a8._4_4_,0x1086);
              local_198 = param_4;
LAB_18012f040:
              local_1a0 = (longlong *)CONCAT44(local_1a0._4_4_,iVar7);
              FUN_180015b40(uVar8,4,
                            "[%s@%d] Subscribe constant value, but not in correct float format, moduleId=%d, szName=%s"
                            ,"CUserModuleDelegate::PrepareGroupOutputSubscribe");
            }
          }
        }
        else if (local_178 == 7) {
          local_108 = 0;
          puVar9 = &local_80;
          if (0xf < local_68) {
            puVar9 = (undefined8 *)CONCAT71(local_80._1_7_,(char)local_80);
          }
          iVar6 = FUN_18012d570(0,puVar9,&local_108);
          if (iVar6 == 0) {
            *(undefined8 *)(param_5 + 0x2a) = local_108;
          }
          else {
            cVar5 = FUN_18001dbc0(4);
            if (cVar5 != '\0') {
              if (0xf < (ulonglong)param_4[3]) {
                param_4 = (longlong *)*param_4;
              }
              uVar8 = FUN_18001db50();
              local_1a8 = (longlong *)CONCAT44(local_1a8._4_4_,0x1093);
              local_198 = param_4;
              goto LAB_18012f040;
            }
          }
        }
        else if (local_178 == 3) {
          if (param_5 + 0x2c != (int *)&local_80) {
            FUN_18012fea0(param_5 + 0x2c,&local_80);
            uVar8 = *(undefined8 *)(param_5 + 0x30);
            *(undefined8 *)(param_5 + 0x30) = local_70;
            uVar3 = *(ulonglong *)(param_5 + 0x32);
            *(ulonglong *)(param_5 + 0x32) = local_68;
            local_70 = uVar8;
            local_68 = uVar3;
          }
        }
        else {
          cVar5 = FUN_18001dbc0(4);
          if (cVar5 != '\0') {
            if (0xf < (ulonglong)param_4[3]) {
              param_4 = (longlong *)*param_4;
            }
            uVar8 = FUN_18001db50();
            local_1a0 = (longlong *)CONCAT44(local_1a0._4_4_,iVar7);
            local_1a8 = (longlong *)CONCAT44(local_1a8._4_4_,0x109c);
            local_198 = param_4;
            FUN_180015b40(uVar8,4,
                          "[%s@%d] Subscribe constant value, but not in correct format, moduleId=%d, szName=%s"
                          ,"CUserModuleDelegate::PrepareGroupOutputSubscribe");
          }
        }
      }
      else {
        uVar8 = FUN_18008e6f0();
        FUN_18010aa90(uVar8,&local_158,iVar7);
        if (local_158 == 0) {
          cVar5 = FUN_18001dbc0(4);
          if (cVar5 != '\0') {
            if (0xf < (ulonglong)param_4[3]) {
              param_4 = (longlong *)*param_4;
            }
            uVar8 = FUN_18001db50();
            local_1a0 = (longlong *)CONCAT44(local_1a0._4_4_,iVar7);
            local_1a8 = (longlong *)CONCAT44(local_1a8._4_4_,0x1067);
            local_198 = param_4;
            FUN_180015b40(uVar8,4,
                          "[%s@%d] Subscribe global value, but can not find the module, moduleId=%d, szName=%s"
                          ,"CUserModuleDelegate::PrepareGroupOutputSubscribe");
          }
          iVar6 = -0x1ffffcfe;
        }
        else {
          uVar13 = *(undefined4 *)(local_158 + 0x28);
          uVar8 = FUN_18008e6f0();
          FUN_180108f30(uVar8,&local_128,uVar13);
          if (local_128 != 0) {
            puVar9 = (undefined8 *)FUN_18001ec90(local_128,&local_60);
            if (&local_80 != puVar9) {
              if (0xf < local_68) {
                operator_delete((void *)CONCAT71(local_80._1_7_,(char)local_80));
              }
              local_68 = 0xf;
              local_70 = 0;
              local_80._0_1_ = '\0';
              FUN_18001f540(&local_80,puVar9);
            }
            if (0xf < local_48) {
              operator_delete((void *)CONCAT71(uStack_5f,local_60));
            }
            plVar12 = local_120;
            local_48 = 0xf;
            local_50 = 0;
            local_60 = 0;
            if (local_120 != (longlong *)0x0) {
              LOCK();
              plVar1 = local_120 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*local_120)(local_120);
                LOCK();
                piVar10 = (int *)((longlong)plVar12 + 0xc);
                *piVar10 = *piVar10 + -1;
                UNLOCK();
                if (*piVar10 == 0) {
                  (**(code **)(*local_120 + 8))();
                }
              }
            }
            plVar12 = local_150;
            if (local_150 != (longlong *)0x0) {
              LOCK();
              plVar1 = local_150 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*local_150)(local_150);
                LOCK();
                piVar10 = (int *)((longlong)plVar12 + 0xc);
                *piVar10 = *piVar10 + -1;
                UNLOCK();
                if (*piVar10 == 0) {
                  (**(code **)(*local_150 + 8))();
                }
              }
            }
            goto LAB_18012ef2c;
          }
          cVar5 = FUN_18001dbc0(4);
          if (cVar5 != '\0') {
            if (0xf < (ulonglong)param_4[3]) {
              param_4 = (longlong *)*param_4;
            }
            uVar8 = FUN_18001db50();
            local_1a0 = (longlong *)CONCAT44(local_1a0._4_4_,uVar13);
            local_1a8 = (longlong *)CONCAT44(local_1a8._4_4_,0x1070);
            local_198 = param_4;
            FUN_180015b40(uVar8,4,
                          "[%s@%d] Subscribe global value, but can not find the procedure, procedureId=%d, szName=%s"
                          ,"CUserModuleDelegate::PrepareGroupOutputSubscribe");
          }
          plVar12 = local_120;
          iVar6 = -0x1ffffcea;
          if (local_120 != (longlong *)0x0) {
            LOCK();
            plVar1 = local_120 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*local_120)(local_120);
              LOCK();
              piVar10 = (int *)((longlong)plVar12 + 0xc);
              *piVar10 = *piVar10 + -1;
              UNLOCK();
              if (*piVar10 == 0) {
                (**(code **)(*local_120 + 8))();
              }
            }
          }
        }
        plVar12 = local_150;
        if (local_150 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_150 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_150)(local_150);
            LOCK();
            piVar10 = (int *)((longlong)plVar12 + 0xc);
            *piVar10 = *piVar10 + -1;
            iVar7 = *piVar10;
            UNLOCK();
            goto joined_r0x00018012eda3;
          }
        }
      }
    }
    else {
      if (iVar6 != 3) goto LAB_18012f0fa;
      iVar6 = piVar10[0x23];
      piVar2 = piVar10 + 0x24;
      if ((char)*piVar2 != '\0') {
        lVar11 = -1;
        do {
          lVar11 = lVar11 + 1;
        } while (*(char *)((longlong)piVar2 + lVar11) != '\0');
      }
      plVar12 = (longlong *)(param_5 + 0x34);
      local_160 = iVar6;
      FUN_180006300(plVar12,piVar2,lVar11);
      local_138 = 0;
      plStack_130 = (longlong *)0x0;
      cVar5 = FUN_180125450(0,iVar6);
      if (cVar5 == '\0') {
        uVar8 = FUN_18008e7e0(local_100);
        uVar8 = FUN_1800cb190(uVar8,local_c8,iVar6);
        uVar13 = FUN_18001d870(&local_138,uVar8);
        if (local_c0 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_c0 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          piVar10 = local_170;
          if ((int)*plVar1 == 0) {
            uVar13 = (**(code **)*local_c0)(local_c0);
            LOCK();
            piVar2 = (int *)((longlong)local_c0 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            piVar10 = local_170;
            if (*piVar2 == 0) {
              uVar13 = (**(code **)(*local_c0 + 8))(local_c0);
              piVar10 = local_170;
            }
          }
        }
      }
      else {
        local_a8 = &DAT_1802b2208;
        FUN_1801e56b0();
        uVar8 = FUN_18008ea30();
        uVar8 = FUN_1800cb190(uVar8,local_d8,iVar6);
        FUN_18001d870(&local_138,uVar8);
        if (local_d0 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_d0 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          piVar10 = local_170;
          if ((int)*plVar1 == 0) {
            (**(code **)*local_d0)(local_d0);
            LOCK();
            piVar2 = (int *)((longlong)local_d0 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            piVar10 = local_170;
            if (*piVar2 == 0) {
              (**(code **)(*local_d0 + 8))(local_d0);
              piVar10 = local_170;
            }
          }
        }
        uVar13 = FUN_1801e5770(&DAT_1802b2208);
      }
      local_1a8 = plVar12;
      iVar6 = FUN_18012e090(uVar13,local_178,plVar12,&local_138);
      if (iVar6 == 0) {
        uVar8 = FUN_18008e6f0();
        iVar4 = local_160;
        FUN_18010ab20(uVar8,&local_118,local_160);
        if (local_118 == 0) {
          cVar5 = FUN_18001dbc0(4);
          if (cVar5 != '\0') {
            uVar8 = FUN_18001db50();
            local_198 = (longlong *)CONCAT44(local_198._4_4_,iVar7);
            local_1a0 = (longlong *)CONCAT44(local_1a0._4_4_,iVar4);
            local_1a8 = (longlong *)CONCAT44(local_1a8._4_4_,0x10c5);
            FUN_180015b40(uVar8,4,"[%s@%d] Can not find sub module[%d], src module[%d]",
                          "CUserModuleDelegate::PrepareGroupOutputSubscribe");
          }
        }
        else {
          if (local_110 != (longlong *)0x0) {
            LOCK();
            *(int *)(local_110 + 1) = (int)local_110[1] + 1;
            UNLOCK();
            piVar10 = local_170;
          }
          plVar12 = *(longlong **)(param_5 + 0x5a);
          *(longlong **)(param_5 + 0x5a) = local_110;
          *(longlong *)(param_5 + 0x58) = local_118;
          local_e0 = plVar12;
          if (plVar12 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar12 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            piVar10 = local_170;
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar12)(plVar12);
              LOCK();
              piVar2 = (int *)((longlong)plVar12 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              piVar10 = local_170;
              if (*piVar2 == 0) {
                (**(code **)(*local_e0 + 8))();
                piVar10 = local_170;
              }
            }
          }
        }
        iVar7 = piVar10[1];
        param_5[0x5c] = iVar7;
        if ((iVar7 == 0) || (iVar7 == 1)) {
          param_5[0x5d] = 0;
        }
        else if (iVar7 == 2) {
          param_5[0x5d] = piVar10[2];
        }
        else if (iVar7 == 3) {
          iVar7 = piVar10[2];
          piVar10 = piVar10 + 3;
          if ((char)*piVar10 == '\0') {
            lVar11 = 0;
          }
          else {
            lVar11 = -1;
            do {
              lVar11 = lVar11 + 1;
            } while (*(char *)((longlong)piVar10 + lVar11) != '\0');
          }
          plVar12 = (longlong *)(param_5 + 0x5e);
          FUN_180006300(plVar12,piVar10,lVar11);
          local_148 = 0;
          plStack_140 = (longlong *)0x0;
          cVar5 = FUN_180125450(0,iVar7);
          if (cVar5 == '\0') {
            uVar8 = FUN_18008e7e0(local_100);
            uVar8 = FUN_1800cb190(uVar8,local_a0,iVar7);
            uVar13 = FUN_18001d870(&local_148,uVar8);
            if (local_98 != (longlong *)0x0) {
              LOCK();
              plVar1 = local_98 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                uVar13 = (**(code **)*local_98)(local_98);
                LOCK();
                piVar10 = (int *)((longlong)local_98 + 0xc);
                *piVar10 = *piVar10 + -1;
                UNLOCK();
                if (*piVar10 == 0) {
                  uVar13 = (**(code **)(*local_98 + 8))(local_98);
                }
              }
            }
          }
          else {
            local_90 = &DAT_1802b2208;
            FUN_1801e56b0(&DAT_1802b2208);
            uVar8 = FUN_18008ea30();
            uVar8 = FUN_1800cb190(uVar8,local_b8,iVar7);
            FUN_18001d870(&local_148,uVar8);
            if (local_b0 != (longlong *)0x0) {
              LOCK();
              plVar1 = local_b0 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*local_b0)(local_b0);
                LOCK();
                piVar10 = (int *)((longlong)local_b0 + 0xc);
                *piVar10 = *piVar10 + -1;
                UNLOCK();
                if (*piVar10 == 0) {
                  (**(code **)(*local_b0 + 8))(local_b0);
                }
              }
            }
            uVar13 = FUN_1801e5770(&DAT_1802b2208);
          }
          local_1a8 = plVar12;
          iVar6 = FUN_18012e090(uVar13,1,plVar12,&local_148);
          if ((iVar6 != 0) && (cVar5 = FUN_18001dbc0(4), cVar5 != '\0')) {
            if (0xf < *(ulonglong *)(param_5 + 100)) {
              plVar12 = (longlong *)*plVar12;
            }
            uVar8 = FUN_18001db50();
            local_1a0 = (longlong *)CONCAT44(local_1a0._4_4_,iVar7);
            local_1a8 = (longlong *)CONCAT44(local_1a8._4_4_,0x10fc);
            local_198 = plVar12;
            FUN_180015b40(uVar8,4,
                          "[%s@%d] Get index from variable[%d, %s] faild, can not find module",
                          "CUserModuleDelegate::PrepareGroupOutputSubscribe");
          }
          plVar12 = plStack_140;
          if (plStack_140 != (longlong *)0x0) {
            LOCK();
            plVar1 = plStack_140 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plStack_140)(plStack_140);
              LOCK();
              piVar10 = (int *)((longlong)plVar12 + 0xc);
              *piVar10 = *piVar10 + -1;
              UNLOCK();
              if (*piVar10 == 0) {
                (**(code **)(*plStack_140 + 8))();
              }
            }
          }
        }
        else {
          cVar5 = FUN_18001dbc0(4);
          if (cVar5 != '\0') {
            uVar8 = FUN_18001db50();
            local_1a8 = (longlong *)CONCAT44(local_1a8._4_4_,0x1104);
            FUN_180015b40(uVar8,4,"[%s@%d] Invalid index param, please have a check",
                          "CUserModuleDelegate::PrepareGroupOutputSubscribe");
          }
          iVar6 = -0x1ffffce5;
        }
        plVar12 = local_110;
        if (local_110 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_110 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_110)(local_110);
            LOCK();
            piVar10 = (int *)((longlong)plVar12 + 0xc);
            *piVar10 = *piVar10 + -1;
            UNLOCK();
            if (*piVar10 == 0) {
              (**(code **)(*local_110 + 8))();
            }
          }
        }
      }
      else {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          if (0xf < *(ulonglong *)(param_5 + 0x3a)) {
            plVar12 = (longlong *)*plVar12;
          }
          if (0xf < (ulonglong)param_4[3]) {
            param_4 = (longlong *)*param_4;
          }
          uVar8 = FUN_18001db50();
          local_190 = local_160;
          local_1a0 = (longlong *)CONCAT44(local_1a0._4_4_,iVar7);
          local_1a8 = (longlong *)CONCAT44(local_1a8._4_4_,0x10bd);
          local_198 = param_4;
          local_188 = (longlong)plVar12;
          FUN_180015b40(uVar8,4,
                        "[%s@%d] Mapping to variable, [%d, %s] --> front[%d, %s], can not find front module"
                        ,"CUserModuleDelegate::PrepareGroupOutputSubscribe");
        }
      }
      plVar12 = plStack_130;
      if (plStack_130 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_130 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_130)(plStack_130);
          LOCK();
          piVar10 = (int *)((longlong)plVar12 + 0xc);
          *piVar10 = *piVar10 + -1;
          iVar7 = *piVar10;
          UNLOCK();
          local_150 = plStack_130;
joined_r0x00018012eda3:
          if (iVar7 == 0) {
            (**(code **)(*local_150 + 8))();
          }
        }
      }
    }
    if (0xf < local_68) {
      operator_delete((void *)CONCAT71(local_80._1_7_,(char)local_80));
    }
    local_68 = 0xf;
    local_70 = 0;
    local_80._0_1_ = '\0';
  }
  else {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar8 = FUN_18001db50();
      local_1a0 = (longlong *)CONCAT44(local_1a0._4_4_,iVar7);
      local_1a8 = (longlong *)CONCAT44(local_1a8._4_4_,0x1050);
      FUN_180015b40(uVar8,4,"[%s@%d] Can not find module[%d] result ptr, name",
                    "CUserModuleDelegate::PrepareGroupOutputSubscribe");
    }
    iVar6 = -0x1ffffcfe;
  }
  plVar12 = local_f0;
  if (local_f0 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_f0 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_f0)(local_f0);
      LOCK();
      piVar10 = (int *)((longlong)plVar12 + 0xc);
      *piVar10 = *piVar10 + -1;
      UNLOCK();
      if (*piVar10 == 0) {
        (**(code **)(*local_f0 + 8))();
      }
    }
  }
LAB_18012f196:
  plVar12 = local_168;
  if (local_168 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_168 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_168)(local_168);
      LOCK();
      piVar10 = (int *)((longlong)plVar12 + 0xc);
      *piVar10 = *piVar10 + -1;
      UNLOCK();
      if (*piVar10 == 0) {
        (**(code **)(*local_168 + 8))();
      }
    }
  }
  return iVar6;
}

