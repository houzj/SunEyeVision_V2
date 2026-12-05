
void FUN_18017cb20(longlong *param_1,longlong param_2)

{
  int iVar1;
  longlong lVar2;
  int *piVar3;
  undefined8 uVar4;
  longlong lVar5;
  void *pvVar6;
  ulonglong uVar7;
  uint uVar8;
  ulonglong uVar9;
  
  lVar2 = *param_1;
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 1;
  lVar5 = *(longlong *)(param_2 + 0x18);
  if (lVar5 == DAT_1802b15e8) {
    FUN_180001ac0(param_2 + 0x18);
  }
  else if (lVar5 != lVar2) {
    FUN_180006470(lVar5,lVar2,0,0xffffffffffffffff,0xfffffffffffffffe);
  }
  uVar7 = 0;
  uVar9 = uVar7;
  if (0 < *(int *)((longlong)param_1 + 0x2c)) {
    do {
      piVar3 = *(int **)(param_2 + 0x30);
      if (piVar3 == (int *)0x0) {
LAB_18017cba5:
        FUN_1801a3ee0(param_2 + 0x20,*(int *)(param_2 + 0x2c) + 1);
LAB_18017cbb3:
        **(int **)(param_2 + 0x30) = **(int **)(param_2 + 0x30) + 1;
        uVar4 = FUN_180187700(0,*(undefined8 *)(param_2 + 0x20));
        *(undefined8 *)(*(longlong *)(param_2 + 0x30) + 8 + (longlong)*(int *)(param_2 + 0x28) * 8)
             = uVar4;
        *(int *)(param_2 + 0x28) = *(int *)(param_2 + 0x28) + 1;
      }
      else {
        iVar1 = *(int *)(param_2 + 0x28);
        if (*piVar3 <= iVar1) {
          if (*piVar3 == *(int *)(param_2 + 0x2c)) goto LAB_18017cba5;
          goto LAB_18017cbb3;
        }
        uVar4 = *(undefined8 *)(piVar3 + (longlong)iVar1 * 2 + 2);
        *(int *)(param_2 + 0x28) = iVar1 + 1;
      }
      FUN_18017cc60(param_1[6] + (longlong)(int)uVar9 * 0x28,uVar4);
      uVar8 = (int)uVar9 + 1;
      uVar9 = (ulonglong)uVar8;
    } while ((int)uVar8 < *(int *)((longlong)param_1 + 0x2c));
  }
  lVar2 = param_1[4];
  lVar5 = FUN_1801c6e70();
  if (lVar2 != lVar5) {
    lVar2 = param_1[4];
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 4;
    if (*(longlong *)(param_2 + 0x38) == 0) {
      pvVar6 = operator_new(0x50);
      if (pvVar6 != (void *)0x0) {
        uVar7 = FUN_1801b50c0(pvVar6);
      }
      *(ulonglong *)(param_2 + 0x38) = uVar7;
    }
    FUN_1801b9230(*(undefined8 *)(param_2 + 0x38),lVar2);
  }
  return;
}

