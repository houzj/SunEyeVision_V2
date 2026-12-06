
void FUN_1806cede0(longlong *param_1,longlong param_2)

{
  int iVar1;
  longlong lVar2;
  int *piVar3;
  undefined8 uVar4;
  longlong lVar5;
  ulonglong uVar6;
  uint uVar7;
  ulonglong uVar8;
  
  lVar2 = *param_1;
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 1;
  lVar5 = *(longlong *)(param_2 + 0x18);
  if (lVar5 == lRam000000018085ce30) {
    FUN_180571410(param_2 + 0x18);
  }
  else if (lVar5 != lVar2) {
    FUN_180577f30(lVar5,lVar2,0,0xffffffffffffffff,0xfffffffffffffffe);
  }
  uVar6 = 0;
  uVar8 = uVar6;
  if (0 < *(int *)((longlong)param_1 + 0x2c)) {
    do {
      piVar3 = *(int **)(param_2 + 0x30);
      if (piVar3 == (int *)0x0) {
code_r0x0001806cee65:
        func_0x0001806f5760(param_2 + 0x20,*(int *)(param_2 + 0x2c) + 1);
code_r0x0001806cee73:
        **(int **)(param_2 + 0x30) = **(int **)(param_2 + 0x30) + 1;
        uVar4 = func_0x0001806d99c0(0,*(undefined8 *)(param_2 + 0x20));
        *(undefined8 *)(*(longlong *)(param_2 + 0x30) + 8 + (longlong)*(int *)(param_2 + 0x28) * 8)
             = uVar4;
        *(int *)(param_2 + 0x28) = *(int *)(param_2 + 0x28) + 1;
      }
      else {
        iVar1 = *(int *)(param_2 + 0x28);
        if (*piVar3 <= iVar1) {
          if (*piVar3 == *(int *)(param_2 + 0x2c)) goto code_r0x0001806cee65;
          goto code_r0x0001806cee73;
        }
        uVar4 = *(undefined8 *)(piVar3 + (longlong)iVar1 * 2 + 2);
        *(int *)(param_2 + 0x28) = iVar1 + 1;
      }
      FUN_1806cef20(param_1[6] + (longlong)(int)uVar8 * 0x28,uVar4);
      uVar7 = (int)uVar8 + 1;
      uVar8 = (ulonglong)uVar7;
    } while ((int)uVar7 < *(int *)((longlong)param_1 + 0x2c));
  }
  lVar2 = param_1[4];
  lVar5 = FUN_1807189e0();
  if (lVar2 != lVar5) {
    lVar2 = param_1[4];
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 4;
    if (*(longlong *)(param_2 + 0x38) == 0) {
      lVar5 = func_0x000180745d1e(0x50);
      if (lVar5 != 0) {
        uVar6 = FUN_180706af0(lVar5);
      }
      *(ulonglong *)(param_2 + 0x38) = uVar6;
    }
    FUN_18070aca0(*(undefined8 *)(param_2 + 0x38),lVar2);
  }
  return;
}

