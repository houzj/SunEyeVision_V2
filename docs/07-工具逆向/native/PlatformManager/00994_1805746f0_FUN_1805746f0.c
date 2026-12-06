
void FUN_1805746f0(longlong param_1,undefined8 param_2)

{
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    FUN_1806f0760(1,*(undefined4 *)(param_1 + 0x18),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    FUN_1806f0760(2,*(undefined4 *)(param_1 + 0x1c),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    FUN_1806f0aa0(3,*(undefined8 *)(param_1 + 0x20),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
    FUN_1806f0aa0(4,*(undefined8 *)(param_1 + 0x28),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) {
    FUN_1806f0aa0(5,*(undefined8 *)(param_1 + 0x30),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 5 & 1) != 0) {
    FUN_1806f0760(6,*(undefined4 *)(param_1 + 0x40),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 6 & 1) != 0) {
    FUN_1806f0620(0xf,*(undefined8 *)(param_1 + 0x38),param_2);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1806f3910(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_2);
  }
  return;
}

