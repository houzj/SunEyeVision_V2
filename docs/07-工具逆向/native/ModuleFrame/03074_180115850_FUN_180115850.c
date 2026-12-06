
undefined8
FUN_180115850(longlong param_1,ulonglong param_2,longlong *param_3,longlong *param_4,
             longlong *param_5)

{
  int *piVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong *plVar6;
  char cVar7;
  undefined8 uVar8;
  longlong lVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  longlong *plVar12;
  undefined8 **ppuVar13;
  int iVar14;
  undefined1 local_98 [8];
  longlong *local_90;
  undefined1 local_88 [8];
  longlong *local_80;
  undefined1 local_78 [8];
  longlong *local_70;
  undefined8 *local_68;
  undefined8 *local_60;
  undefined8 *local_58;
  undefined8 *local_50;
  undefined8 *local_48;
  undefined8 *local_40;
  undefined8 local_38;
  
  local_38 = 0xfffffffffffffffe;
  cVar7 = FUN_180108eb0();
  if (cVar7 == '\0') {
    uVar8 = 0xe0000316;
  }
  else {
    FUN_18001ee90(param_3);
    FUN_18001ee90(param_4);
    puVar2 = *(undefined8 **)(param_1 + 0x10);
    iVar14 = (int)param_2;
    cVar7 = *(char *)((longlong)puVar2[1] + 0x19);
    puVar3 = puVar2;
    puVar11 = (undefined8 *)puVar2[1];
    while (cVar7 == '\0') {
      if (*(int *)(puVar11 + 4) < iVar14) {
        puVar10 = (undefined8 *)puVar11[2];
        puVar11 = puVar3;
      }
      else {
        puVar10 = (undefined8 *)*puVar11;
      }
      puVar3 = puVar11;
      puVar11 = puVar10;
      cVar7 = *(char *)((longlong)puVar10 + 0x19);
    }
    if ((puVar3 == puVar2) || (iVar14 < *(int *)(puVar3 + 4))) {
      local_50 = puVar2;
      ppuVar13 = &local_50;
    }
    else {
      local_60 = puVar3;
      ppuVar13 = &local_60;
    }
    puVar3 = *ppuVar13;
    if (puVar3 == puVar2) {
LAB_180115a08:
      cVar7 = FUN_18001dbc0(1);
      if (cVar7 != '\0') {
        uVar8 = FUN_18001db50();
        FUN_180015b40(uVar8,1,"[%s@%d] Procedure does not have any module, id=%d",
                      "CTopoDataMgr::GetAllModuleByProcedureId",0xa47,iVar14);
      }
    }
    else {
      plVar12 = *(longlong **)puVar3[5];
      if (plVar12 != (longlong *)puVar3[5]) {
        do {
          FUN_18010aa90(param_1,local_98,*(undefined4 *)((longlong)plVar12 + 0x1c));
          lVar4 = *param_3;
          lVar9 = FUN_18001f260();
          plVar5 = local_90;
          if (param_3[1] == 0x7fffffffffffffe) {
            std::_Xlength_error("list<T> too long");
            goto LAB_180115a08;
          }
          param_3[1] = param_3[1] + 1;
          *(longlong *)(lVar4 + 8) = lVar9;
          **(longlong **)(lVar9 + 8) = lVar9;
          if (local_90 != (longlong *)0x0) {
            LOCK();
            plVar6 = local_90 + 1;
            *(int *)plVar6 = (int)*plVar6 + -1;
            UNLOCK();
            if ((int)*plVar6 == 0) {
              (**(code **)*local_90)(local_90);
              LOCK();
              piVar1 = (int *)((longlong)plVar5 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*local_90 + 8))();
              }
            }
          }
          if (*(char *)((longlong)plVar12 + 0x19) == '\0') {
            plVar5 = (longlong *)plVar12[2];
            if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
              cVar7 = *(char *)(*plVar5 + 0x19);
              plVar12 = plVar5;
              plVar5 = (longlong *)*plVar5;
              while (cVar7 == '\0') {
                cVar7 = *(char *)(*plVar5 + 0x19);
                plVar12 = plVar5;
                plVar5 = (longlong *)*plVar5;
              }
            }
            else {
              cVar7 = *(char *)(plVar12[1] + 0x19);
              plVar6 = (longlong *)plVar12[1];
              plVar5 = plVar12;
              while ((plVar12 = plVar6, cVar7 == '\0' && (plVar5 == (longlong *)plVar12[2]))) {
                cVar7 = *(char *)(plVar12[1] + 0x19);
                plVar6 = (longlong *)plVar12[1];
                plVar5 = plVar12;
              }
            }
          }
        } while (plVar12 != (longlong *)puVar3[5]);
      }
    }
    puVar2 = *(undefined8 **)(param_1 + 0x20);
    cVar7 = *(char *)((longlong)puVar2[1] + 0x19);
    puVar3 = puVar2;
    puVar11 = (undefined8 *)puVar2[1];
    while (cVar7 == '\0') {
      if (*(int *)(puVar11 + 4) < iVar14) {
        puVar10 = (undefined8 *)puVar11[2];
        puVar11 = puVar3;
      }
      else {
        puVar10 = (undefined8 *)*puVar11;
      }
      puVar3 = puVar11;
      puVar11 = puVar10;
      cVar7 = *(char *)((longlong)puVar10 + 0x19);
    }
    if ((puVar3 == puVar2) || (iVar14 < *(int *)(puVar3 + 4))) {
      local_58 = puVar2;
      ppuVar13 = &local_58;
    }
    else {
      local_40 = puVar3;
      ppuVar13 = &local_40;
    }
    puVar3 = *ppuVar13;
    if (puVar3 == puVar2) {
LAB_180115b98:
      cVar7 = FUN_18001dbc0(1);
      if (cVar7 != '\0') {
        uVar8 = FUN_18001db50();
        FUN_180015b40(uVar8,1,"[%s@%d] Procedure does not have any loop, id=%d",
                      "CTopoDataMgr::GetAllModuleByProcedureId",0xa57,iVar14);
      }
    }
    else {
      plVar12 = *(longlong **)puVar3[5];
      if (plVar12 != (longlong *)puVar3[5]) {
        do {
          FUN_180110c70(param_1,local_78,*(undefined4 *)((longlong)plVar12 + 0x1c));
          lVar4 = *param_4;
          lVar9 = FUN_18001f260();
          plVar5 = local_70;
          if (param_4[1] == 0x7fffffffffffffe) {
            std::_Xlength_error("list<T> too long");
            goto LAB_180115b98;
          }
          param_4[1] = param_4[1] + 1;
          *(longlong *)(lVar4 + 8) = lVar9;
          **(longlong **)(lVar9 + 8) = lVar9;
          if (local_70 != (longlong *)0x0) {
            LOCK();
            plVar6 = local_70 + 1;
            *(int *)plVar6 = (int)*plVar6 + -1;
            UNLOCK();
            if ((int)*plVar6 == 0) {
              (**(code **)*local_70)(local_70);
              LOCK();
              piVar1 = (int *)((longlong)plVar5 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*local_70 + 8))();
              }
            }
          }
          if (*(char *)((longlong)plVar12 + 0x19) == '\0') {
            plVar5 = (longlong *)plVar12[2];
            if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
              cVar7 = *(char *)(*plVar5 + 0x19);
              plVar12 = plVar5;
              plVar5 = (longlong *)*plVar5;
              while (cVar7 == '\0') {
                cVar7 = *(char *)(*plVar5 + 0x19);
                plVar12 = plVar5;
                plVar5 = (longlong *)*plVar5;
              }
            }
            else {
              cVar7 = *(char *)(plVar12[1] + 0x19);
              plVar6 = (longlong *)plVar12[1];
              plVar5 = plVar12;
              while ((plVar12 = plVar6, cVar7 == '\0' && (plVar5 == (longlong *)plVar12[2]))) {
                cVar7 = *(char *)(plVar12[1] + 0x19);
                plVar6 = (longlong *)plVar12[1];
                plVar5 = plVar12;
              }
            }
          }
        } while (plVar12 != (longlong *)puVar3[5]);
      }
    }
    puVar2 = *(undefined8 **)(param_1 + 0x30);
    cVar7 = *(char *)((longlong)puVar2[1] + 0x19);
    puVar3 = puVar2;
    puVar11 = (undefined8 *)puVar2[1];
    while (cVar7 == '\0') {
      if (*(int *)(puVar11 + 4) < iVar14) {
        puVar10 = (undefined8 *)puVar11[2];
        puVar11 = puVar3;
      }
      else {
        puVar10 = (undefined8 *)*puVar11;
      }
      puVar3 = puVar11;
      puVar11 = puVar10;
      cVar7 = *(char *)((longlong)puVar10 + 0x19);
    }
    if ((puVar3 == puVar2) || (iVar14 < *(int *)(puVar3 + 4))) {
      local_48 = puVar2;
      ppuVar13 = &local_48;
    }
    else {
      local_68 = puVar3;
      ppuVar13 = &local_68;
    }
    puVar3 = *ppuVar13;
    plVar12 = (longlong *)(param_2 & 0xffffffff);
    if (puVar3 == puVar2) {
LAB_180115d30:
      cVar7 = FUN_18001dbc0(1);
      if (cVar7 != '\0') {
        uVar8 = FUN_18001db50();
        FUN_180015b40(uVar8,1,"[%s@%d] Procedure does not have any group, id=%d",
                      "CTopoDataMgr::GetAllModuleByProcedureId",0xa67,(int)plVar12);
      }
    }
    else {
      plVar12 = *(longlong **)puVar3[5];
      if (plVar12 != (longlong *)puVar3[5]) {
        do {
          FUN_1801115d0(param_1,local_88,*(undefined4 *)((longlong)plVar12 + 0x1c));
          lVar4 = *param_5;
          lVar9 = FUN_18001f260();
          plVar5 = local_80;
          if (param_5[1] == 0x7fffffffffffffe) {
            std::_Xlength_error("list<T> too long");
            plVar12 = param_5;
            goto LAB_180115d30;
          }
          param_5[1] = param_5[1] + 1;
          *(longlong *)(lVar4 + 8) = lVar9;
          **(longlong **)(lVar9 + 8) = lVar9;
          if (local_80 != (longlong *)0x0) {
            LOCK();
            plVar6 = local_80 + 1;
            *(int *)plVar6 = (int)*plVar6 + -1;
            UNLOCK();
            if ((int)*plVar6 == 0) {
              (**(code **)*local_80)(local_80);
              LOCK();
              piVar1 = (int *)((longlong)plVar5 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*local_80 + 8))();
              }
            }
          }
          if (*(char *)((longlong)plVar12 + 0x19) == '\0') {
            plVar5 = (longlong *)plVar12[2];
            if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
              cVar7 = *(char *)(*plVar5 + 0x19);
              plVar12 = plVar5;
              plVar5 = (longlong *)*plVar5;
              while (cVar7 == '\0') {
                cVar7 = *(char *)(*plVar5 + 0x19);
                plVar12 = plVar5;
                plVar5 = (longlong *)*plVar5;
              }
            }
            else {
              cVar7 = *(char *)(plVar12[1] + 0x19);
              plVar6 = (longlong *)plVar12[1];
              plVar5 = plVar12;
              while ((plVar12 = plVar6, cVar7 == '\0' && (plVar5 == (longlong *)plVar12[2]))) {
                cVar7 = *(char *)(plVar12[1] + 0x19);
                plVar6 = (longlong *)plVar12[1];
                plVar5 = plVar12;
              }
            }
          }
        } while (plVar12 != (longlong *)puVar3[5]);
      }
    }
    uVar8 = 0;
  }
  return uVar8;
}

