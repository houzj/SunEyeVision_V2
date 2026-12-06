
/* WARNING: Removing unreachable block (ram,0x000180116903) */
/* WARNING: Removing unreachable block (ram,0x000180116908) */
/* WARNING: Removing unreachable block (ram,0x000180116910) */
/* WARNING: Removing unreachable block (ram,0x000180116919) */
/* WARNING: Removing unreachable block (ram,0x00018011693e) */
/* WARNING: Removing unreachable block (ram,0x000180116948) */
/* WARNING: Removing unreachable block (ram,0x00018011694e) */
/* WARNING: Removing unreachable block (ram,0x00018011695b) */
/* WARNING: Removing unreachable block (ram,0x000180116923) */
/* WARNING: Removing unreachable block (ram,0x000180116930) */
/* WARNING: Removing unreachable block (ram,0x00018011693c) */
/* WARNING: Removing unreachable block (ram,0x00018011695e) */
/* WARNING: Removing unreachable block (ram,0x000180116733) */
/* WARNING: Removing unreachable block (ram,0x000180116738) */
/* WARNING: Removing unreachable block (ram,0x000180116740) */
/* WARNING: Removing unreachable block (ram,0x000180116749) */
/* WARNING: Removing unreachable block (ram,0x00018011676e) */
/* WARNING: Removing unreachable block (ram,0x000180116778) */
/* WARNING: Removing unreachable block (ram,0x00018011677e) */
/* WARNING: Removing unreachable block (ram,0x00018011678b) */
/* WARNING: Removing unreachable block (ram,0x000180116753) */
/* WARNING: Removing unreachable block (ram,0x000180116760) */
/* WARNING: Removing unreachable block (ram,0x00018011676c) */
/* WARNING: Removing unreachable block (ram,0x00018011678e) */
/* WARNING: Removing unreachable block (ram,0x0001801169c8) */
/* WARNING: Removing unreachable block (ram,0x0001801169d1) */
/* WARNING: Removing unreachable block (ram,0x0001801169da) */
/* WARNING: Removing unreachable block (ram,0x0001801169fe) */
/* WARNING: Removing unreachable block (ram,0x000180116a08) */
/* WARNING: Removing unreachable block (ram,0x000180116a0e) */
/* WARNING: Removing unreachable block (ram,0x000180116a1b) */
/* WARNING: Removing unreachable block (ram,0x0001801169e4) */
/* WARNING: Removing unreachable block (ram,0x0001801169f0) */
/* WARNING: Removing unreachable block (ram,0x0001801169fc) */
/* WARNING: Removing unreachable block (ram,0x000180116a1e) */
/* WARNING: Removing unreachable block (ram,0x000180116a31) */
/* WARNING: Removing unreachable block (ram,0x000180116818) */
/* WARNING: Removing unreachable block (ram,0x000180116820) */
/* WARNING: Removing unreachable block (ram,0x000180116829) */
/* WARNING: Removing unreachable block (ram,0x00018011684e) */
/* WARNING: Removing unreachable block (ram,0x000180116858) */
/* WARNING: Removing unreachable block (ram,0x00018011685e) */
/* WARNING: Removing unreachable block (ram,0x00018011686b) */
/* WARNING: Removing unreachable block (ram,0x000180116833) */
/* WARNING: Removing unreachable block (ram,0x000180116840) */
/* WARNING: Removing unreachable block (ram,0x00018011684c) */
/* WARNING: Removing unreachable block (ram,0x00018011686e) */

void FUN_180116330(longlong *param_1,int param_2)

{
  int *piVar1;
  undefined8 *puVar2;
  code *pcVar3;
  char cVar4;
  int iVar5;
  undefined8 *puVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  longlong *plVar9;
  int **ppiVar10;
  int **ppiVar11;
  int ***pppiVar12;
  longlong *plVar13;
  longlong **pplVar14;
  longlong lVar15;
  int *piVar16;
  int **ppiVar17;
  longlong *plVar18;
  longlong *plVar19;
  longlong *plVar20;
  longlong *plVar21;
  longlong *plVar22;
  longlong *plVar23;
  int **ppiVar24;
  longlong lVar25;
  int *piVar26;
  int *piVar27;
  bool bVar28;
  longlong *local_res8;
  int local_res10 [2];
  int *local_res18;
  undefined4 local_res20;
  int local_res24;
  longlong in_stack_fffffffffffffef8;
  undefined4 uVar29;
  longlong *local_e8;
  undefined8 local_e0;
  int **local_d8;
  undefined8 local_d0;
  int **local_c8;
  int **local_c0;
  longlong *local_b8 [2];
  undefined8 *local_a8;
  longlong local_a0;
  longlong *local_98;
  longlong *local_90 [4];
  undefined1 local_70 [8];
  undefined8 local_68;
  undefined1 local_60 [32];
  
  local_68 = 0xfffffffffffffffe;
  local_res8 = param_1;
  local_res10[0] = param_2;
  FUN_180070280(param_1 + 0x25);
  lVar25 = 0;
  local_a0 = 0;
  puVar6 = (undefined8 *)FUN_180082170();
  local_a8 = puVar6;
  uVar7 = FUN_18009e380(param_1 + 2,local_res10);
  FUN_180076c10(local_b8,uVar7);
  puVar8 = (undefined8 *)FUN_18009e380(param_1 + 6,local_res10);
  uVar7 = *puVar8;
  puVar8 = (undefined8 *)FUN_18009e380(param_1 + 6,local_res10);
  FUN_180071840(local_b8,*(undefined8 *)*puVar8,uVar7);
  plVar22 = (longlong *)*local_b8[0];
  if (plVar22 != local_b8[0]) {
    plVar13 = local_res8 + 10;
    do {
      iVar5 = *(int *)((longlong)plVar22 + 0x1c);
      local_res18 = (int *)CONCAT44(local_res18._4_4_,iVar5);
      ppiVar24 = (int **)*plVar13;
      cVar4 = *(char *)((longlong)ppiVar24[1] + 0x19);
      ppiVar10 = ppiVar24;
      ppiVar17 = (int **)ppiVar24[1];
      while (cVar4 == '\0') {
        if (*(int *)(ppiVar17 + 4) < iVar5) {
          ppiVar11 = (int **)ppiVar17[2];
          ppiVar17 = ppiVar10;
        }
        else {
          ppiVar11 = (int **)*ppiVar17;
        }
        ppiVar10 = ppiVar17;
        ppiVar17 = ppiVar11;
        cVar4 = *(char *)((longlong)ppiVar11 + 0x19);
      }
      if ((ppiVar10 == ppiVar24) || (iVar5 < *(int *)(ppiVar10 + 4))) {
        local_c0 = &local_res18;
        in_stack_fffffffffffffef8 = FUN_18009f6e0(plVar13,iVar5,&local_c0);
        FUN_18009f760(plVar13,&local_c8,ppiVar10,in_stack_fffffffffffffef8 + 0x20,
                      in_stack_fffffffffffffef8);
        ppiVar10 = local_c8;
      }
      plVar9 = (longlong *)ppiVar10[5];
      plVar23 = (longlong *)*plVar9;
      if (plVar23 != plVar9) {
        do {
          plVar21 = (longlong *)*plVar9;
          if (plVar21 != plVar9) {
            do {
              iVar5 = *(int *)((longlong)plVar23 + 0x1c);
              if ((iVar5 != *(int *)((longlong)plVar21 + 0x1c)) &&
                 (cVar4 = FUN_180116da0(local_res8,*(int *)((longlong)plVar21 + 0x1c),iVar5),
                 puVar6 = local_a8, cVar4 != '\0')) {
                local_res20 = local_res18._0_4_;
                local_res24 = iVar5;
                lVar15 = FUN_180082b20();
                if (lVar25 == 0xaaaaaaaaaaaaaa9) {
                  std::_Xlength_error("list<T> too long");
                  pcVar3 = (code *)swi(3);
                  (*pcVar3)();
                  return;
                }
                lVar25 = lVar25 + 1;
                puVar6[1] = lVar15;
                **(longlong **)(lVar15 + 8) = lVar15;
                local_a0 = lVar25;
                break;
              }
              if (*(char *)((longlong)plVar21 + 0x19) == '\0') {
                plVar9 = (longlong *)plVar21[2];
                if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
                  cVar4 = *(char *)(*plVar9 + 0x19);
                  plVar21 = plVar9;
                  plVar9 = (longlong *)*plVar9;
                  while (cVar4 == '\0') {
                    cVar4 = *(char *)(*plVar9 + 0x19);
                    plVar21 = plVar9;
                    plVar9 = (longlong *)*plVar9;
                  }
                }
                else {
                  cVar4 = *(char *)(plVar21[1] + 0x19);
                  plVar19 = (longlong *)plVar21[1];
                  plVar9 = plVar21;
                  while ((plVar21 = plVar19, cVar4 == '\0' && (plVar9 == (longlong *)plVar21[2]))) {
                    cVar4 = *(char *)(plVar21[1] + 0x19);
                    plVar19 = (longlong *)plVar21[1];
                    plVar9 = plVar21;
                  }
                }
              }
            } while (plVar21 != (longlong *)ppiVar10[5]);
          }
          if (*(char *)((longlong)plVar23 + 0x19) == '\0') {
            plVar9 = (longlong *)plVar23[2];
            if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
              cVar4 = *(char *)(*plVar9 + 0x19);
              plVar23 = plVar9;
              plVar9 = (longlong *)*plVar9;
              while (cVar4 == '\0') {
                cVar4 = *(char *)(*plVar9 + 0x19);
                plVar23 = plVar9;
                plVar9 = (longlong *)*plVar9;
              }
            }
            else {
              cVar4 = *(char *)(plVar23[1] + 0x19);
              plVar21 = (longlong *)plVar23[1];
              plVar9 = plVar23;
              while ((plVar23 = plVar21, cVar4 == '\0' && (plVar9 == (longlong *)plVar23[2]))) {
                cVar4 = *(char *)(plVar23[1] + 0x19);
                plVar21 = (longlong *)plVar23[1];
                plVar9 = plVar23;
              }
            }
          }
          plVar9 = (longlong *)ppiVar10[5];
        } while (plVar23 != plVar9);
      }
      if (*(char *)((longlong)plVar22 + 0x19) == '\0') {
        plVar23 = (longlong *)plVar22[2];
        if (*(char *)((longlong)plVar23 + 0x19) == '\0') {
          cVar4 = *(char *)(*plVar23 + 0x19);
          plVar22 = plVar23;
          plVar23 = (longlong *)*plVar23;
          while (cVar4 == '\0') {
            cVar4 = *(char *)(*plVar23 + 0x19);
            plVar22 = plVar23;
            plVar23 = (longlong *)*plVar23;
          }
        }
        else {
          cVar4 = *(char *)(plVar22[1] + 0x19);
          plVar9 = (longlong *)plVar22[1];
          plVar23 = plVar22;
          while ((plVar22 = plVar9, cVar4 == '\0' && (plVar23 == (longlong *)plVar22[2]))) {
            cVar4 = *(char *)(plVar22[1] + 0x19);
            plVar9 = (longlong *)plVar22[1];
            plVar23 = plVar22;
          }
        }
      }
      puVar6 = local_a8;
      param_1 = local_res8;
    } while (plVar22 != local_b8[0]);
  }
  piVar1 = (int *)param_1[4];
  cVar4 = *(char *)((longlong)*(int **)(piVar1 + 2) + 0x19);
  piVar27 = piVar1;
  piVar26 = *(int **)(piVar1 + 2);
  while (cVar4 == '\0') {
    if (piVar26[8] < local_res10[0]) {
      piVar16 = *(int **)(piVar26 + 4);
      piVar26 = piVar27;
    }
    else {
      piVar16 = *(int **)piVar26;
    }
    piVar27 = piVar26;
    piVar26 = piVar16;
    cVar4 = *(char *)((longlong)piVar16 + 0x19);
  }
  if ((piVar27 == piVar1) || (local_res10[0] < piVar27[8])) {
    local_res18 = local_res10;
    in_stack_fffffffffffffef8 = FUN_18009f6e0(param_1 + 4,local_res10[0],&local_res18);
    FUN_18009f760(param_1 + 4,&local_res18,piVar27,in_stack_fffffffffffffef8 + 0x20,
                  in_stack_fffffffffffffef8);
    piVar27 = local_res18;
  }
  plVar22 = (longlong *)**(longlong **)(piVar27 + 10);
  bVar28 = plVar22 == *(longlong **)(piVar27 + 10);
  do {
    plVar13 = param_1;
    if (bVar28) {
LAB_180116cc9:
      for (puVar8 = (undefined8 *)*puVar6; puVar8 != puVar6; puVar8 = (undefined8 *)*puVar8) {
        cVar4 = FUN_18001dbc0(2);
        uVar29 = (undefined4)((ulonglong)in_stack_fffffffffffffef8 >> 0x20);
        if (cVar4 != '\0') {
          uVar7 = FUN_18001db50();
          in_stack_fffffffffffffef8 = CONCAT44(uVar29,0xafb);
          FUN_180015b40(uVar7,2,"[%s@%d] Remove verbose connection: %d ---> %d",
                        "CTopoDataMgr::RemoveVerboseConnection",in_stack_fffffffffffffef8,
                        *(undefined4 *)(puVar8 + 2),*(undefined4 *)((longlong)puVar8 + 0x14));
        }
        uVar7 = FUN_18009e380(plVar13 + 10);
        FUN_18006ded0(uVar7,(longlong)puVar8 + 0x14);
      }
      FUN_18006f0c0(local_b8,&local_res8,*local_b8[0],local_b8[0]);
      operator_delete(local_b8[0]);
      puVar8 = (undefined8 *)*puVar6;
      *puVar6 = puVar6;
      puVar6[1] = puVar6;
      while (puVar8 != puVar6) {
        puVar2 = (undefined8 *)*puVar8;
        operator_delete(puVar8);
        puVar8 = puVar2;
      }
      operator_delete(puVar6);
      return;
    }
    local_e8 = (longlong *)0x0;
    local_e0 = 0;
    local_e8 = (longlong *)FUN_180079120(&local_e8);
    local_d8 = (int **)0x0;
    local_d0 = 0;
    local_d8 = (int **)FUN_180079120(&local_d8);
    iVar5 = FUN_180111c80(param_1,*(undefined4 *)((longlong)plVar22 + 0x1c),&local_e8);
    if (iVar5 == 0) {
      iVar5 = FUN_180112ba0(param_1,*(undefined4 *)((longlong)plVar22 + 0x1c),&local_d8);
      if (iVar5 != 0) {
        cVar4 = *(char *)((longlong)local_d8[1] + 0x19);
        plVar13 = (longlong *)local_d8[1];
        while (cVar4 == '\0') {
          FUN_18003c700(&local_d8,plVar13[2]);
          plVar23 = (longlong *)*plVar13;
          operator_delete(plVar13);
          plVar13 = plVar23;
          cVar4 = *(char *)((longlong)plVar23 + 0x19);
        }
        local_d8[1] = (int *)local_d8;
        *local_d8 = (int *)local_d8;
        local_d8[2] = (int *)local_d8;
        local_d0 = 0;
        operator_delete(local_d8);
        cVar4 = *(char *)(local_e8[1] + 0x19);
        plVar13 = (longlong *)local_e8[1];
        while (cVar4 == '\0') {
          FUN_18003c700(&local_e8,plVar13[2]);
          plVar23 = (longlong *)*plVar13;
          operator_delete(plVar13);
          plVar13 = plVar23;
          cVar4 = *(char *)((longlong)plVar23 + 0x19);
        }
        goto LAB_1801167f8;
      }
      plVar23 = (longlong *)*local_e8;
      plVar9 = local_e8;
      ppiVar24 = local_d8;
      if (plVar23 != local_e8) {
        do {
          iVar5 = *(int *)((longlong)plVar23 + 0x1c);
          local_res18 = (int *)CONCAT44(local_res18._4_4_,iVar5);
          ppiVar10 = (int **)ppiVar24[1];
          ppiVar17 = ppiVar24;
          if (*(char *)((longlong)ppiVar24[1] + 0x19) == '\0') {
            do {
              if (*(int *)((longlong)ppiVar10 + 0x1c) < iVar5) {
                ppiVar11 = (int **)ppiVar10[2];
              }
              else {
                ppiVar11 = (int **)*ppiVar10;
                ppiVar17 = ppiVar10;
              }
              ppiVar10 = ppiVar11;
            } while (*(char *)((longlong)ppiVar11 + 0x19) == '\0');
            if ((ppiVar17 == ppiVar24) || (iVar5 < *(int *)((longlong)ppiVar17 + 0x1c)))
            goto LAB_180116a91;
            local_c8 = ppiVar17;
            pppiVar12 = &local_c8;
          }
          else {
LAB_180116a91:
            local_c0 = ppiVar24;
            pppiVar12 = &local_c0;
          }
          if (*pppiVar12 == ppiVar24) {
            plVar13 = (longlong *)FUN_18009e380(param_1 + 10,&local_res18);
            plVar21 = *(longlong **)*plVar13;
            plVar9 = local_e8;
            ppiVar24 = local_d8;
            param_1 = local_res8;
            if (plVar21 != (longlong *)*plVar13) {
              do {
                plVar19 = (longlong *)plVar9[1];
                if (*(char *)((longlong)plVar19 + 0x19) == '\0') {
                  plVar18 = plVar19;
                  plVar20 = plVar9;
                  do {
                    if (*(int *)((longlong)plVar18 + 0x1c) < *(int *)((longlong)plVar21 + 0x1c)) {
                      plVar19 = (longlong *)plVar18[2];
                    }
                    else {
                      plVar19 = (longlong *)*plVar18;
                      plVar20 = plVar18;
                    }
                    plVar18 = plVar19;
                  } while (*(char *)((longlong)plVar19 + 0x19) == '\0');
                  if ((plVar20 == plVar9) ||
                     (*(int *)((longlong)plVar21 + 0x1c) < *(int *)((longlong)plVar20 + 0x1c)))
                  goto LAB_180116b0b;
                  local_90[0] = plVar20;
                  pplVar14 = local_90;
                }
                else {
LAB_180116b0b:
                  local_98 = plVar9;
                  pplVar14 = &local_98;
                }
                if (*pplVar14 == plVar9) {
                  local_res20 = local_res18._0_4_;
                  local_res24 = *(int *)((longlong)plVar21 + 0x1c);
                  lVar15 = FUN_180082b20(plVar19,puVar6,puVar6[1],&local_res20);
                  if (lVar25 == 0xaaaaaaaaaaaaaa9) {
                    std::_Xlength_error("list<T> too long");
                    goto LAB_180116cc9;
                  }
                  lVar25 = lVar25 + 1;
                  puVar6[1] = lVar15;
                  **(longlong **)(lVar15 + 8) = lVar15;
                  plVar9 = local_e8;
                  local_a0 = lVar25;
                }
                if (*(char *)((longlong)plVar21 + 0x19) == '\0') {
                  plVar19 = (longlong *)plVar21[2];
                  if (*(char *)((longlong)plVar19 + 0x19) == '\0') {
                    cVar4 = *(char *)(*plVar19 + 0x19);
                    plVar21 = plVar19;
                    plVar19 = (longlong *)*plVar19;
                    while (cVar4 == '\0') {
                      cVar4 = *(char *)(*plVar19 + 0x19);
                      plVar21 = plVar19;
                      plVar19 = (longlong *)*plVar19;
                    }
                  }
                  else {
                    cVar4 = *(char *)(plVar21[1] + 0x19);
                    plVar18 = (longlong *)plVar21[1];
                    plVar19 = plVar21;
                    while ((plVar21 = plVar18, cVar4 == '\0' && (plVar19 == (longlong *)plVar21[2]))
                          ) {
                      cVar4 = *(char *)(plVar21[1] + 0x19);
                      plVar18 = (longlong *)plVar21[1];
                      plVar19 = plVar21;
                    }
                  }
                }
                ppiVar24 = local_d8;
                param_1 = local_res8;
              } while (plVar21 != (longlong *)*plVar13);
            }
          }
          if (*(char *)((longlong)plVar23 + 0x19) == '\0') {
            plVar13 = (longlong *)plVar23[2];
            if (*(char *)((longlong)plVar13 + 0x19) == '\0') {
              cVar4 = *(char *)(*plVar13 + 0x19);
              plVar23 = plVar13;
              plVar13 = (longlong *)*plVar13;
              while (cVar4 == '\0') {
                cVar4 = *(char *)(*plVar13 + 0x19);
                plVar23 = plVar13;
                plVar13 = (longlong *)*plVar13;
              }
            }
            else {
              cVar4 = *(char *)(plVar23[1] + 0x19);
              plVar21 = (longlong *)plVar23[1];
              plVar13 = plVar23;
              while ((plVar23 = plVar21, cVar4 == '\0' && (plVar13 == (longlong *)plVar23[2]))) {
                cVar4 = *(char *)(plVar23[1] + 0x19);
                plVar21 = (longlong *)plVar23[1];
                plVar13 = plVar23;
              }
            }
          }
        } while (plVar23 != plVar9);
      }
      FUN_18006f0c0(&local_d8,local_60,*ppiVar24,ppiVar24);
      operator_delete(local_d8);
      FUN_18006f0c0(&local_e8,local_70,*local_e8,local_e8);
    }
    else {
      cVar4 = *(char *)((longlong)local_d8[1] + 0x19);
      plVar13 = (longlong *)local_d8[1];
      while (cVar4 == '\0') {
        FUN_18003c700(&local_d8,plVar13[2]);
        plVar23 = (longlong *)*plVar13;
        operator_delete(plVar13);
        plVar13 = plVar23;
        cVar4 = *(char *)((longlong)plVar23 + 0x19);
      }
      local_d8[1] = (int *)local_d8;
      *local_d8 = (int *)local_d8;
      local_d8[2] = (int *)local_d8;
      local_d0 = 0;
      operator_delete(local_d8);
      cVar4 = *(char *)(local_e8[1] + 0x19);
      plVar13 = (longlong *)local_e8[1];
      while (cVar4 == '\0') {
        FUN_18003c700(&local_e8,plVar13[2]);
        plVar23 = (longlong *)*plVar13;
        operator_delete(plVar13);
        plVar13 = plVar23;
        cVar4 = *(char *)((longlong)plVar23 + 0x19);
      }
LAB_1801167f8:
      local_e8[1] = (longlong)local_e8;
      *local_e8 = (longlong)local_e8;
      local_e8[2] = (longlong)local_e8;
      local_e0 = 0;
    }
    operator_delete(local_e8);
    if (*(char *)((longlong)plVar22 + 0x19) == '\0') {
      plVar13 = (longlong *)plVar22[2];
      if (*(char *)((longlong)plVar13 + 0x19) == '\0') {
        cVar4 = *(char *)(*plVar13 + 0x19);
        plVar22 = plVar13;
        plVar13 = (longlong *)*plVar13;
        while (cVar4 == '\0') {
          cVar4 = *(char *)(*plVar13 + 0x19);
          plVar22 = plVar13;
          plVar13 = (longlong *)*plVar13;
        }
      }
      else {
        cVar4 = *(char *)(plVar22[1] + 0x19);
        plVar23 = (longlong *)plVar22[1];
        plVar13 = plVar22;
        while ((plVar22 = plVar23, cVar4 == '\0' && (plVar13 == (longlong *)plVar22[2]))) {
          cVar4 = *(char *)(plVar22[1] + 0x19);
          plVar23 = (longlong *)plVar22[1];
          plVar13 = plVar22;
        }
      }
    }
    bVar28 = plVar22 == *(longlong **)(piVar27 + 10);
    param_1 = local_res8;
  } while( true );
}

