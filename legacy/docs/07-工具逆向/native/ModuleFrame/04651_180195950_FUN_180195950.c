
void FUN_180195950(longlong param_1,longlong param_2)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  longlong lVar4;
  longlong lVar5;
  longlong lVar6;
  longlong lVar7;
  
  lVar7 = param_2 - param_1 >> 3;
  lVar3 = lVar7 - (param_2 - param_1 >> 0x3f) >> 1;
  if (0 < lVar3) {
    lVar6 = lVar3 * 2 + 2;
    do {
      lVar2 = *(longlong *)(param_1 + -8 + lVar3 * 8);
      lVar3 = lVar3 + -1;
      lVar6 = lVar6 + -2;
      lVar1 = lVar3;
      for (lVar5 = lVar6; lVar5 < lVar7; lVar5 = lVar5 * 2 + 2) {
        if (*(int *)(*(longlong *)(param_1 + lVar5 * 8) + 0x38) <
            *(int *)(*(longlong *)(param_1 + -8 + lVar5 * 8) + 0x38)) {
          lVar5 = lVar5 + -1;
        }
        *(undefined8 *)(param_1 + lVar1 * 8) = *(undefined8 *)(param_1 + lVar5 * 8);
        lVar1 = lVar5;
      }
      if (lVar5 == lVar7) {
        *(undefined8 *)(param_1 + lVar1 * 8) = *(undefined8 *)(param_1 + -8 + lVar7 * 8);
        lVar1 = lVar7 + -1;
      }
      while (lVar3 < lVar1) {
        lVar4 = (lVar1 + -1) / 2;
        lVar5 = *(longlong *)(param_1 + lVar4 * 8);
        if (*(int *)(lVar2 + 0x38) <= *(int *)(lVar5 + 0x38)) break;
        *(longlong *)(param_1 + lVar1 * 8) = lVar5;
        lVar1 = lVar4;
      }
      *(longlong *)(param_1 + lVar1 * 8) = lVar2;
    } while (0 < lVar3);
  }
  return;
}

