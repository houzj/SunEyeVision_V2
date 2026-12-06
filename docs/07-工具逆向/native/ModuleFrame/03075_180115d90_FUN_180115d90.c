
/* WARNING: Removing unreachable block (ram,0x000180116049) */
/* WARNING: Removing unreachable block (ram,0x000180116050) */
/* WARNING: Removing unreachable block (ram,0x000180116059) */
/* WARNING: Removing unreachable block (ram,0x00018011607e) */
/* WARNING: Removing unreachable block (ram,0x000180116088) */
/* WARNING: Removing unreachable block (ram,0x00018011608e) */
/* WARNING: Removing unreachable block (ram,0x00018011609b) */
/* WARNING: Removing unreachable block (ram,0x000180116063) */
/* WARNING: Removing unreachable block (ram,0x000180116070) */
/* WARNING: Removing unreachable block (ram,0x00018011607c) */
/* WARNING: Removing unreachable block (ram,0x00018011609e) */
/* WARNING: Removing unreachable block (ram,0x000180115f42) */
/* WARNING: Removing unreachable block (ram,0x000180115f4b) */
/* WARNING: Removing unreachable block (ram,0x000180115f50) */
/* WARNING: Removing unreachable block (ram,0x000180115f59) */
/* WARNING: Removing unreachable block (ram,0x000180115f7e) */
/* WARNING: Removing unreachable block (ram,0x000180115f88) */
/* WARNING: Removing unreachable block (ram,0x000180115f8e) */
/* WARNING: Removing unreachable block (ram,0x000180115f9b) */
/* WARNING: Removing unreachable block (ram,0x000180115f63) */
/* WARNING: Removing unreachable block (ram,0x000180115f70) */
/* WARNING: Removing unreachable block (ram,0x000180115f7c) */
/* WARNING: Removing unreachable block (ram,0x000180115f9e) */
/* WARNING: Removing unreachable block (ram,0x000180115fb0) */
/* WARNING: Removing unreachable block (ram,0x00018011617f) */
/* WARNING: Removing unreachable block (ram,0x000180116184) */
/* WARNING: Removing unreachable block (ram,0x00018011618d) */
/* WARNING: Removing unreachable block (ram,0x0001801161b1) */
/* WARNING: Removing unreachable block (ram,0x0001801161bb) */
/* WARNING: Removing unreachable block (ram,0x0001801161c0) */
/* WARNING: Removing unreachable block (ram,0x0001801161c6) */
/* WARNING: Removing unreachable block (ram,0x0001801161d3) */
/* WARNING: Removing unreachable block (ram,0x000180116197) */
/* WARNING: Removing unreachable block (ram,0x0001801161a3) */
/* WARNING: Removing unreachable block (ram,0x0001801161af) */
/* WARNING: Removing unreachable block (ram,0x0001801161d6) */

int FUN_180115d90(longlong param_1,longlong *param_2)

{
  int *piVar1;
  undefined4 uVar2;
  longlong lVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  longlong *plVar6;
  int iVar7;
  char cVar8;
  int iVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined8 **ppuVar12;
  undefined8 uVar13;
  undefined8 *puVar14;
  undefined8 *puVar15;
  longlong *plVar16;
  int local_res18 [2];
  int local_res20 [2];
  longlong in_stack_ffffffffffffff38;
  undefined4 uVar17;
  undefined8 *local_a8;
  undefined8 local_a0;
  int *local_98;
  undefined8 *local_90;
  int *local_88;
  undefined8 *local_80;
  undefined8 *local_78;
  undefined8 *local_70;
  undefined8 *local_68;
  undefined8 *local_60;
  undefined8 local_58;
  
  local_58 = 0xfffffffffffffffe;
  local_res18[0] = 0;
  lVar3 = *param_2;
  if (*(int *)(lVar3 + 0x30) == 3) {
    local_res20[0] = *(int *)(lVar3 + 0x28);
    puVar4 = *(undefined8 **)(param_1 + 0x20);
    cVar8 = *(char *)((longlong)puVar4[1] + 0x19);
    puVar15 = puVar4;
    puVar10 = (undefined8 *)puVar4[1];
    while (cVar8 == '\0') {
      if (*(int *)(puVar10 + 4) < local_res20[0]) {
        puVar14 = (undefined8 *)puVar10[2];
        puVar10 = puVar15;
      }
      else {
        puVar14 = (undefined8 *)*puVar10;
      }
      puVar15 = puVar10;
      puVar10 = puVar14;
      cVar8 = *(char *)((longlong)puVar14 + 0x19);
    }
    if ((puVar15 == puVar4) || (local_res20[0] < *(int *)(puVar15 + 4))) {
      local_78 = puVar4;
      ppuVar12 = &local_78;
    }
    else {
      local_80 = puVar15;
      ppuVar12 = &local_80;
    }
    if (*ppuVar12 != puVar4) {
      cVar8 = *(char *)((longlong)puVar4[1] + 0x19);
      puVar15 = puVar4;
      puVar14 = (undefined8 *)puVar4[1];
      while (cVar8 == '\0') {
        if (*(int *)(puVar14 + 4) < local_res20[0]) {
          puVar11 = (undefined8 *)puVar14[2];
          puVar14 = puVar15;
        }
        else {
          puVar11 = (undefined8 *)*puVar14;
        }
        puVar15 = puVar14;
        puVar14 = puVar11;
        cVar8 = *(char *)((longlong)puVar11 + 0x19);
      }
      if ((puVar15 == puVar4) || (local_res20[0] < *(int *)(puVar15 + 4))) {
        local_88 = local_res20;
        in_stack_ffffffffffffff38 = FUN_18009f6e0(param_1 + 0x20,puVar10,&local_88);
        FUN_18009f760(param_1 + 0x20,&local_70,puVar15,in_stack_ffffffffffffff38 + 0x20,
                      in_stack_ffffffffffffff38);
        puVar15 = local_70;
      }
      plVar16 = *(longlong **)puVar15[5];
      if (plVar16 != (longlong *)puVar15[5]) {
        do {
          local_a8 = (undefined8 *)0x0;
          local_a0 = 0;
          local_a8 = (undefined8 *)FUN_180079120(&local_a8);
          iVar9 = FUN_180111c80(param_1,*(undefined4 *)((longlong)plVar16 + 0x1c),&local_a8);
          if (iVar9 == 0) {
            puVar4 = (undefined8 *)local_a8[1];
            puVar10 = puVar4;
            puVar14 = local_a8;
            if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
              do {
                if (*(int *)((longlong)puVar10 + 0x1c) < *(int *)(*param_2 + 0x2c)) {
                  puVar11 = (undefined8 *)puVar10[2];
                }
                else {
                  puVar11 = (undefined8 *)*puVar10;
                  puVar14 = puVar10;
                }
                puVar10 = puVar11;
              } while (*(char *)((longlong)puVar11 + 0x19) == '\0');
              if ((puVar14 == local_a8) ||
                 (*(int *)(*param_2 + 0x2c) < *(int *)((longlong)puVar14 + 0x1c)))
              goto LAB_180115ffb;
              local_60 = puVar14;
              ppuVar12 = &local_60;
            }
            else {
LAB_180115ffb:
              local_68 = local_a8;
              ppuVar12 = &local_68;
            }
            if (*ppuVar12 != local_a8) {
              local_res18[0] = *(int *)((longlong)plVar16 + 0x1c);
              cVar8 = *(char *)((longlong)local_a8[1] + 0x19);
              plVar16 = (longlong *)local_a8[1];
              while (cVar8 == '\0') {
                FUN_18003c700(&local_a8,plVar16[2]);
                plVar6 = (longlong *)*plVar16;
                operator_delete(plVar16);
                plVar16 = plVar6;
                cVar8 = *(char *)((longlong)plVar6 + 0x19);
              }
              local_a8[1] = local_a8;
              *local_a8 = local_a8;
              local_a8[2] = local_a8;
              local_a0 = 0;
              operator_delete(local_a8);
              break;
            }
            cVar8 = *(char *)((longlong)puVar4 + 0x19);
            while (cVar8 == '\0') {
              FUN_18003c700(&local_a8,puVar4[2]);
              puVar10 = (undefined8 *)*puVar4;
              operator_delete(puVar4);
              puVar4 = puVar10;
              cVar8 = *(char *)((longlong)puVar10 + 0x19);
            }
          }
          else {
            cVar8 = *(char *)((longlong)local_a8[1] + 0x19);
            plVar6 = (longlong *)local_a8[1];
            while (cVar8 == '\0') {
              FUN_18003c700(&local_a8,plVar6[2]);
              plVar5 = (longlong *)*plVar6;
              operator_delete(plVar6);
              plVar6 = plVar5;
              cVar8 = *(char *)((longlong)plVar5 + 0x19);
            }
          }
          local_a8[1] = local_a8;
          *local_a8 = local_a8;
          local_a8[2] = local_a8;
          local_a0 = 0;
          operator_delete(local_a8);
          if (*(char *)((longlong)plVar16 + 0x19) == '\0') {
            plVar6 = (longlong *)plVar16[2];
            if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
              cVar8 = *(char *)(*plVar6 + 0x19);
              plVar16 = plVar6;
              plVar6 = (longlong *)*plVar6;
              while (cVar8 == '\0') {
                cVar8 = *(char *)(*plVar6 + 0x19);
                plVar16 = plVar6;
                plVar6 = (longlong *)*plVar6;
              }
            }
            else {
              cVar8 = *(char *)(plVar16[1] + 0x19);
              plVar5 = (longlong *)plVar16[1];
              plVar6 = plVar16;
              while ((plVar16 = plVar5, cVar8 == '\0' && (plVar6 == (longlong *)plVar16[2]))) {
                cVar8 = *(char *)(plVar16[1] + 0x19);
                plVar5 = (longlong *)plVar16[1];
                plVar6 = plVar16;
              }
            }
          }
        } while (plVar16 != (longlong *)puVar15[5]);
      }
    }
  }
  else if (*(int *)(lVar3 + 0x30) == 4) {
    local_res18[0] = *(int *)(lVar3 + 0x2c);
  }
  uVar17 = (undefined4)((ulonglong)in_stack_ffffffffffffff38 >> 0x20);
  iVar9 = 0;
  while (iVar7 = local_res18[0], local_res18[0] = iVar7, iVar7 != 0) {
    puVar4 = *(undefined8 **)(param_1 + 0xb0);
    cVar8 = *(char *)((longlong)puVar4[1] + 0x19);
    puVar15 = puVar4;
    puVar10 = (undefined8 *)puVar4[1];
    while (cVar8 == '\0') {
      if (*(int *)(puVar10 + 4) < iVar7) {
        puVar14 = (undefined8 *)puVar10[2];
        puVar10 = puVar15;
      }
      else {
        puVar14 = (undefined8 *)*puVar10;
      }
      puVar15 = puVar10;
      puVar10 = puVar14;
      cVar8 = *(char *)((longlong)puVar14 + 0x19);
    }
    if ((puVar15 == puVar4) || (iVar7 < *(int *)(puVar15 + 4))) {
      local_98 = local_res18;
      in_stack_ffffffffffffff38 = FUN_180085750(param_1 + 0xb0);
      FUN_180085790(param_1 + 0xb0,&local_90,puVar15,in_stack_ffffffffffffff38 + 0x20,
                    in_stack_ffffffffffffff38);
      puVar15 = local_90;
    }
    uVar17 = (undefined4)((ulonglong)in_stack_ffffffffffffff38 >> 0x20);
    iVar9 = iVar7;
    local_res18[0] = *(int *)puVar15[5];
  }
  cVar8 = FUN_18001dbc0(1);
  if (cVar8 != '\0') {
    uVar2 = *(undefined4 *)(*param_2 + 0x2c);
    uVar13 = FUN_18001db50();
    FUN_180015b40(uVar13,1,"[%s@%d] Query outermost loopId, moduleId=%d, loop Id=%d",
                  "CTopoDataMgr::GetOutermostLoop",CONCAT44(uVar17,0xaa6),uVar2,iVar9);
  }
  plVar16 = (longlong *)param_2[1];
  if (plVar16 != (longlong *)0x0) {
    LOCK();
    plVar6 = plVar16 + 1;
    *(int *)plVar6 = (int)*plVar6 + -1;
    UNLOCK();
    if ((int)*plVar6 == 0) {
      (**(code **)*plVar16)(plVar16);
      LOCK();
      piVar1 = (int *)((longlong)plVar16 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plVar16 + 8))(plVar16);
      }
    }
  }
  return iVar9;
}

