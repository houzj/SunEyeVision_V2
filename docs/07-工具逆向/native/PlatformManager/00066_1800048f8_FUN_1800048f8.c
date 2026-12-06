
undefined4
FUN_1800048f8(undefined8 param_1,undefined4 param_2,undefined8 param_3,undefined8 param_4,
             undefined8 param_5)

{
  undefined4 uVar1;
  longlong lVar2;
  int *piVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  int iVar6;
  int iVar7;
  undefined4 uVar8;
  undefined8 uVar9;
  undefined8 uStackX_18;
  undefined8 uStackX_20;
  
  piVar3 = (int *)&uStackX_18;
  iVar6 = 0;
  uVar1 = 0x10;
  uStackX_18._0_4_ = (int)param_3;
  while ((int)uStackX_18 != 0) {
    if (0xe < (int)uStackX_18 - 1U) {
      return 0x10;
    }
    piVar3 = piVar3 + 6;
    iVar6 = iVar6 + 1;
    uStackX_18._0_4_ = *piVar3;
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
      puVar4 = &param_5;
      if ((int)uStackX_18 != 0) {
        puVar5 = (undefined8 *)(lVar2 + 8);
        uVar9 = param_5;
        iVar7 = (int)uStackX_18;
        uVar8 = (undefined4)uStackX_20;
        do {
          if (0xe < iVar7 - 1U) goto code_r0x0001800049e5;
          *(int *)(puVar5 + -1) = iVar7;
          *(undefined4 *)(puVar5 + 1) = uVar8;
          *puVar5 = uVar9;
          iVar7 = *(int *)(puVar4 + 1);
          uVar8 = *(undefined4 *)(puVar4 + 2);
          puVar4 = puVar4 + 3;
          uVar9 = *puVar4;
          iVar6 = iVar6 + 1;
          puVar5 = puVar5 + 7;
        } while (iVar7 != 0);
      }
      uVar1 = FUN_1800043f0(param_1,param_2,lVar2,iVar6,1);
code_r0x0001800049e5:
      func_0x00018074608e(lVar2);
    }
  }
  return uVar1;
}

