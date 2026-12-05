
undefined1 * FUN_1801ba880(longlong param_1,undefined8 param_2,undefined1 *param_3)

{
  undefined8 uVar1;
  undefined1 *puVar2;
  
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    uVar1 = *(undefined8 *)(param_1 + 0x18);
    *param_3 = 10;
    param_3 = (undefined1 *)FUN_1801a7270(uVar1,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 5 & 1) != 0) {
    uVar1 = *(undefined8 *)(param_1 + 0x30);
    *param_3 = 0x12;
    param_3 = (undefined1 *)FUN_1801a7270(uVar1,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    param_3 = (undefined1 *)FUN_1800076d0(3,*(undefined4 *)(param_1 + 0x20),param_3);
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    param_3 = (undefined1 *)FUN_1800076d0(4,*(undefined4 *)(param_1 + 0x24),param_3);
  }
  if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
    param_3 = (undefined1 *)FUN_1800076d0(5,*(undefined4 *)(param_1 + 0x38),param_3);
  }
  if ((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) {
    uVar1 = *(undefined8 *)(param_1 + 0x28);
    *param_3 = 0x32;
    param_3 = (undefined1 *)FUN_1801a7270(uVar1,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 6 & 1) != 0) {
    uVar1 = *(undefined8 *)(param_1 + 0x40);
    *param_3 = 0x3a;
    param_3 = (undefined1 *)FUN_1801a7270(uVar1,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 9 & 1) != 0) {
    param_3 = (undefined1 *)FUN_1801b3e50(8,*(undefined8 *)(param_1 + 0x50),0,param_3);
  }
  if ((*(uint *)(param_1 + 0x10) >> 7 & 1) != 0) {
    param_3 = (undefined1 *)FUN_1800076d0(9,*(undefined4 *)(param_1 + 0x3c),param_3);
  }
  if ((*(uint *)(param_1 + 0x10) >> 8 & 1) != 0) {
    uVar1 = *(undefined8 *)(param_1 + 0x48);
    *param_3 = 0x52;
    param_3 = (undefined1 *)FUN_1801a7270(uVar1,param_3 + 1);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    puVar2 = (undefined1 *)FUN_1801a2420(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_3);
    return puVar2;
  }
  return param_3;
}

