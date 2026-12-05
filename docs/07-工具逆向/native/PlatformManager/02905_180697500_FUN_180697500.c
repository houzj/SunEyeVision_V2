
uint * FUN_180697500(uint *param_1,ulonglong *param_2,char param_3,undefined8 param_4)

{
  ulonglong *puVar1;
  undefined8 *puVar2;
  uint uVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  uint uVar6;
  ulonglong uStack_30;
  longlong lStack_18;
  
  uVar4 = *param_2;
  uStack_30 = (ulonglong)(uint)param_2[1];
  lStack_18 = (ulonglong)(ushort)((param_3 != '\0') + 9) << 0x30;
  uVar3 = param_1[1];
  if (uVar3 <= *param_1) {
    if (uVar3 == 0) {
      uVar6 = 0x10;
    }
    else {
      uVar6 = (uVar3 + 1 >> 1) + uVar3;
    }
    if (uVar3 < uVar6) {
      uVar5 = FUN_180697080(param_4,*(ulonglong *)(param_1 + 2) & 0xffffffffffff,
                            (ulonglong)uVar3 << 5,(ulonglong)uVar6 << 5,0xfffffffffffffffe);
      *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) & 0xffff000000000000;
      *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) | uVar5;
      param_1[1] = uVar6;
    }
  }
  uVar5 = *(ulonglong *)(param_1 + 2);
  puVar1 = (ulonglong *)((ulonglong)*param_1 * 0x20 + (uVar5 & 0xffffffffffff));
  *puVar1 = uStack_30;
  puVar1[1] = uVar4 | 0x405000000000000;
  puVar2 = (undefined8 *)((ulonglong)*param_1 * 0x20 + 0x10 + (uVar5 & 0xffffffffffff));
  *puVar2 = 0;
  puVar2[1] = lStack_18;
  *param_1 = *param_1 + 1;
  return param_1;
}

