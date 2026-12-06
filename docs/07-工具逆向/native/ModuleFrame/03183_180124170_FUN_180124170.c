
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180124170(undefined8 param_1,int *param_2,int *param_3)

{
  longlong *plVar1;
  int iVar2;
  undefined4 uVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  longlong lVar8;
  undefined8 uVar9;
  int *piVar10;
  undefined1 uVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  undefined1 auStack_c8 [32];
  undefined4 local_a8;
  int local_a0;
  undefined8 *local_98;
  undefined8 *local_88;
  undefined8 local_80;
  longlong local_78;
  longlong *local_70;
  undefined8 local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_68 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  lVar8 = FUN_18008ec00();
  if (*(char *)(lVar8 + 1) == '\0') {
    cVar6 = FUN_18001dbc0(1);
    if (cVar6 != '\0') {
      uVar9 = FUN_18001db50();
      local_a8 = 0x736;
      FUN_180015b40(uVar9,1,"[%s@%d] Branch is disabled by running control, just return ok",
                    "CUserModuleDelegate::SetNextModuleList");
    }
    iVar7 = 0;
  }
  else if ((param_2 == (int *)0x0) || (param_3 == (int *)0x0)) {
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      uVar9 = FUN_18001db50();
      local_a8 = 0x73c;
      FUN_180015b40(uVar9,4,"[%s@%d] Param value is null","CUserModuleDelegate::SetNextModuleList");
    }
    iVar7 = -0x1fffffff;
  }
  else {
    FUN_18008e770();
    iVar2 = *param_2;
    if (iVar2 == -1) {
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 != '\0') {
        uVar9 = FUN_18001db50();
        local_a8 = 0x743;
        FUN_180015b40(uVar9,4,"[%s@%d] Invalid module handle, can not find any module from it",
                      "CUserModuleDelegate::SetNextModuleList");
      }
      iVar7 = -0x1ffffffa;
    }
    else {
      uVar9 = FUN_18008e6f0();
      FUN_18010aa90(uVar9,&local_78,iVar2);
      if (local_78 == 0) {
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 != '\0') {
          uVar9 = FUN_18001db50();
          local_a8 = 0x74a;
          local_a0 = iVar2;
          FUN_180015b40(uVar9,4,"[%s@%d] Can not find any module from the module Id %d",
                        "CUserModuleDelegate::SetNextModuleList");
        }
        iVar7 = -0x1ffffcfe;
      }
      else {
        cVar6 = FUN_18001dbc0();
        if (cVar6 != '\0') {
          local_98 = (undefined8 *)FUN_180107310(local_60,param_3);
          if (0xf < (ulonglong)local_98[3]) {
            local_98 = (undefined8 *)*local_98;
          }
          uVar9 = FUN_18001db50();
          local_a8 = 0x74e;
          local_a0 = iVar2;
          FUN_180015b40(uVar9,1,"[%s@%d] [Module %d] %s","CUserModuleDelegate::SetNextModuleList");
          if (0xf < local_48) {
            operator_delete(local_60[0]);
          }
        }
        local_80 = 0;
        local_88 = (undefined8 *)FUN_18001f150();
        FUN_18008e6b0();
        iVar7 = FUN_180046b90();
        puVar13 = local_88;
        if (iVar7 == 0) {
          for (puVar12 = (undefined8 *)*local_88; puVar12 != puVar13;
              puVar12 = (undefined8 *)*puVar12) {
            uVar11 = 1;
            iVar7 = 0;
            if (0 < *param_3) {
              piVar10 = param_3 + 1;
              do {
                if (*(int *)(puVar12[2] + 0x2c) == *piVar10) {
                  uVar11 = 0;
                  goto LAB_18012441a;
                }
                iVar7 = iVar7 + 1;
                piVar10 = piVar10 + 0x91;
              } while (iVar7 < *param_3);
            }
            cVar6 = FUN_18001dbc0(1);
            if (cVar6 != '\0') {
              uVar3 = *(undefined4 *)(puVar12[2] + 0x2c);
              iVar7 = *(int *)(local_78 + 0x2c);
              uVar9 = FUN_18001db50();
              local_98 = (undefined8 *)CONCAT44(local_98._4_4_,uVar3);
              local_a8 = 0x765;
              local_a0 = iVar7;
              FUN_180015b40(uVar9,1,"[%s@%d] ##[module %d] add branch ignore flag to ##[module %d]",
                            "CUserModuleDelegate::SetNextModuleList");
            }
            FUN_18001e400(puVar12[2],4);
            *(int *)(puVar12[2] + 0xe8) = iVar2;
LAB_18012441a:
            uVar3 = *(undefined4 *)(puVar12[2] + 0x2c);
            if ((DAT_1802b2888 & 1) == 0) {
              DAT_1802b2888 = DAT_1802b2888 | 1;
              FUN_180108350();
              atexit(thunk_FUN_180108610);
            }
            cVar6 = FUN_1801124c0(&DAT_1802b2890,iVar2,uVar3);
            if (cVar6 == '\0') {
              cVar6 = FUN_18001dbc0();
              if (cVar6 != '\0') {
                uVar3 = *(undefined4 *)(puVar12[2] + 0x2c);
                iVar7 = *(int *)(local_78 + 0x2c);
                uVar9 = FUN_18001db50();
                local_98 = (undefined8 *)CONCAT44(local_98._4_4_,uVar3);
                local_a8 = 0x770;
                local_a0 = iVar7;
                FUN_180015b40(uVar9,1,
                              "[%s@%d] Connection between ##[module %d] and ##[module %d)] is verbose"
                              ,"CUserModuleDelegate::SetNextModuleList");
              }
            }
            else {
              *(undefined1 *)(puVar12[2] + 0x81) = uVar11;
            }
          }
          iVar7 = 0;
        }
        puVar12 = (undefined8 *)*puVar13;
        *puVar13 = puVar13;
        puVar13[1] = puVar13;
        if (puVar12 != puVar13) {
          do {
            puVar4 = (undefined8 *)*puVar12;
            plVar5 = (longlong *)puVar12[3];
            if (plVar5 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar5 + 1;
              lVar8 = *plVar1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              puVar13 = local_88;
              if ((int)lVar8 == 1) {
                (**(code **)*plVar5)(plVar5);
                LOCK();
                piVar10 = (int *)((longlong)plVar5 + 0xc);
                iVar2 = *piVar10;
                *piVar10 = *piVar10 + -1;
                UNLOCK();
                puVar13 = local_88;
                if (iVar2 == 1) {
                  (**(code **)(*plVar5 + 8))(plVar5);
                  puVar13 = local_88;
                }
              }
            }
            operator_delete(puVar12);
            puVar12 = puVar4;
          } while (puVar4 != puVar13);
        }
        operator_delete(puVar13);
      }
      plVar5 = local_70;
      if (local_70 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_70 + 1;
        lVar8 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar8 == 1) {
          (**(code **)*local_70)(local_70);
          LOCK();
          piVar10 = (int *)((longlong)plVar5 + 0xc);
          iVar2 = *piVar10;
          *piVar10 = *piVar10 + -1;
          UNLOCK();
          if (iVar2 == 1) {
            (**(code **)(*local_70 + 8))();
          }
        }
      }
    }
  }
  return iVar7;
}

