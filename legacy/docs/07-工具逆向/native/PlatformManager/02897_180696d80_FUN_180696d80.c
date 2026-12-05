
uint * FUN_180696d80(uint *param_1,ulonglong *param_2,ulonglong *param_3,undefined8 param_4)

{
  ulonglong *puVar1;
  uint uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  uint uVar6;
  ulonglong uStack_30;
  ulonglong uStack_20;
  
  uVar3 = *param_3;
  uStack_20 = (ulonglong)(uint)param_3[1];
  uVar4 = *param_2;
  uStack_30 = (ulonglong)(uint)param_2[1];
  uVar2 = param_1[1];
  if (uVar2 <= *param_1) {
    if (uVar2 == 0) {
      uVar6 = 0x10;
    }
    else {
      uVar6 = (uVar2 + 1 >> 1) + uVar2;
    }
    if (uVar2 < uVar6) {
      uVar5 = FUN_180697080(param_4,*(ulonglong *)(param_1 + 2) & 0xffffffffffff,
                            (ulonglong)uVar2 << 5,(ulonglong)uVar6 << 5,0xfffffffffffffffe);
      *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) & 0xffff000000000000;
      *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) | uVar5;
      param_1[1] = uVar6;
    }
  }
  uVar5 = *(ulonglong *)(param_1 + 2);
  puVar1 = (ulonglong *)((ulonglong)*param_1 * 0x20 + (uVar5 & 0xffffffffffff));
  *puVar1 = uStack_30;
  puVar1[1] = uVar4 | 0x405000000000000;
  puVar1 = (ulonglong *)((ulonglong)*param_1 * 0x20 + 0x10 + (uVar5 & 0xffffffffffff));
  *puVar1 = uStack_20;
  puVar1[1] = uVar3 | 0x405000000000000;
  *param_1 = *param_1 + 1;
  return param_1;
}

