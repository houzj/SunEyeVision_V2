
void FUN_1801956d0(longlong param_1,longlong *param_2)

{
  undefined4 uVar1;
  longlong lVar2;
  int *piVar3;
  undefined8 *puVar4;
  int iVar5;
  undefined8 uVar6;
  longlong lVar7;
  longlong lVar8;
  longlong lVar9;
  longlong local_58;
  undefined8 local_50;
  int *local_48;
  undefined4 local_40;
  undefined8 local_38;
  
  local_38 = 0xfffffffffffffffe;
  lVar7 = 0;
  local_40 = 0;
  local_58 = *param_2;
  local_50 = 0;
  local_48 = (int *)0x0;
  iVar5 = *(int *)(param_1 + 8);
  if (iVar5 != 0) {
    lVar2 = *(longlong *)(param_1 + 0x10);
    uVar6 = FUN_1801a3d40(&local_58,iVar5);
    FUN_180168490(&local_58,uVar6,lVar2 + 8,iVar5,*local_48 - (int)local_50);
    iVar5 = (int)local_50 + iVar5;
    local_50 = CONCAT44(local_50._4_4_,iVar5);
    if (*local_48 < iVar5) {
      *local_48 = iVar5;
    }
  }
  iVar5 = *(int *)(param_1 + 8);
  if (0 < iVar5) {
    lVar2 = *(longlong *)(param_1 + 0x10);
    lVar8 = lVar7;
    do {
      (**(code **)(**(longlong **)(lVar2 + 8 + lVar8 * 8) + 0x30))();
      lVar8 = lVar8 + 1;
    } while (lVar8 < iVar5);
    *(undefined4 *)(param_1 + 8) = 0;
  }
  iVar5 = (int)param_2[1];
  if (iVar5 != 0) {
    lVar2 = param_2[2];
    uVar6 = FUN_1801a3d40(param_1,iVar5);
    FUN_180168490(param_1,uVar6,lVar2 + 8,iVar5,**(int **)(param_1 + 0x10) - *(int *)(param_1 + 8));
    *(int *)(param_1 + 8) = *(int *)(param_1 + 8) + iVar5;
    if (**(int **)(param_1 + 0x10) < *(int *)(param_1 + 8)) {
      **(int **)(param_1 + 0x10) = *(int *)(param_1 + 8);
    }
  }
  lVar2 = param_2[1];
  if (0 < (int)lVar2) {
    lVar8 = param_2[2];
    lVar9 = lVar7;
    do {
      (**(code **)(**(longlong **)(lVar8 + 8 + lVar9 * 8) + 0x30))();
      lVar9 = lVar9 + 1;
    } while (lVar9 < (int)lVar2);
    *(undefined4 *)(param_2 + 1) = 0;
  }
  piVar3 = (int *)param_2[2];
  param_2[2] = (longlong)local_48;
  lVar2 = param_2[1];
  *(int *)(param_2 + 1) = (int)local_50;
  uVar1 = *(undefined4 *)((longlong)param_2 + 0xc);
  *(undefined4 *)((longlong)param_2 + 0xc) = local_50._4_4_;
  local_50 = CONCAT44(uVar1,(int)lVar2);
  if ((piVar3 != (int *)0x0) && (local_58 == 0)) {
    iVar5 = *piVar3;
    local_48 = piVar3;
    if (0 < (longlong)iVar5) {
      do {
        puVar4 = *(undefined8 **)(piVar3 + lVar7 * 2 + 2);
        if (puVar4 != (undefined8 *)0x0) {
          (**(code **)*puVar4)(puVar4,1);
        }
        lVar7 = lVar7 + 1;
      } while (lVar7 < iVar5);
    }
    operator_delete__(local_48);
  }
  return;
}

