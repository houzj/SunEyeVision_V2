
void FUN_1806b9f10(longlong param_1,longlong *param_2)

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
  longlong lStack_58;
  undefined8 uStack_50;
  int *piStack_48;
  undefined4 uStack_40;
  undefined8 uStack_38;
  
  uStack_38 = 0xfffffffffffffffe;
  lVar7 = 0;
  uStack_40 = 0;
  lStack_58 = *param_2;
  uStack_50 = 0;
  piStack_48 = (int *)0x0;
  iVar5 = *(int *)(param_1 + 8);
  if (iVar5 != 0) {
    lVar2 = *(longlong *)(param_1 + 0x10);
    uVar6 = FUN_1806f55c0(&lStack_58,iVar5);
    FUN_1806e6660(&lStack_58,uVar6,lVar2 + 8,iVar5,*piStack_48 - (int)uStack_50);
    iVar5 = (int)uStack_50 + iVar5;
    uStack_50 = CONCAT44(uStack_50._4_4_,iVar5);
    if (*piStack_48 < iVar5) {
      *piStack_48 = iVar5;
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
    uVar6 = FUN_1806f55c0(param_1,iVar5);
    FUN_1806e6660(param_1,uVar6,lVar2 + 8,iVar5,**(int **)(param_1 + 0x10) - *(int *)(param_1 + 8));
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
  param_2[2] = (longlong)piStack_48;
  lVar2 = param_2[1];
  *(int *)(param_2 + 1) = (int)uStack_50;
  uVar1 = *(undefined4 *)((longlong)param_2 + 0xc);
  *(undefined4 *)((longlong)param_2 + 0xc) = uStack_50._4_4_;
  uStack_50 = CONCAT44(uVar1,(int)lVar2);
  if ((piVar3 != (int *)0x0) && (lStack_58 == 0)) {
    iVar5 = *piVar3;
    piStack_48 = piVar3;
    if (0 < (longlong)iVar5) {
      do {
        puVar4 = *(undefined8 **)(piVar3 + lVar7 * 2 + 2);
        if (puVar4 != (undefined8 *)0x0) {
          (**(code **)*puVar4)(puVar4,1);
        }
        lVar7 = lVar7 + 1;
      } while (lVar7 < iVar5);
    }
    func_0x000180745ca0(piStack_48);
  }
  return;
}

