
void FUN_180195be0(undefined8 *param_1,longlong param_2)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  longlong lVar4;
  longlong lVar5;
  bool bVar6;
  
  lVar1 = *(longlong *)(param_2 + -8);
  *(undefined8 *)(param_2 + -8) = *param_1;
  lVar2 = 2;
  lVar3 = 0;
  lVar5 = (param_2 - (longlong)param_1) + -8 >> 3;
  bVar6 = lVar5 == 2;
  lVar4 = lVar3;
  if (2 < lVar5) {
    do {
      lVar3 = lVar2;
      if (*(int *)(param_1[lVar2] + 0x38) < *(int *)(param_1[lVar2 + -1] + 0x38)) {
        lVar3 = lVar2 + -1;
      }
      param_1[lVar4] = param_1[lVar3];
      lVar2 = lVar3 * 2 + 2;
      bVar6 = lVar2 == lVar5;
      lVar4 = lVar3;
    } while (lVar2 < lVar5);
  }
  if (bVar6) {
    param_1[lVar3] = param_1[lVar5 + -1];
    lVar3 = lVar5 + -1;
  }
  while (0 < lVar3) {
    lVar2 = (lVar3 + -1) / 2;
    if (*(int *)(lVar1 + 0x38) <= *(int *)(param_1[lVar2] + 0x38)) break;
    param_1[lVar3] = param_1[lVar2];
    lVar3 = lVar2;
  }
  param_1[lVar3] = lVar1;
  return;
}

