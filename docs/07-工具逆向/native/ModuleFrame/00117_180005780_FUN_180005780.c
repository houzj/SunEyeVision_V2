
undefined1 * FUN_180005780(longlong param_1,undefined8 param_2,undefined1 *param_3)

{
  undefined8 uVar1;
  undefined1 *puVar2;
  
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    param_3 = (undefined1 *)FUN_180001db0(1,*(undefined4 *)(param_1 + 0x20));
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    uVar1 = *(undefined8 *)(param_1 + 0x18);
    *param_3 = 0x12;
    param_3 = (undefined1 *)FUN_1801a7270(uVar1,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    param_3 = (undefined1 *)FUN_180001db0(3,*(undefined4 *)(param_1 + 0x24),param_3);
  }
  if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
    uVar1 = *(undefined8 *)(param_1 + 0x28);
    *param_3 = 0x22;
    param_3 = (undefined1 *)FUN_1801a7270(uVar1,param_3 + 1);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    puVar2 = (undefined1 *)FUN_1801a2420(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_3);
    return puVar2;
  }
  return param_3;
}

