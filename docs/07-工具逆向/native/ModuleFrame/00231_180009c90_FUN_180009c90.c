
void FUN_180009c90(longlong param_1,undefined8 param_2)

{
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    FUN_18019f3d0(1,*(undefined4 *)(param_1 + 0x20),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    FUN_18019e700(2,*(undefined8 *)(param_1 + 0x18),param_2);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1801a20a0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_2);
  }
  return;
}

