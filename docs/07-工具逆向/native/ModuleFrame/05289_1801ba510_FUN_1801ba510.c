
undefined8 FUN_1801ba510(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  undefined8 uVar1;
  
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    param_3 = FUN_1800076d0(1,*(undefined4 *)(param_1 + 0x18));
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    param_3 = FUN_1800076d0(2,*(undefined4 *)(param_1 + 0x1c),param_3);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    uVar1 = FUN_1801a2420(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_3);
    return uVar1;
  }
  return param_3;
}

