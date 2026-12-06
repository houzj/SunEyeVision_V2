
void FUN_18003a830(longlong param_1,longlong param_2)

{
  longlong lVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  longlong lVar4;
  longlong lVar5;
  longlong lVar6;
  longlong lVar7;
  
  lVar7 = param_2 - param_1 >> 3;
  lVar4 = lVar7 - (param_2 - param_1 >> 0x3f) >> 1;
  if (0 < lVar4) {
    lVar6 = lVar4 * 2 + 2;
    do {
      uVar2 = *(ulonglong *)(param_1 + -8 + lVar4 * 8);
      lVar4 = lVar4 + -1;
      lVar6 = lVar6 + -2;
      lVar1 = lVar4;
      for (lVar5 = lVar6; lVar5 < lVar7; lVar5 = lVar5 * 2 + 2) {
        if (*(ulonglong *)(param_1 + -8 + lVar5 * 8) < *(ulonglong *)(param_1 + lVar5 * 8)) {
          lVar5 = lVar5 + -1;
        }
        *(undefined8 *)(param_1 + lVar1 * 8) = *(undefined8 *)(param_1 + lVar5 * 8);
        lVar1 = lVar5;
      }
      if (lVar5 == lVar7) {
        *(undefined8 *)(param_1 + lVar1 * 8) = *(undefined8 *)(param_1 + -8 + lVar7 * 8);
        lVar1 = lVar7 + -1;
      }
      while (lVar4 < lVar1) {
        lVar5 = (lVar1 + -1) / 2;
        uVar3 = *(ulonglong *)(param_1 + lVar5 * 8);
        if (uVar3 <= uVar2) break;
        *(ulonglong *)(param_1 + lVar1 * 8) = uVar3;
        lVar1 = lVar5;
      }
      *(ulonglong *)(param_1 + lVar1 * 8) = uVar2;
    } while (0 < lVar4);
  }
  return;
}

