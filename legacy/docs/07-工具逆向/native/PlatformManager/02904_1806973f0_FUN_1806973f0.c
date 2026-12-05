
uint * FUN_1806973f0(uint *param_1,ulonglong *param_2,ulonglong param_3,undefined8 param_4)

{
  ulonglong *puVar1;
  uint uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  uint uVar5;
  ulonglong uStack_30;
  ulonglong uStack_18;
  
  uVar3 = *param_2;
  uStack_30 = (ulonglong)(uint)param_2[1];
  uStack_18 = ((ulonglong)(ushort)~((ushort)(param_3 >> 0x10) >> 10) & 0x20) << 0x30 |
              0x1d6000000000000;
  uVar2 = param_1[1];
  if (uVar2 <= *param_1) {
    if (uVar2 == 0) {
      uVar5 = 0x10;
    }
    else {
      uVar5 = (uVar2 + 1 >> 1) + uVar2;
    }
    if (uVar2 < uVar5) {
      uVar4 = FUN_180697080(param_4,*(ulonglong *)(param_1 + 2) & 0xffffffffffff,
                            (ulonglong)uVar2 << 5,(ulonglong)uVar5 << 5,0xfffffffffffffffe);
      *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) & 0xffff000000000000;
      *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) | uVar4;
      param_1[1] = uVar5;
    }
  }
  uVar4 = *(ulonglong *)(param_1 + 2);
  puVar1 = (ulonglong *)((ulonglong)*param_1 * 0x20 + (uVar4 & 0xffffffffffff));
  *puVar1 = uStack_30;
  puVar1[1] = uVar3 | 0x405000000000000;
  puVar1 = (ulonglong *)((ulonglong)*param_1 * 0x20 + 0x10 + (uVar4 & 0xffffffffffff));
  *puVar1 = param_3 & 0xffffffff;
  puVar1[1] = uStack_18;
  *param_1 = *param_1 + 1;
  return param_1;
}

