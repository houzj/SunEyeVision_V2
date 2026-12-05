
void FUN_1801ccfb0(undefined8 *param_1,longlong param_2,undefined8 *param_3)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong lVar4;
  longlong lVar5;
  longlong lVar6;
  undefined8 *puVar7;
  longlong lVar8;
  undefined8 *puVar9;
  longlong lVar10;
  
  lVar6 = (longlong)param_3 - (longlong)param_1 >> 3;
  lVar8 = param_2 - (longlong)param_1 >> 3;
  lVar10 = lVar6;
  lVar4 = lVar8;
  while (lVar4 != 0) {
    lVar5 = lVar10 % lVar4;
    lVar10 = lVar4;
    lVar4 = lVar5;
  }
  if ((lVar10 < lVar6) && (0 < lVar10)) {
    puVar7 = param_1 + lVar10;
    do {
      puVar3 = puVar7 + lVar8;
      puVar9 = puVar7;
      if (puVar7 + lVar8 == param_3) {
        puVar3 = param_1;
      }
      do {
        puVar2 = puVar3;
        uVar1 = *puVar9;
        *puVar9 = *puVar2;
        *puVar2 = uVar1;
        lVar4 = (longlong)param_3 - (longlong)puVar2 >> 3;
        if (lVar8 < lVar4) {
          puVar3 = puVar2 + lVar8;
        }
        else {
          puVar3 = param_1 + (lVar8 - lVar4);
        }
        puVar9 = puVar2;
      } while (puVar3 != puVar7);
      lVar10 = lVar10 + -1;
      puVar7 = puVar7 + -1;
    } while (0 < lVar10);
  }
  return;
}

