
void FUN_1800033c0(undefined1 *param_1)

{
  undefined1 *puVar1;
  longlong lVar2;
  ulonglong uVar3;
  longlong lVar4;
  undefined1 uVar5;
  uint uVar6;
  undefined1 uVar7;
  undefined1 *puVar8;
  longlong lVar9;
  undefined1 auStackX_10 [8];
  
  uVar6 = 1;
  lVar9 = 3;
  do {
    param_1 = param_1 + 1;
    lVar4 = 0;
    puVar8 = param_1;
    do {
      uVar5 = *puVar8;
      lVar2 = lVar4 + 1;
      puVar8 = puVar8 + 4;
      auStackX_10[lVar4] = uVar5;
      lVar4 = lVar2;
    } while (lVar2 < 4);
    if (0 < (int)uVar6) {
      uVar3 = (ulonglong)uVar6;
      do {
        uVar5 = auStackX_10[0];
        auStackX_10[0] = auStackX_10[1];
        uVar7 = auStackX_10[3];
        auStackX_10[1] = auStackX_10[2];
        uVar3 = uVar3 - 1;
        auStackX_10[2] = uVar7;
        auStackX_10[3] = uVar5;
      } while (uVar3 != 0);
    }
    lVar4 = 0;
    puVar8 = param_1;
    do {
      puVar1 = auStackX_10 + lVar4;
      lVar4 = lVar4 + 1;
      *puVar8 = *puVar1;
      puVar8 = puVar8 + 4;
    } while (lVar4 < 4);
    uVar6 = uVar6 + 1;
    lVar9 = lVar9 + -1;
  } while (lVar9 != 0);
  return;
}

