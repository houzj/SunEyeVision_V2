
uint * FUN_180696e90(uint *param_1,undefined8 *param_2,undefined8 param_3)

{
  uint uVar1;
  undefined8 uVar2;
  ulonglong uVar3;
  undefined8 *puVar4;
  uint uVar5;
  
  uVar1 = param_1[1];
  if (uVar1 <= *param_1) {
    if (uVar1 == 0) {
      uVar5 = 0x10;
    }
    else {
      uVar5 = (uVar1 + 1 >> 1) + uVar1;
    }
    if (uVar1 < uVar5) {
      uVar3 = FUN_180697080(param_3,*(ulonglong *)(param_1 + 2) & 0xffffffffffff,
                            (ulonglong)uVar1 << 4,(ulonglong)uVar5 << 4);
      param_1[1] = uVar5;
      *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) & 0xffff000000000000;
      *(ulonglong *)(param_1 + 2) = *(ulonglong *)(param_1 + 2) | uVar3;
    }
  }
  puVar4 = (undefined8 *)
           ((ulonglong)*param_1 * 0x10 + (*(ulonglong *)(param_1 + 2) & 0xffffffffffff));
  *param_1 = *param_1 + 1;
  uVar2 = param_2[1];
  *puVar4 = *param_2;
  puVar4[1] = uVar2;
  *(undefined2 *)((longlong)param_2 + 0xe) = 0;
  return param_1;
}

