
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180125510(undefined8 param_1,int *param_2,longlong param_3,int *param_4)

{
  longlong *plVar1;
  ulonglong *puVar2;
  longlong *plVar3;
  ulonglong *puVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  longlong lVar8;
  undefined8 uVar9;
  undefined2 *puVar10;
  ulonglong *puVar11;
  int iVar12;
  int *piVar13;
  ulonglong *puVar14;
  undefined1 auStack_198 [32];
  ulonglong *local_178;
  longlong local_170;
  int *local_168;
  int *local_160;
  longlong local_158;
  longlong *local_150;
  ulonglong *local_148;
  ulonglong *puStack_140;
  undefined8 local_138;
  undefined8 local_130;
  undefined1 local_128 [32];
  undefined2 local_108;
  undefined6 uStack_106;
  undefined8 local_f8;
  ulonglong local_f0;
  undefined2 local_e8;
  undefined6 uStack_e6;
  undefined8 local_d8;
  ulonglong local_d0;
  undefined2 local_c8;
  undefined6 uStack_c6;
  undefined8 local_b8;
  ulonglong local_b0;
  undefined2 local_a8;
  undefined6 uStack_a6;
  undefined8 local_98;
  ulonglong local_90;
  undefined2 local_88;
  undefined6 uStack_86;
  undefined8 local_78;
  ulonglong local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_130 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_198;
  if (((param_2 == (int *)0x0) || (param_3 == 0)) || (param_4 == (int *)0x0)) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18001db50();
      local_178 = (ulonglong *)CONCAT44(local_178._4_4_,0x8c0);
      FUN_180015b40(uVar7,4,"[%s@%d] Param value is null",
                    "CUserModuleDelegate::GetDefaultAlgConfigFromXmlFile");
    }
    iVar6 = -0x1fffffff;
  }
  else {
    FUN_18008e770();
    iVar6 = *param_2;
    if (iVar6 == -1) {
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18001db50();
        local_178 = (ulonglong *)CONCAT44(local_178._4_4_,0x8c7);
        FUN_180015b40(uVar7,4,"[%s@%d] Invalid module handle, can not find any module from it",
                      "CUserModuleDelegate::GetDefaultAlgConfigFromXmlFile");
      }
      iVar6 = -0x1ffffffa;
    }
    else {
      uVar7 = FUN_18008e6f0();
      FUN_18010aa90(uVar7,&local_158,iVar6);
      if (local_158 == 0) {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          uVar7 = FUN_18001db50();
          local_170 = CONCAT44(local_170._4_4_,iVar6);
          local_178 = (ulonglong *)CONCAT44(local_178._4_4_,0x8ce);
          FUN_180015b40(uVar7,4,"[%s@%d] Can not find any module from the module Id %d",
                        "CUserModuleDelegate::GetDefaultAlgConfigFromXmlFile");
        }
        plVar3 = local_150;
        if (local_150 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_150 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_150)(local_150);
            LOCK();
            piVar13 = (int *)((longlong)plVar3 + 0xc);
            *piVar13 = *piVar13 + -1;
            UNLOCK();
            if (*piVar13 == 0) {
              (**(code **)(*local_150 + 8))();
            }
          }
        }
        iVar6 = -0x1ffffcfe;
      }
      else {
        FUN_1800daac0(&local_e8,param_3,DAT_1802a66c4 == 1);
        local_f0 = 7;
        iVar12 = 0;
        local_f8 = 0;
        local_108 = 0;
        FUN_18003f2e0(&local_108,&DAT_18021eee0,0);
        lVar8 = FUN_18012fdb0(&local_e8,0x5c);
        if ((lVar8 == -1) && (lVar8 = FUN_18012fdb0(&local_e8,0x2f), lVar8 == -1)) {
          uVar7 = FUN_18001ec50(local_158,local_128);
          uVar7 = FUN_1800daaf0(local_68,uVar7,DAT_1802a66c4 == 1);
          uVar9 = FUN_18008ee00();
          uVar7 = FUN_1800c4210(uVar9,&local_c8,uVar7);
          uVar7 = FUN_18003e9c0(&local_88,uVar7,&DAT_18021dc58);
          puVar10 = (undefined2 *)FUN_1800ab5d0(&local_a8,uVar7,&local_e8);
          if (&local_108 != puVar10) {
            if (7 < local_f0) {
              operator_delete((void *)CONCAT62(uStack_106,local_108));
            }
            local_f0 = 7;
            local_f8 = 0;
            local_108 = 0;
            FUN_18003ee10(&local_108);
          }
          if (7 < local_90) {
            operator_delete((void *)CONCAT62(uStack_a6,local_a8));
          }
          local_90 = 7;
          local_98 = 0;
          local_a8 = 0;
          if (7 < local_70) {
            operator_delete((void *)CONCAT62(uStack_86,local_88));
          }
          local_70 = 7;
          local_78 = 0;
          local_88 = 0;
          if (7 < local_b0) {
            operator_delete((void *)CONCAT62(uStack_c6,local_c8));
          }
          local_b0 = 7;
          local_b8 = 0;
          local_c8 = 0;
          if (7 < local_50) {
            operator_delete(local_68[0]);
          }
        }
        else {
          FUN_18003efa0(&local_108,&local_e8,0,0xffffffffffffffff);
        }
        memset(param_4,0,0x58484);
        local_148 = (ulonglong *)0x0;
        puStack_140 = (ulonglong *)0x0;
        local_138 = 0;
        iVar6 = FUN_1800e6040(0,&local_108,&local_148);
        puVar4 = puStack_140;
        puVar14 = local_148;
        if (iVar6 == 0) {
          cVar5 = FUN_18001dbc0(0);
          puVar4 = puStack_140;
          puVar14 = local_148;
          if (cVar5 != '\0') {
            lVar8 = (longlong)puStack_140 - (longlong)local_148;
            uVar7 = FUN_18001db50();
            local_178 = (ulonglong *)CONCAT44(local_178._4_4_,0x8e9);
            local_170 = lVar8 >> 6;
            FUN_180015b40(uVar7,0,"[%s@%d] Totally %d parameters, detail:",
                          "CUserModuleDelegate::GetDefaultAlgConfigFromXmlFile");
          }
          if (puVar14 != puVar4) {
            puVar11 = puVar14 + 4;
            do {
              if (0xff < iVar12) {
                cVar5 = FUN_18001dbc0(4);
                puVar14 = local_148;
                if (cVar5 != '\0') {
                  uVar7 = FUN_18001db50();
                  local_178 = (ulonglong *)CONCAT44(local_178._4_4_,0x8f1);
                  FUN_180015b40(uVar7,4,"[%s@%d] Index out of boundary",
                                "CUserModuleDelegate::GetDefaultAlgConfigFromXmlFile");
                  puVar14 = local_148;
                }
                break;
              }
              piVar13 = param_4 + (longlong)iVar12 * 0x161 + 1;
              if (puVar11[-1] < 0x10) {
                local_178 = puVar11 + -4;
              }
              else {
                local_178 = (ulonglong *)puVar11[-4];
              }
              _snprintf_s((char *)piVar13,0x104,0xffffffffffffffff,"%s");
              local_178 = puVar11;
              if (0xf < puVar11[3]) {
                local_178 = (ulonglong *)*puVar11;
              }
              _snprintf_s((char *)(piVar13 + 0x41),0x400,0xffffffffffffffff,"%s");
              *param_4 = *param_4 + 1;
              iVar12 = iVar12 + 1;
              cVar5 = FUN_18001dbc0(0);
              if (cVar5 != '\0') {
                uVar7 = FUN_18001db50();
                local_170 = CONCAT44(local_170._4_4_,iVar12);
                local_178 = (ulonglong *)CONCAT44(local_178._4_4_,0x8fc);
                local_168 = piVar13;
                local_160 = piVar13 + 0x41;
                FUN_180015b40(uVar7,0,"[%s@%d] [%d]: %s --> %s",
                              "CUserModuleDelegate::GetDefaultAlgConfigFromXmlFile");
              }
              puVar2 = puVar11 + 4;
              puVar11 = puVar11 + 8;
              puVar14 = local_148;
            } while (puVar2 != puVar4);
          }
          if (puVar14 != (ulonglong *)0x0) {
            if (puVar14 != puVar4) {
              puVar11 = puVar14 + 7;
              do {
                if (0xf < *puVar11) {
                  operator_delete((void *)puVar11[-3]);
                }
                *puVar11 = 0xf;
                puVar11[-1] = 0;
                *(undefined1 *)(puVar11 + -3) = 0;
                if (0xf < puVar11[-4]) {
                  operator_delete((void *)puVar11[-7]);
                }
                puVar11[-4] = 0xf;
                puVar11[-5] = 0;
                *(undefined1 *)(puVar11 + -7) = 0;
                puVar2 = puVar11 + 1;
                puVar11 = puVar11 + 8;
              } while (puVar2 != puVar4);
            }
            operator_delete(puVar14);
          }
          if (7 < local_f0) {
            operator_delete((void *)CONCAT62(uStack_106,local_108));
          }
          local_f0 = 7;
          local_f8 = 0;
          local_108 = 0;
          if (7 < local_d0) {
            operator_delete((void *)CONCAT62(uStack_e6,local_e8));
          }
          plVar3 = local_150;
          local_d0 = 7;
          local_d8 = 0;
          local_e8 = 0;
          if (local_150 != (longlong *)0x0) {
            LOCK();
            plVar1 = local_150 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*local_150)(local_150);
              LOCK();
              piVar13 = (int *)((longlong)plVar3 + 0xc);
              *piVar13 = *piVar13 + -1;
              UNLOCK();
              if (*piVar13 == 0) {
                (**(code **)(*local_150 + 8))();
              }
            }
          }
          iVar6 = 0;
        }
        else {
          if (local_148 != (ulonglong *)0x0) {
            if (local_148 != puStack_140) {
              puVar11 = local_148 + 7;
              do {
                if (0xf < *puVar11) {
                  operator_delete((void *)puVar11[-3]);
                }
                *puVar11 = 0xf;
                puVar11[-1] = 0;
                *(undefined1 *)(puVar11 + -3) = 0;
                if (0xf < puVar11[-4]) {
                  operator_delete((void *)puVar11[-7]);
                }
                puVar11[-4] = 0xf;
                puVar11[-5] = 0;
                *(undefined1 *)(puVar11 + -7) = 0;
                puVar2 = puVar11 + 1;
                puVar11 = puVar11 + 8;
              } while (puVar2 != puVar4);
            }
            operator_delete(puVar14);
          }
          if (7 < local_f0) {
            operator_delete((void *)CONCAT62(uStack_106,local_108));
          }
          local_f0 = 7;
          local_f8 = 0;
          local_108 = 0;
          if (7 < local_d0) {
            operator_delete((void *)CONCAT62(uStack_e6,local_e8));
          }
          plVar3 = local_150;
          local_d0 = 7;
          local_d8 = 0;
          local_e8 = 0;
          if (local_150 != (longlong *)0x0) {
            LOCK();
            plVar1 = local_150 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*local_150)(local_150);
              LOCK();
              piVar13 = (int *)((longlong)plVar3 + 0xc);
              *piVar13 = *piVar13 + -1;
              UNLOCK();
              if (*piVar13 == 0) {
                (**(code **)(*local_150 + 8))();
              }
            }
          }
        }
      }
    }
  }
  return iVar6;
}

