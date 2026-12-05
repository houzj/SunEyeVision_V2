
/* WARNING: Removing unreachable block (ram,0x000180111e1f) */
/* WARNING: Removing unreachable block (ram,0x000180111e24) */
/* WARNING: Removing unreachable block (ram,0x000180111e2d) */
/* WARNING: Removing unreachable block (ram,0x000180111e51) */
/* WARNING: Removing unreachable block (ram,0x000180111e5b) */
/* WARNING: Removing unreachable block (ram,0x000180111e60) */
/* WARNING: Removing unreachable block (ram,0x000180111e66) */
/* WARNING: Removing unreachable block (ram,0x000180111e73) */
/* WARNING: Removing unreachable block (ram,0x000180111e37) */
/* WARNING: Removing unreachable block (ram,0x000180111e43) */
/* WARNING: Removing unreachable block (ram,0x000180111e4f) */
/* WARNING: Removing unreachable block (ram,0x000180111e76) */
/* WARNING: Removing unreachable block (ram,0x000180111fbf) */
/* WARNING: Removing unreachable block (ram,0x000180111fc4) */
/* WARNING: Removing unreachable block (ram,0x000180111fcd) */
/* WARNING: Removing unreachable block (ram,0x000180111ff1) */
/* WARNING: Removing unreachable block (ram,0x000180111ffb) */
/* WARNING: Removing unreachable block (ram,0x000180112000) */
/* WARNING: Removing unreachable block (ram,0x000180112006) */
/* WARNING: Removing unreachable block (ram,0x000180112013) */
/* WARNING: Removing unreachable block (ram,0x000180111fd7) */
/* WARNING: Removing unreachable block (ram,0x000180111fe3) */
/* WARNING: Removing unreachable block (ram,0x000180111fef) */
/* WARNING: Removing unreachable block (ram,0x000180112016) */

int FUN_180111c80(longlong param_1,int param_2,undefined8 param_3)

{
  char cVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  longlong *plVar4;
  int iVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  undefined8 *local_res8;
  longlong *local_50;
  undefined8 local_48;
  undefined8 *local_40;
  undefined8 local_38;
  
  puVar2 = *(undefined8 **)(param_1 + 0xb0);
  cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
  local_res8 = puVar2;
  puVar8 = (undefined8 *)puVar2[1];
  while (cVar1 == '\0') {
    if (*(int *)(puVar8 + 4) < param_2) {
      puVar7 = (undefined8 *)puVar8[2];
      puVar8 = local_res8;
    }
    else {
      puVar7 = (undefined8 *)*puVar8;
    }
    local_res8 = puVar8;
    puVar8 = puVar7;
    cVar1 = *(char *)((longlong)puVar7 + 0x19);
  }
  if ((local_res8 == puVar2) || (param_2 < *(int *)(local_res8 + 4))) {
    local_res8 = puVar2;
  }
  if (local_res8 == *(undefined8 **)(param_1 + 0xb0)) {
    iVar5 = -0x1ffffce6;
  }
  else {
    local_50 = (longlong *)0x0;
    local_48 = 0;
    local_50 = (longlong *)FUN_180079120(&local_50);
    iVar5 = FUN_180112940(param_1,param_2,&local_50);
    if (iVar5 == 0) {
      local_40 = (undefined8 *)0x0;
      local_38 = 0;
      local_40 = (undefined8 *)FUN_180079120(&local_40);
      iVar5 = FUN_180112ba0(param_1,param_2,&local_40);
      if (iVar5 == 0) {
        plVar6 = (longlong *)*local_50;
        if (plVar6 != local_50) {
          do {
            iVar5 = FUN_1801126a0(param_1,*(undefined4 *)((longlong)plVar6 + 0x1c),&local_40,param_3
                                 );
            if (iVar5 != 0) break;
            if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
              plVar3 = (longlong *)plVar6[2];
              if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
                cVar1 = *(char *)(*plVar3 + 0x19);
                plVar6 = plVar3;
                plVar3 = (longlong *)*plVar3;
                while (cVar1 == '\0') {
                  cVar1 = *(char *)(*plVar3 + 0x19);
                  plVar6 = plVar3;
                  plVar3 = (longlong *)*plVar3;
                }
              }
              else {
                cVar1 = *(char *)(plVar6[1] + 0x19);
                plVar4 = (longlong *)plVar6[1];
                plVar3 = plVar6;
                while ((plVar6 = plVar4, cVar1 == '\0' && (plVar3 == (longlong *)plVar6[2]))) {
                  cVar1 = *(char *)(plVar6[1] + 0x19);
                  plVar4 = (longlong *)plVar6[1];
                  plVar3 = plVar6;
                }
              }
            }
          } while (plVar6 != local_50);
        }
        FUN_180071840(param_3,*local_40,local_40);
        cVar1 = *(char *)((longlong)local_40[1] + 0x19);
        plVar6 = (longlong *)local_40[1];
        while (cVar1 == '\0') {
          FUN_18003c700(&local_40,plVar6[2]);
          plVar3 = (longlong *)*plVar6;
          operator_delete(plVar6);
          plVar6 = plVar3;
          cVar1 = *(char *)((longlong)plVar3 + 0x19);
        }
        local_40[1] = local_40;
        *local_40 = local_40;
        local_40[2] = local_40;
        local_38 = 0;
        operator_delete(local_40);
        cVar1 = *(char *)(local_50[1] + 0x19);
        plVar6 = (longlong *)local_50[1];
        while (cVar1 == '\0') {
          FUN_18003c700(&local_50,plVar6[2]);
          plVar3 = (longlong *)*plVar6;
          operator_delete(plVar6);
          plVar6 = plVar3;
          cVar1 = *(char *)((longlong)plVar3 + 0x19);
        }
      }
      else {
        cVar1 = *(char *)((longlong)local_40[1] + 0x19);
        plVar6 = (longlong *)local_40[1];
        while (cVar1 == '\0') {
          FUN_18003c700(&local_40,plVar6[2]);
          plVar3 = (longlong *)*plVar6;
          operator_delete(plVar6);
          plVar6 = plVar3;
          cVar1 = *(char *)((longlong)plVar3 + 0x19);
        }
        local_40[1] = local_40;
        *local_40 = local_40;
        local_40[2] = local_40;
        local_38 = 0;
        operator_delete(local_40);
        cVar1 = *(char *)(local_50[1] + 0x19);
        plVar6 = (longlong *)local_50[1];
        while (cVar1 == '\0') {
          FUN_18003c700(&local_50,plVar6[2]);
          plVar3 = (longlong *)*plVar6;
          operator_delete(plVar6);
          plVar6 = plVar3;
          cVar1 = *(char *)((longlong)plVar3 + 0x19);
        }
      }
      local_50[1] = (longlong)local_50;
      *local_50 = (longlong)local_50;
      local_50[2] = (longlong)local_50;
      local_48 = 0;
      operator_delete(local_50);
    }
    else {
      cVar1 = *(char *)(local_50[1] + 0x19);
      plVar6 = (longlong *)local_50[1];
      while (cVar1 == '\0') {
        FUN_18003c700(&local_50,plVar6[2]);
        plVar3 = (longlong *)*plVar6;
        operator_delete(plVar6);
        plVar6 = plVar3;
        cVar1 = *(char *)((longlong)plVar3 + 0x19);
      }
      local_50[1] = (longlong)local_50;
      *local_50 = (longlong)local_50;
      local_50[2] = (longlong)local_50;
      local_48 = 0;
      operator_delete(local_50);
    }
  }
  return iVar5;
}

