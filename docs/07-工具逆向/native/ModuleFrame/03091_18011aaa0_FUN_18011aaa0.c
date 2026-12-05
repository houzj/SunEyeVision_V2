
/* WARNING: Removing unreachable block (ram,0x00018011b00f) */
/* WARNING: Removing unreachable block (ram,0x00018011b014) */
/* WARNING: Removing unreachable block (ram,0x00018011b01d) */
/* WARNING: Removing unreachable block (ram,0x00018011b041) */
/* WARNING: Removing unreachable block (ram,0x00018011b04b) */
/* WARNING: Removing unreachable block (ram,0x00018011b050) */
/* WARNING: Removing unreachable block (ram,0x00018011b056) */
/* WARNING: Removing unreachable block (ram,0x00018011b063) */
/* WARNING: Removing unreachable block (ram,0x00018011b027) */
/* WARNING: Removing unreachable block (ram,0x00018011b033) */
/* WARNING: Removing unreachable block (ram,0x00018011b03f) */
/* WARNING: Removing unreachable block (ram,0x00018011b066) */
/* WARNING: Removing unreachable block (ram,0x00018011ae61) */
/* WARNING: Removing unreachable block (ram,0x00018011ae66) */
/* WARNING: Removing unreachable block (ram,0x00018011ae6f) */
/* WARNING: Removing unreachable block (ram,0x00018011ae9e) */
/* WARNING: Removing unreachable block (ram,0x00018011aea8) */
/* WARNING: Removing unreachable block (ram,0x00018011aeae) */
/* WARNING: Removing unreachable block (ram,0x00018011aebb) */
/* WARNING: Removing unreachable block (ram,0x00018011ae79) */
/* WARNING: Removing unreachable block (ram,0x00018011ae85) */
/* WARNING: Removing unreachable block (ram,0x00018011ae90) */
/* WARNING: Removing unreachable block (ram,0x00018011ae9c) */
/* WARNING: Removing unreachable block (ram,0x00018011aebe) */
/* WARNING: Removing unreachable block (ram,0x00018011af3f) */
/* WARNING: Removing unreachable block (ram,0x00018011af44) */
/* WARNING: Removing unreachable block (ram,0x00018011af4d) */
/* WARNING: Removing unreachable block (ram,0x00018011af71) */
/* WARNING: Removing unreachable block (ram,0x00018011af7b) */
/* WARNING: Removing unreachable block (ram,0x00018011af80) */
/* WARNING: Removing unreachable block (ram,0x00018011af86) */
/* WARNING: Removing unreachable block (ram,0x00018011af93) */
/* WARNING: Removing unreachable block (ram,0x00018011af57) */
/* WARNING: Removing unreachable block (ram,0x00018011af63) */
/* WARNING: Removing unreachable block (ram,0x00018011af6f) */
/* WARNING: Removing unreachable block (ram,0x00018011af96) */
/* WARNING: Removing unreachable block (ram,0x00018011b16f) */
/* WARNING: Removing unreachable block (ram,0x00018011b174) */
/* WARNING: Removing unreachable block (ram,0x00018011b17d) */
/* WARNING: Removing unreachable block (ram,0x00018011b1a1) */
/* WARNING: Removing unreachable block (ram,0x00018011b1ab) */
/* WARNING: Removing unreachable block (ram,0x00018011b1b0) */
/* WARNING: Removing unreachable block (ram,0x00018011b1b6) */
/* WARNING: Removing unreachable block (ram,0x00018011b1c3) */
/* WARNING: Removing unreachable block (ram,0x00018011b187) */
/* WARNING: Removing unreachable block (ram,0x00018011b193) */
/* WARNING: Removing unreachable block (ram,0x00018011b19f) */
/* WARNING: Removing unreachable block (ram,0x00018011b1c6) */

void FUN_18011aaa0(longlong param_1,undefined8 param_2)

{
  int *piVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  longlong *plVar5;
  undefined8 *puVar6;
  longlong *plVar7;
  char cVar8;
  int iVar9;
  int *piVar10;
  longlong lVar11;
  undefined8 uVar12;
  longlong *plVar13;
  int *piVar14;
  int *piVar15;
  undefined8 *puVar16;
  int local_res10 [2];
  int *local_res18 [2];
  undefined8 in_stack_ffffffffffffff18;
  undefined4 uVar17;
  longlong *local_d8;
  undefined8 local_d0;
  undefined8 *local_c8;
  undefined8 local_c0;
  undefined8 *local_b8;
  undefined8 local_b0;
  undefined8 *local_a8;
  undefined8 local_a0;
  longlong *local_98;
  undefined8 uStack_90;
  undefined8 local_88;
  longlong local_80;
  longlong local_78;
  undefined8 local_68;
  undefined1 local_60 [24];
  undefined1 local_48 [32];
  
  uVar17 = (undefined4)((ulonglong)in_stack_ffffffffffffff18 >> 0x20);
  local_res10[0] = (int)param_2;
  local_68 = 0xfffffffffffffffe;
  if (local_res10[0] - 0x18a88U < 4000) {
    piVar1 = *(int **)(param_1 + 0xe0);
    cVar8 = *(char *)((longlong)*(int **)(piVar1 + 2) + 0x19);
    local_res18[0] = piVar1;
    piVar15 = *(int **)(piVar1 + 2);
    while (cVar8 == '\0') {
      if (piVar15[8] < local_res10[0]) {
        piVar14 = *(int **)(piVar15 + 4);
        piVar15 = local_res18[0];
      }
      else {
        piVar14 = *(int **)piVar15;
      }
      local_res18[0] = piVar15;
      piVar15 = piVar14;
      cVar8 = *(char *)((longlong)piVar14 + 0x19);
    }
    if ((local_res18[0] == piVar1) || (local_res10[0] < local_res18[0][8])) {
      local_res18[0] = piVar1;
    }
    if (local_res18[0] == *(int **)(param_1 + 0xe0)) {
      local_98 = (longlong *)0x0;
      uStack_90 = 0;
      local_88 = 0;
      local_80 = 0;
      local_78 = 0;
      plVar13 = operator_new(0x10);
      if (plVar13 == (longlong *)0x0) {
                    /* WARNING: Subroutine does not return */
        std::_Xbad_alloc();
      }
      *plVar13 = 0;
      plVar13[1] = 0;
      *plVar13 = (longlong)&local_98;
      local_d8 = (longlong *)0x0;
      local_d0 = 0;
      local_98 = plVar13;
      local_d8 = (longlong *)FUN_180079120(&local_d8);
      FUN_18011b570(&local_98,local_res10);
      while (local_78 != 0) {
        local_a8 = (undefined8 *)0x0;
        local_a0 = 0;
        local_a8 = (undefined8 *)FUN_180079120(&local_a8);
        local_b8 = (undefined8 *)0x0;
        local_b0 = 0;
        local_b8 = (undefined8 *)FUN_180079120(&local_b8);
        local_c8 = (undefined8 *)0x0;
        local_c0 = 0;
        local_c8 = (undefined8 *)FUN_180079120(&local_c8);
        uVar12 = FUN_180081e10(&local_98,local_60);
        plVar13 = (longlong *)FUN_180081ff0(uVar12,local_48);
        lVar11 = 0;
        if ((longlong *)*plVar13 != (longlong *)0x0) {
          lVar11 = *(longlong *)*plVar13;
        }
        local_78 = local_78 + -1;
        if (local_78 == 0) {
          local_80 = 0;
        }
        iVar9 = FUN_1801120c0(param_1,*(undefined4 *)
                                       (*(longlong *)
                                         (*(longlong *)(lVar11 + 8) +
                                         (*(longlong *)(lVar11 + 0x10) - 1U &
                                         (ulonglong)plVar13[2] >> 2) * 8) +
                                       (ulonglong)((uint)plVar13[2] & 3) * 4),&local_a8,&local_b8,
                              &local_c8);
        if (iVar9 == 0) {
          FUN_180071840(&local_d8,*local_a8,local_a8);
          FUN_180071840(&local_d8,*local_b8,local_b8);
          FUN_180071840(&local_d8,*local_c8,local_c8);
          puVar16 = (undefined8 *)*local_c8;
          if (puVar16 != local_c8) {
            do {
              FUN_18011b570(&local_98,(longlong)puVar16 + 0x1c);
              if (*(char *)((longlong)puVar16 + 0x19) == '\0') {
                puVar2 = (undefined8 *)puVar16[2];
                if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
                  cVar8 = *(char *)((longlong)*puVar2 + 0x19);
                  puVar16 = puVar2;
                  puVar2 = (undefined8 *)*puVar2;
                  while (cVar8 == '\0') {
                    cVar8 = *(char *)((longlong)*puVar2 + 0x19);
                    puVar16 = puVar2;
                    puVar2 = (undefined8 *)*puVar2;
                  }
                }
                else {
                  cVar8 = *(char *)((longlong)puVar16[1] + 0x19);
                  puVar3 = (undefined8 *)puVar16[1];
                  puVar2 = puVar16;
                  while ((puVar16 = puVar3, cVar8 == '\0' && (puVar2 == (undefined8 *)puVar16[2])))
                  {
                    cVar8 = *(char *)((longlong)puVar16[1] + 0x19);
                    puVar3 = (undefined8 *)puVar16[1];
                    puVar2 = puVar16;
                  }
                }
              }
            } while (puVar16 != local_c8);
          }
        }
        cVar8 = *(char *)((longlong)local_c8[1] + 0x19);
        plVar13 = (longlong *)local_c8[1];
        while (cVar8 == '\0') {
          FUN_18003c700(&local_c8,plVar13[2]);
          plVar4 = (longlong *)*plVar13;
          operator_delete(plVar13);
          plVar13 = plVar4;
          cVar8 = *(char *)((longlong)plVar4 + 0x19);
        }
        local_c8[1] = local_c8;
        *local_c8 = local_c8;
        local_c8[2] = local_c8;
        local_c0 = 0;
        operator_delete(local_c8);
        cVar8 = *(char *)((longlong)local_b8[1] + 0x19);
        plVar13 = (longlong *)local_b8[1];
        while (cVar8 == '\0') {
          FUN_18003c700(&local_b8,plVar13[2]);
          plVar4 = (longlong *)*plVar13;
          operator_delete(plVar13);
          plVar13 = plVar4;
          cVar8 = *(char *)((longlong)plVar4 + 0x19);
        }
        local_b8[1] = local_b8;
        *local_b8 = local_b8;
        local_b8[2] = local_b8;
        local_b0 = 0;
        operator_delete(local_b8);
        cVar8 = *(char *)((longlong)local_a8[1] + 0x19);
        plVar13 = (longlong *)local_a8[1];
        while (cVar8 == '\0') {
          FUN_18003c700(&local_a8,plVar13[2]);
          plVar4 = (longlong *)*plVar13;
          operator_delete(plVar13);
          plVar13 = plVar4;
          cVar8 = *(char *)((longlong)plVar4 + 0x19);
        }
        local_a8[1] = local_a8;
        *local_a8 = local_a8;
        local_a8[2] = local_a8;
        local_a0 = 0;
        operator_delete(local_a8);
      }
      uVar12 = FUN_18008e7e0(0);
      FUN_1800ce670(uVar12,local_res10[0]);
      plVar4 = local_d8;
      plVar13 = (longlong *)*local_d8;
      while (plVar13 != plVar4) {
        uVar17 = *(undefined4 *)((longlong)plVar13 + 0x1c);
        uVar12 = FUN_18008e7e0(0);
        FUN_1800ce670(uVar12,uVar17);
        if (*(char *)((longlong)plVar13 + 0x19) == '\0') {
          plVar5 = (longlong *)plVar13[2];
          if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
            cVar8 = *(char *)(*plVar5 + 0x19);
            plVar13 = plVar5;
            plVar5 = (longlong *)*plVar5;
            while (cVar8 == '\0') {
              cVar8 = *(char *)(*plVar5 + 0x19);
              plVar13 = plVar5;
              plVar5 = (longlong *)*plVar5;
            }
          }
          else {
            cVar8 = *(char *)(plVar13[1] + 0x19);
            plVar7 = (longlong *)plVar13[1];
            plVar5 = plVar13;
            while ((plVar13 = plVar7, cVar8 == '\0' && (plVar5 == (longlong *)plVar13[2]))) {
              cVar8 = *(char *)(plVar13[1] + 0x19);
              plVar7 = (longlong *)plVar13[1];
              plVar5 = plVar13;
            }
          }
        }
      }
      cVar8 = *(char *)(local_d8[1] + 0x19);
      plVar13 = (longlong *)local_d8[1];
      while (cVar8 == '\0') {
        FUN_18003c700(&local_d8,plVar13[2]);
        plVar4 = (longlong *)*plVar13;
        operator_delete(plVar13);
        plVar13 = plVar4;
        cVar8 = *(char *)((longlong)plVar4 + 0x19);
      }
      local_d8[1] = (longlong)local_d8;
      *local_d8 = (longlong)local_d8;
      local_d8[2] = (longlong)local_d8;
      local_d0 = 0;
      operator_delete(local_d8);
      FUN_180081ab0(&local_98);
      std::_Container_base12::_Orphan_all((_Container_base12 *)&local_98);
      operator_delete(local_98);
    }
    else {
      piVar1 = *(int **)(param_1 + 0xe0);
      cVar8 = *(char *)((longlong)*(int **)(piVar1 + 2) + 0x19);
      piVar15 = piVar1;
      piVar14 = *(int **)(piVar1 + 2);
      while (cVar8 == '\0') {
        if (piVar14[8] < local_res10[0]) {
          piVar10 = *(int **)(piVar14 + 4);
          piVar14 = piVar15;
        }
        else {
          piVar10 = *(int **)piVar14;
        }
        piVar15 = piVar14;
        piVar14 = piVar10;
        cVar8 = *(char *)((longlong)piVar10 + 0x19);
      }
      if ((piVar15 == piVar1) || (local_res10[0] < piVar15[8])) {
        local_res18[0] = local_res10;
        lVar11 = FUN_18009f6e0(param_1 + 0xe0,param_2,local_res18);
        FUN_18009f760(param_1 + 0xe0,local_res18,piVar15,lVar11 + 0x20,lVar11);
        piVar15 = local_res18[0];
      }
      uVar12 = FUN_18008e7e0(0);
      FUN_1800ce670(uVar12,local_res10[0]);
      puVar16 = *(undefined8 **)(piVar15 + 10);
      puVar2 = (undefined8 *)*puVar16;
      while (puVar2 != puVar16) {
        uVar17 = *(undefined4 *)((longlong)puVar2 + 0x1c);
        uVar12 = FUN_18008e7e0(0);
        FUN_1800ce670(uVar12,uVar17);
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
            puVar6 = (undefined8 *)puVar2[1];
            puVar3 = puVar2;
            while ((puVar2 = puVar6, cVar8 == '\0' && (puVar3 == (undefined8 *)puVar2[2]))) {
              cVar8 = *(char *)((longlong)puVar2[1] + 0x19);
              puVar6 = (undefined8 *)puVar2[1];
              puVar3 = puVar2;
            }
          }
        }
      }
    }
  }
  else {
    cVar8 = FUN_18001dbc0(4);
    if (cVar8 != '\0') {
      uVar12 = FUN_18001db50();
      FUN_180015b40(uVar12,4,"[%s@%d] Module[%d] is not independent group",
                    "CTopoDataMgr::ClearInnerResultOfTopModule",CONCAT44(uVar17,0xd68),
                    local_res10[0]);
    }
  }
  return;
}

