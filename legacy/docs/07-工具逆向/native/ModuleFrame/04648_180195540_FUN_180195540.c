
void FUN_180195540(longlong param_1,undefined8 *param_2)

{
  undefined4 uVar1;
  undefined4 uVar2;
  longlong lVar3;
  int iVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong lVar7;
  longlong lVar8;
  undefined8 local_48;
  undefined8 local_40;
  int *local_38;
  undefined4 local_30;
  undefined8 local_28;
  
  local_28 = 0xfffffffffffffffe;
  lVar8 = 0;
  local_30 = 0;
  local_48 = *param_2;
  local_40 = 0;
  local_38 = (int *)0x0;
  iVar4 = *(int *)(param_1 + 8);
  if (iVar4 != 0) {
    lVar3 = *(longlong *)(param_1 + 0x10);
    uVar5 = FUN_1801a3d40(&local_48,iVar4);
    FUN_180194c60(&local_48,uVar5,lVar3 + 8,iVar4,*local_38 - (int)local_40);
    iVar4 = (int)local_40 + iVar4;
    local_40 = CONCAT44(local_40._4_4_,iVar4);
    if (*local_38 < iVar4) {
      *local_38 = iVar4;
    }
  }
  iVar4 = *(int *)(param_1 + 8);
  if (0 < iVar4) {
    lVar3 = *(longlong *)(param_1 + 0x10);
    lVar7 = lVar8;
    do {
      puVar6 = *(undefined8 **)(lVar3 + 8 + lVar7 * 8);
      puVar6[2] = 0;
      if (0xf < (ulonglong)puVar6[3]) {
        puVar6 = (undefined8 *)*puVar6;
      }
      *(undefined1 *)puVar6 = 0;
      lVar7 = lVar7 + 1;
    } while (lVar7 < iVar4);
    *(undefined4 *)(param_1 + 8) = 0;
  }
  iVar4 = *(int *)(param_2 + 1);
  if (iVar4 != 0) {
    lVar3 = param_2[2];
    uVar5 = FUN_1801a3d40(param_1,iVar4);
    FUN_180194c60(param_1,uVar5,lVar3 + 8,iVar4,**(int **)(param_1 + 0x10) - *(int *)(param_1 + 8));
    *(int *)(param_1 + 8) = *(int *)(param_1 + 8) + iVar4;
    if (**(int **)(param_1 + 0x10) < *(int *)(param_1 + 8)) {
      **(int **)(param_1 + 0x10) = *(int *)(param_1 + 8);
    }
  }
  iVar4 = *(int *)(param_2 + 1);
  if (0 < iVar4) {
    lVar3 = param_2[2];
    do {
      puVar6 = *(undefined8 **)(lVar3 + 8 + lVar8 * 8);
      puVar6[2] = 0;
      if (0xf < (ulonglong)puVar6[3]) {
        puVar6 = (undefined8 *)*puVar6;
      }
      *(undefined1 *)puVar6 = 0;
      lVar8 = lVar8 + 1;
    } while (lVar8 < iVar4);
    *(undefined4 *)(param_2 + 1) = 0;
  }
  uVar5 = param_2[2];
  param_2[2] = local_38;
  uVar1 = *(undefined4 *)(param_2 + 1);
  *(int *)(param_2 + 1) = (int)local_40;
  uVar2 = *(undefined4 *)((longlong)param_2 + 0xc);
  *(undefined4 *)((longlong)param_2 + 0xc) = local_40._4_4_;
  local_40 = CONCAT44(uVar2,uVar1);
  local_38 = (int *)uVar5;
  FUN_180194ab0(&local_48);
  return;
}

