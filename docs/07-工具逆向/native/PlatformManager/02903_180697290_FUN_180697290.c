
uint * FUN_180697290(uint *param_1,ulonglong *param_2,ulonglong param_3,undefined8 param_4)

{
  ulonglong *puVar1;
  uint uVar2;
  ulonglong uVar3;
  longlong lVar4;
  ushort uVar5;
  ushort uVar6;
  ulonglong uVar7;
  uint uVar8;
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uVar3 = *param_2;
  uStack_20 = (ulonglong)(uint)param_2[1];
  uVar5 = 0x116;
  lVar4 = 0x116;
  if ((param_3 & 0x8000000000000000) == 0) {
    uVar5 = 0x196;
    lVar4 = 0x196;
  }
  uStack_28 = lVar4 << 0x30;
  uVar6 = uVar5;
  if ((param_3 & 0xffffffff00000000) == 0) {
    uVar6 = uVar5 | 0x40;
    uStack_28 = (ulonglong)uVar5 << 0x30 | 0x40000000000000;
  }
  if ((param_3 & 0xffffffff80000000) == 0) {
    uStack_28 = (ulonglong)uVar6 << 0x30 | 0x20000000000000;
  }
  uVar2 = param_1[1];
  if (uVar2 <= *param_1) {
    if (uVar2 == 0) {
      uVar8 = 0x10;
    }
    else {
      uVar8 = (uVar2 + 1 >> 1) + uVar2;
    }
    if (uVar2 < uVar8) {
      uVar7 = FUN_180697080(param_4,*(ulonglong *)(param_1 + 2) & 0xffffffffffff,
                            (ulonglong)uVar2 << 5,(ulonglong)uVar8 << 5,0xfffffffffffffffe);
      *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) & 0xffff000000000000;
      *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) | uVar7;
      param_1[1] = uVar8;
    }
  }
  uVar7 = *(ulonglong *)(param_1 + 2);
  puVar1 = (ulonglong *)((ulonglong)*param_1 * 0x20 + (uVar7 & 0xffffffffffff));
  *puVar1 = uStack_20;
  puVar1[1] = uVar3 | 0x405000000000000;
  puVar1 = (ulonglong *)((ulonglong)*param_1 * 0x20 + 0x10 + (uVar7 & 0xffffffffffff));
  *puVar1 = param_3;
  puVar1[1] = uStack_28;
  *param_1 = *param_1 + 1;
  return param_1;
}

