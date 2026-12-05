
void FUN_180573710(longlong param_1,undefined8 param_2)

{
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    FUN_1806f0760(1,*(undefined4 *)(param_1 + 0x18),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    FUN_1806f0760(2,*(undefined4 *)(param_1 + 0x1c),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    FUN_1806f0620(10,*(undefined8 *)(param_1 + 0x20),param_2);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1806f3910(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_2);
  }
  return;
}

