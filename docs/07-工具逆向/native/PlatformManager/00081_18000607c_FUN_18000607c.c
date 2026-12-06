
undefined8 FUN_18000607c(uint param_1,undefined1 *param_2,uint *param_3)

{
  ulonglong uVar1;
  undefined8 uVar2;
  uint uVar3;
  int iVar4;
  uint uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  uint uStackX_8;
  
  uVar6 = (ulonglong)param_1;
  uVar2 = func_0x000180006bf8();
  if ((int)uVar2 != 0) {
    return uVar2;
  }
  if (*param_3 < uStackX_8) {
    *param_3 = uStackX_8;
    return 6;
  }
  iVar4 = 0;
  uVar7 = uVar6;
  if (param_1 != 0) {
    do {
      iVar4 = iVar4 + 1;
      uVar1 = uVar7 >> 8;
      uVar7 = uVar7 >> 8;
    } while ((int)uVar1 != 0);
    if (iVar4 != 0) goto code_r0x0001800060d3;
  }
  iVar4 = 1;
code_r0x0001800060d3:
  uVar5 = iVar4 + (uint)((param_1 >> (iVar4 * 8 - 1U & 0x1f) & 1) != 0);
  uVar3 = 0;
  if (uVar5 < 5) {
    for (; uVar3 < 4 - uVar5; uVar3 = uVar3 + 1) {
      uVar6 = (ulonglong)(uint)((int)uVar6 << 8);
    }
  }
  uVar3 = 2;
  *param_2 = 2;
  param_2[1] = (char)uVar5;
  if (uVar5 == 5) {
    uVar3 = 3;
    param_2[2] = 0;
    uVar5 = 4;
  }
  if (uVar5 != 0) {
    param_2 = param_2 + (int)uVar3;
    uVar7 = (ulonglong)uVar5;
    uVar3 = uVar3 + uVar5;
    do {
      *param_2 = (char)(uVar6 >> 0x18);
      param_2 = param_2 + 1;
      uVar7 = uVar7 - 1;
      uVar6 = (ulonglong)(uint)((int)uVar6 << 8);
    } while (uVar7 != 0);
  }
  *param_3 = uVar3;
  return 0;
}

