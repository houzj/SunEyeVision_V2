
uint * FUN_180697150(uint *param_1,ulonglong *param_2,int param_3,undefined8 param_4)

{
  ulonglong *puVar1;
  longlong *plVar2;
  uint uVar3;
  ulonglong uVar4;
  ushort uVar5;
  ulonglong uVar6;
  uint uVar7;
  ulonglong uStack_30;
  longlong lStack_18;
  
  uVar4 = *param_2;
  uStack_30 = (ulonglong)(uint)param_2[1];
  uVar5 = 0xb6;
  if (-1 < param_3) {
    uVar5 = 0x1f6;
  }
  lStack_18 = (ulonglong)uVar5 << 0x30;
  uVar3 = param_1[1];
  if (uVar3 <= *param_1) {
    if (uVar3 == 0) {
      uVar7 = 0x10;
    }
    else {
      uVar7 = (uVar3 + 1 >> 1) + uVar3;
    }
    if (uVar3 < uVar7) {
      uVar6 = FUN_180697080(param_4,*(ulonglong *)(param_1 + 2) & 0xffffffffffff,
                            (ulonglong)uVar3 << 5,(ulonglong)uVar7 << 5,0xfffffffffffffffe);
      *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) & 0xffff000000000000;
      *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) | uVar6;
      param_1[1] = uVar7;
    }
  }
  uVar6 = *(ulonglong *)(param_1 + 2);
  puVar1 = (ulonglong *)((ulonglong)*param_1 * 0x20 + (uVar6 & 0xffffffffffff));
  *puVar1 = uStack_30;
  puVar1[1] = uVar4 | 0x405000000000000;
  plVar2 = (longlong *)((ulonglong)*param_1 * 0x20 + 0x10 + (uVar6 & 0xffffffffffff));
  *plVar2 = (longlong)param_3;
  plVar2[1] = lStack_18;
  *param_1 = *param_1 + 1;
  return param_1;
}

