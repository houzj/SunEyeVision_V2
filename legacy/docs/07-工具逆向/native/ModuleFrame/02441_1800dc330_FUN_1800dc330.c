
void FUN_1800dc330(longlong param_1,longlong param_2,longlong param_3)

{
  undefined8 uVar1;
  longlong lVar2;
  longlong lVar3;
  longlong lVar4;
  longlong lVar5;
  longlong lVar6;
  longlong lVar7;
  
  lVar6 = param_3 - param_1 >> 5;
  lVar4 = param_2 - param_1 >> 5;
  lVar7 = lVar6;
  lVar5 = lVar4;
  while (lVar5 != 0) {
    lVar2 = lVar7 % lVar5;
    lVar7 = lVar5;
    lVar5 = lVar2;
  }
  if ((lVar7 < lVar6) && (0 < lVar7)) {
    lVar5 = lVar7 * 0x20 + param_1;
    do {
      lVar6 = lVar5 + lVar4 * 0x20;
      lVar2 = lVar5;
      if (lVar6 == param_3) {
        lVar6 = param_1;
      }
      do {
        lVar3 = lVar6;
        if (lVar2 != lVar3) {
          FUN_1800dc4e0(lVar2,lVar3);
          uVar1 = *(undefined8 *)(lVar2 + 0x10);
          *(undefined8 *)(lVar2 + 0x10) = *(undefined8 *)(lVar3 + 0x10);
          *(undefined8 *)(lVar3 + 0x10) = uVar1;
          uVar1 = *(undefined8 *)(lVar2 + 0x18);
          *(undefined8 *)(lVar2 + 0x18) = *(undefined8 *)(lVar3 + 0x18);
          *(undefined8 *)(lVar3 + 0x18) = uVar1;
        }
        lVar6 = param_3 - lVar3 >> 5;
        if (lVar4 < lVar6) {
          lVar6 = lVar3 + lVar4 * 0x20;
        }
        else {
          lVar6 = (lVar4 - lVar6) * 0x20 + param_1;
        }
        lVar2 = lVar3;
      } while (lVar6 != lVar5);
      lVar7 = lVar7 + -1;
      lVar5 = lVar5 + -0x20;
    } while (0 < lVar7);
  }
  return;
}

