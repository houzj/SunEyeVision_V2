
undefined4
FUN_180005ba4(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
             undefined8 param_5)

{
  undefined4 uVar1;
  longlong lVar2;
  int iVar3;
  int *piVar4;
  undefined8 *puVar5;
  int iVar6;
  undefined8 *puVar7;
  undefined4 uVar8;
  undefined8 uVar9;
  bool bVar10;
  undefined8 uStackX_18;
  undefined8 uStackX_20;
  
  piVar4 = (int *)&uStackX_18;
  uStackX_18._0_4_ = (int)param_3;
  iVar6 = 0;
  uVar1 = 0x10;
  if ((int)uStackX_18 != 0) {
    bVar10 = (int)uStackX_18 == 0;
    do {
      if (bVar10 || (int)uStackX_18 < 0) {
        return 0x10;
      }
      if ((0xb < (int)uStackX_18) && (2 < (int)uStackX_18 - 0xdU)) {
        return 0x10;
      }
      piVar4 = piVar4 + 6;
      iVar6 = iVar6 + 1;
      uStackX_18._0_4_ = *piVar4;
      bVar10 = (int)uStackX_18 == 0;
    } while (!bVar10);
  }
  if (iVar6 == 0) {
    uVar1 = 2;
  }
  else {
    uStackX_18 = param_3;
    uStackX_20 = param_4;
    lVar2 = func_0x0001807466ac(0x38,iVar6);
    if (lVar2 == 0) {
      uVar1 = 0xd;
    }
    else {
      iVar6 = 0;
      puVar5 = &param_5;
      bVar10 = (int)uStackX_18 == 0;
      if (!bVar10) {
        puVar7 = (undefined8 *)(lVar2 + 8);
        uVar9 = param_5;
        iVar3 = (int)uStackX_18;
        uVar8 = (undefined4)uStackX_20;
        do {
          if ((bVar10 || iVar3 < 0) || ((0xb < iVar3 && (2 < iVar3 - 0xdU))))
          goto code_r0x000180005ca8;
          *(int *)(puVar7 + -1) = iVar3;
          *(undefined4 *)(puVar7 + 1) = uVar8;
          *puVar7 = uVar9;
          iVar3 = *(int *)(puVar5 + 1);
          uVar8 = *(undefined4 *)(puVar5 + 2);
          puVar5 = puVar5 + 3;
          uVar9 = *puVar5;
          iVar6 = iVar6 + 1;
          puVar7 = puVar7 + 7;
          bVar10 = iVar3 == 0;
        } while (!bVar10);
      }
      uVar1 = FUN_1800056f4(lVar2,iVar6,param_1,param_2,0xd);
code_r0x000180005ca8:
      func_0x00018074608e(lVar2);
    }
  }
  return uVar1;
}

