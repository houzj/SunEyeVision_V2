
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int * FUN_1800bf5c0(longlong param_1,undefined8 param_2,int param_3,int *param_4,longlong *param_5)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  int *piVar4;
  longlong *plVar5;
  longlong lVar6;
  longlong *plVar7;
  char cVar8;
  int iVar9;
  longlong lVar10;
  undefined8 uVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  undefined8 **ppuVar14;
  undefined8 *puVar15;
  longlong *plVar16;
  int *piVar17;
  int *piVar18;
  int *piVar19;
  undefined4 in_XMM0_Da;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined4 extraout_XMM0_Da_02;
  undefined1 auStack_f8 [32];
  undefined4 local_d8;
  int local_d0;
  undefined8 *local_c8;
  undefined8 *local_c0;
  undefined8 *local_b8;
  undefined8 local_b0;
  undefined8 *local_a8;
  int *local_a0;
  undefined8 *local_98;
  undefined8 *local_90;
  undefined8 local_88;
  undefined **local_80;
  ulonglong local_78;
  undefined4 local_70;
  undefined4 local_6c;
  undefined8 local_68;
  undefined8 local_60;
  int *local_58;
  undefined4 local_50;
  ulonglong local_48;
  
  local_88 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  local_a0 = param_4;
  local_b0 = param_2;
  local_80 = framework::RunParamBindingConfig::vftable;
  piVar19 = (int *)0x0;
  local_78 = 0;
  local_68 = 0;
  local_60 = 0;
  local_58 = (int *)0x0;
  local_6c = 0;
  local_70 = 1;
  local_50 = 0;
  puVar1 = *(undefined8 **)(param_1 + 0x10);
  puVar2 = (undefined8 *)*puVar1;
  piVar17 = piVar19;
  piVar18 = piVar19;
  uVar11 = local_b0;
  do {
    local_b0 = uVar11;
    if (puVar2 == puVar1) {
      iVar9 = FUN_180005f50(&local_80);
      *local_a0 = iVar9;
      if (param_3 < iVar9) {
        piVar19 = (int *)0xe0000012;
      }
      else {
        cVar8 = FUN_1801a4930(&local_80,uVar11,param_3);
        if (cVar8 == '\0') {
          piVar19 = (int *)0xe0000018;
          cVar8 = FUN_18001dbc0(4);
          if (cVar8 != '\0') {
            uVar11 = FUN_18001db50();
            local_d8 = 0x212;
            FUN_180015b40(uVar11,4,"[%s@%d] SerializeToArray failed",
                          "CModuleParamBindingMgr::ExportBindingData");
          }
        }
      }
      local_80 = framework::RunParamBindingConfig::vftable;
      FUN_180006b00(&local_68);
      if ((((local_78 & 1) != 0) &&
          (plVar16 = (longlong *)(local_78 & 0xfffffffffffffffe), plVar16[1] == 0)) &&
         (plVar16 != (longlong *)0x0)) {
        if (*plVar16 != 0) {
          FUN_1801a50f0(plVar16);
        }
        operator_delete(plVar16);
      }
      return piVar19;
    }
    puVar3 = (undefined8 *)*param_5;
    puVar15 = puVar3;
    if (*(char *)((longlong)puVar3[1] + 0x19) == '\0') {
      puVar12 = (undefined8 *)puVar3[1];
      do {
        if (*(int *)((longlong)puVar12 + 0x1c) < *(int *)(puVar2 + 4)) {
          puVar13 = (undefined8 *)puVar12[2];
        }
        else {
          puVar13 = (undefined8 *)*puVar12;
          puVar15 = puVar12;
        }
        puVar12 = puVar13;
      } while (*(char *)((longlong)puVar13 + 0x19) == '\0');
    }
    if ((puVar15 == puVar3) || (*(int *)(puVar2 + 4) < *(int *)((longlong)puVar15 + 0x1c))) {
      local_b8 = puVar3;
      ppuVar14 = &local_b8;
    }
    else {
      local_90 = puVar15;
      ppuVar14 = &local_90;
    }
    if (*ppuVar14 == puVar3) {
      cVar8 = FUN_18001dbc0(4);
      in_XMM0_Da = extraout_XMM0_Da;
      if (cVar8 != '\0') {
        if ((DAT_1802b2218 & 1) == 0) {
          DAT_1802b2218 = DAT_1802b2218 | 1;
          _DAT_1802b2230 = 1;
          DAT_1802b2238 = 0;
          DAT_1802b2240 = 0;
          uRam00000001802b2248 = 0;
          DAT_1802b2250 = 0;
          uRam00000001802b2258 = 0;
          DAT_1802b2260 = 0;
          uRam00000001802b2268 = 0;
          _DAT_1802b2270 = 0;
          atexit(thunk_FUN_18001da80);
        }
        local_d0 = *(int *)(puVar2 + 4);
        local_d8 = 0x1db;
        in_XMM0_Da = FUN_180015b40(&DAT_1802b2230,4,
                                   "[%s@%d] Node[%d] is not in export operation list",
                                   "CModuleParamBindingMgr::ExportBindingData");
      }
LAB_1800bfa49:
      piVar18 = (int *)(local_60 & 0xffffffff);
      piVar17 = local_58;
    }
    else {
      plVar16 = *(longlong **)puVar2[5];
      if (plVar16 != (longlong *)puVar2[5]) {
        do {
          piVar4 = (int *)plVar16[9];
          if (*piVar4 == 3) {
            if (piVar4[1] == 3) {
              puVar3 = (undefined8 *)*param_5;
              puVar15 = puVar3;
              if (*(char *)((longlong)puVar3[1] + 0x19) == '\0') {
                puVar12 = (undefined8 *)puVar3[1];
                do {
                  if (*(int *)((longlong)puVar12 + 0x1c) < piVar4[2]) {
                    puVar13 = (undefined8 *)puVar12[2];
                  }
                  else {
                    puVar13 = (undefined8 *)*puVar12;
                    puVar15 = puVar12;
                  }
                  puVar12 = puVar13;
                } while (*(char *)((longlong)puVar13 + 0x19) == '\0');
              }
              if ((puVar15 == puVar3) || (piVar4[2] < *(int *)((longlong)puVar15 + 0x1c))) {
                local_a8 = puVar3;
                ppuVar14 = &local_a8;
              }
              else {
                local_98 = puVar15;
                ppuVar14 = &local_98;
              }
              if (*ppuVar14 != puVar3) goto LAB_1800bf804;
              cVar8 = FUN_18001dbc0(4);
              in_XMM0_Da = extraout_XMM0_Da_00;
              if (cVar8 != '\0') {
                uVar11 = FUN_18001db50();
                local_d0 = piVar4[2];
                local_d8 = 0x1eb;
                in_XMM0_Da = FUN_180015b40(uVar11,4,
                                           "[%s@%d] Module[%d] used in var index is not in export operation list"
                                           ,"CModuleParamBindingMgr::ExportBindingData");
              }
            }
            else {
LAB_1800bf804:
              puVar3 = (undefined8 *)*param_5;
              puVar15 = puVar3;
              if (*(char *)((longlong)puVar3[1] + 0x19) == '\0') {
                puVar12 = (undefined8 *)puVar3[1];
                do {
                  if (*(int *)((longlong)puVar12 + 0x1c) < piVar4[0x23]) {
                    puVar13 = (undefined8 *)puVar12[2];
                  }
                  else {
                    puVar13 = (undefined8 *)*puVar12;
                    puVar15 = puVar12;
                  }
                  puVar12 = puVar13;
                } while (*(char *)((longlong)puVar13 + 0x19) == '\0');
              }
              if ((puVar15 == puVar3) || (piVar4[0x23] < *(int *)((longlong)puVar15 + 0x1c))) {
                local_c0 = puVar3;
                ppuVar14 = &local_c0;
              }
              else {
                local_c8 = puVar15;
                ppuVar14 = &local_c8;
              }
              if (*ppuVar14 != puVar3) goto LAB_1800bf8aa;
              cVar8 = FUN_18001dbc0(4);
              in_XMM0_Da = extraout_XMM0_Da_01;
              if (cVar8 != '\0') {
                uVar11 = FUN_18001db50();
                local_d0 = piVar4[0x23];
                local_d8 = 0x1f0;
                in_XMM0_Da = FUN_180015b40(uVar11,4,
                                           "[%s@%d] Module[%d] used in var value is not in export operation list"
                                           ,"CModuleParamBindingMgr::ExportBindingData");
              }
            }
          }
          else {
LAB_1800bf8aa:
            if (piVar17 == (int *)0x0) {
LAB_1800bf8cd:
              in_XMM0_Da = FUN_1801a3ee0(&local_68,local_60._4_4_ + 1);
              piVar17 = local_58;
LAB_1800bf8df:
              *piVar17 = *piVar17 + 1;
              lVar10 = FUN_180006e50(in_XMM0_Da,local_68);
              *(longlong *)(local_58 + (longlong)(int)local_60 * 2 + 2) = lVar10;
              local_60 = CONCAT44(local_60._4_4_,(int)local_60 + 1);
            }
            else {
              iVar9 = (int)piVar18;
              if (*piVar17 <= iVar9) {
                if (*piVar17 == local_60._4_4_) goto LAB_1800bf8cd;
                goto LAB_1800bf8df;
              }
              lVar10 = *(longlong *)(piVar17 + (longlong)iVar9 * 2 + 2);
              local_60 = CONCAT44(local_60._4_4_,iVar9 + 1);
            }
            if (lVar10 == 0) {
              cVar8 = FUN_18001dbc0(4);
              in_XMM0_Da = extraout_XMM0_Da_02;
              if (cVar8 != '\0') {
                if ((DAT_1802b2218 & 1) == 0) {
                  DAT_1802b2218 = DAT_1802b2218 | 1;
                  _DAT_1802b2230 = 1;
                  DAT_1802b2238 = 0;
                  DAT_1802b2240 = 0;
                  uRam00000001802b2248 = 0;
                  DAT_1802b2250 = 0;
                  uRam00000001802b2258 = 0;
                  DAT_1802b2260 = 0;
                  uRam00000001802b2268 = 0;
                  _DAT_1802b2270 = 0;
                  atexit(thunk_FUN_18001da80);
                }
                local_d8 = 0x1f8;
                in_XMM0_Da = FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] Data error, null pointer",
                                           "CModuleParamBindingMgr::ExportBindingData");
              }
            }
            else {
              *(undefined4 *)(lVar10 + 0x20) = *(undefined4 *)(puVar2 + 4);
              *(uint *)(lVar10 + 0x10) = *(uint *)(lVar10 + 0x10) | 3;
              plVar5 = *(longlong **)(lVar10 + 0x18);
              if (plVar5 == DAT_1802b15e8) {
                FUN_180001ac0(lVar10 + 0x18);
              }
              else if (plVar5 != plVar16 + 4) {
                FUN_180006470(plVar5,plVar16 + 4,0,0xffffffffffffffff);
              }
              lVar6 = plVar16[8];
              *(uint *)(lVar10 + 0x10) = *(uint *)(lVar10 + 0x10) | 4;
              *(int *)(lVar10 + 0x24) = (int)lVar6;
              in_XMM0_Da = FUN_1800bd1c0(lVar10,plVar16[9]);
            }
          }
          if (*(char *)((longlong)plVar16 + 0x19) == '\0') {
            plVar5 = (longlong *)plVar16[2];
            if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
              cVar8 = *(char *)(*plVar5 + 0x19);
              plVar16 = plVar5;
              plVar5 = (longlong *)*plVar5;
              while (cVar8 == '\0') {
                cVar8 = *(char *)(*plVar5 + 0x19);
                plVar16 = plVar5;
                plVar5 = (longlong *)*plVar5;
              }
            }
            else {
              cVar8 = *(char *)(plVar16[1] + 0x19);
              plVar7 = (longlong *)plVar16[1];
              plVar5 = plVar16;
              while ((plVar16 = plVar7, cVar8 == '\0' && (plVar5 == (longlong *)plVar16[2]))) {
                cVar8 = *(char *)(plVar16[1] + 0x19);
                plVar7 = (longlong *)plVar16[1];
                plVar5 = plVar16;
              }
            }
          }
          if (plVar16 == (longlong *)puVar2[5]) goto LAB_1800bfa49;
          piVar18 = (int *)(local_60 & 0xffffffff);
          piVar17 = local_58;
        } while( true );
      }
    }
    uVar11 = local_b0;
    if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
      puVar3 = (undefined8 *)puVar2[2];
      if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
        cVar8 = *(char *)((longlong)*puVar3 + 0x19);
        puVar2 = puVar3;
        puVar3 = (undefined8 *)*puVar3;
        while (cVar8 == '\0') {
          cVar8 = *(char *)((longlong)*puVar3 + 0x19);
          puVar2 = puVar3;
          puVar3 = (undefined8 *)*puVar3;
        }
      }
      else {
        cVar8 = *(char *)((longlong)puVar2[1] + 0x19);
        puVar15 = (undefined8 *)puVar2[1];
        puVar3 = puVar2;
        while ((puVar2 = puVar15, cVar8 == '\0' && (puVar3 == (undefined8 *)puVar2[2]))) {
          cVar8 = *(char *)((longlong)puVar2[1] + 0x19);
          puVar15 = (undefined8 *)puVar2[1];
          puVar3 = puVar2;
        }
      }
    }
  } while( true );
}

