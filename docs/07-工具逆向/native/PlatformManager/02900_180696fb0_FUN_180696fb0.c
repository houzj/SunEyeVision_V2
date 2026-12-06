
uint * FUN_180696fb0(uint *param_1,undefined8 *param_2,undefined8 *param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  uint uVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  uint uVar5;
  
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
                            (ulonglong)uVar2 << 5,(ulonglong)uVar5 << 5);
      param_1[1] = uVar5;
      *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) & 0xffff000000000000;
      *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) | uVar4;
    }
  }
  uVar4 = *(ulonglong *)(param_1 + 2);
  uVar3 = param_2[1];
  puVar1 = (undefined8 *)((ulonglong)*param_1 * 0x20 + (uVar4 & 0xffffffffffff));
  *puVar1 = *param_2;
  puVar1[1] = uVar3;
  *(undefined2 *)((longlong)param_2 + 0xe) = 0;
  uVar3 = param_3[1];
  puVar1 = (undefined8 *)((ulonglong)*param_1 * 0x20 + 0x10 + (uVar4 & 0xffffffffffff));
  *puVar1 = *param_3;
  puVar1[1] = uVar3;
  *(undefined2 *)((longlong)param_3 + 0xe) = 0;
  *param_1 = *param_1 + 1;
  return param_1;
}

