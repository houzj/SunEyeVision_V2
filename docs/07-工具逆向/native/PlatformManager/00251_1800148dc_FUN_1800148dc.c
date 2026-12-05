
undefined8 FUN_1800148dc(longlong *param_1,undefined8 param_2)

{
  uint uVar1;
  int iVar2;
  longlong lVar3;
  undefined8 uVar4;
  ulonglong uVar5;
  longlong lVar6;
  longlong lVar7;
  longlong lVar8;
  ulonglong uVar9;
  
  lVar3 = func_0x000180014748(param_2);
  uVar1 = func_0x000180014760(lVar3);
  lVar6 = lVar3 + (ulonglong)uVar1;
  iVar2 = func_0x0001800146b4(lVar3);
  if (iVar2 == 0) {
    uVar4 = 0xffffffff;
  }
  else {
    *param_1 = lVar3;
    uVar1 = func_0x000180014760(lVar6);
    param_1[1] = lVar6;
    lVar6 = lVar6 + (ulonglong)uVar1;
    uVar1 = func_0x000180014760(lVar6);
    lVar7 = lVar6 + (ulonglong)uVar1;
    FUN_180014878(param_1 + 2,lVar6);
    uVar1 = func_0x000180014760(lVar7);
    lVar8 = lVar7 + (ulonglong)uVar1;
    lVar6 = FUN_1800147d8(lVar7);
    param_1[4] = lVar6;
    uVar1 = func_0x000180014760(lVar8);
    lVar7 = lVar8 + (ulonglong)uVar1;
    FUN_180014878(param_1 + 5,lVar8);
    uVar1 = func_0x000180014760(lVar7);
    lVar8 = lVar7 + (ulonglong)uVar1;
    lVar6 = FUN_1800147d8(lVar7);
    param_1[8] = lVar7;
    param_1[7] = lVar6;
    uVar1 = func_0x000180014760(lVar8);
    uVar9 = lVar8 + (ulonglong)uVar1;
    FUN_18001480c(param_1 + 9,lVar8);
    uVar5 = func_0x000180014700(param_2);
    if (uVar9 < (uVar5 & 0xffffffff) + lVar3) {
      iVar2 = func_0x0001800146e4(uVar9);
      if (iVar2 != 0) {
        param_1[0xc] = uVar9;
        func_0x000180014760(uVar9);
      }
    }
    uVar4 = 0;
  }
  return uVar4;
}

