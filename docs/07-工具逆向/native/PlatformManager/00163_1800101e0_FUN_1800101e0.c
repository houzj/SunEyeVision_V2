
undefined8 FUN_1800101e0(int *param_1,int *param_2)

{
  int iVar1;
  uint uVar2;
  undefined8 uVar3;
  uint *puVar4;
  uint *puVar5;
  int iVar6;
  uint uVar7;
  
  if ((param_2[1] < *param_1 + 1) && (uVar3 = FUN_18000f0e4(param_2), (int)uVar3 != 0)) {
    return uVar3;
  }
  iVar1 = *param_2;
  puVar4 = *(uint **)(param_2 + 4);
  *param_2 = *param_1;
  puVar5 = *(uint **)(param_1 + 4);
  iVar6 = 0;
  uVar7 = 0;
  if (0 < *param_1) {
    do {
      uVar2 = *puVar5;
      iVar6 = iVar6 + 1;
      puVar5 = puVar5 + 1;
      *puVar4 = uVar2 * 2 & 0xfffffff | uVar7;
      puVar4 = puVar4 + 1;
      uVar7 = uVar2 >> 0x1b;
    } while (iVar6 < *param_1);
    if (uVar2 >> 0x1b != 0) {
      *puVar4 = 1;
      *param_2 = *param_2 + 1;
    }
  }
  if (*param_2 < iVar1) {
    func_0x000180746610(*(longlong *)(param_2 + 4) + (longlong)*param_2 * 4,0,
                        (ulonglong)(uint)(iVar1 - *param_2) << 2);
  }
  param_2[2] = param_1[2];
  return 0;
}

