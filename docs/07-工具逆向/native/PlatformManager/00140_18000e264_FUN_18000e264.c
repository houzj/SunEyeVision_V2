
undefined8 FUN_18000e264(int *param_1,int *param_2)

{
  int iVar1;
  undefined8 uVar2;
  uint uVar3;
  uint uVar4;
  ulonglong uVar5;
  uint *puVar6;
  uint *puVar7;
  
  uVar3 = 0;
  if ((param_2[1] < *param_1) && (uVar2 = FUN_18000f0e4(param_2), (int)uVar2 != 0)) {
    return uVar2;
  }
  uVar5 = (ulonglong)*param_1;
  iVar1 = *param_2;
  *param_2 = *param_1;
  puVar6 = (uint *)(*(longlong *)(param_1 + 4) + -4 + uVar5 * 4);
  puVar7 = (uint *)(*(longlong *)(param_2 + 4) + -4 + uVar5 * 4);
  while (uVar4 = (int)uVar5 - 1, uVar5 = (ulonglong)uVar4, -1 < (int)uVar4) {
    uVar4 = uVar3 << 0x1b;
    uVar3 = *puVar6 & 1;
    *puVar7 = *puVar6 >> 1 | uVar4;
    puVar7 = puVar7 + -1;
    puVar6 = puVar6 + -1;
  }
  if (*param_2 < iVar1) {
    func_0x000180746610(*(longlong *)(param_2 + 4) + (longlong)*param_2 * 4,0,
                        (ulonglong)(uint)(iVar1 - *param_2) << 2);
  }
  param_2[2] = param_1[2];
  func_0x00018000db28(param_2);
  return 0;
}

