
void FUN_1807164c0(longlong param_1,undefined8 param_2)

{
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    FUN_1806f0aa0(1,*(undefined8 *)(param_1 + 0x18),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 5 & 1) != 0) {
    FUN_1806f0aa0(2,*(undefined8 *)(param_1 + 0x30),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    FUN_1806f03f0(3,*(undefined4 *)(param_1 + 0x20),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    FUN_1806f03f0(4,*(undefined4 *)(param_1 + 0x24),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
    FUN_1806f03f0(5,*(undefined4 *)(param_1 + 0x38),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) {
    FUN_1806f0aa0(6,*(undefined8 *)(param_1 + 0x28),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 6 & 1) != 0) {
    FUN_1806f0aa0(7,*(undefined8 *)(param_1 + 0x40),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 9 & 1) != 0) {
    FUN_1806f0620(8,*(undefined8 *)(param_1 + 0x50),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 7 & 1) != 0) {
    FUN_1806f03f0(9,*(undefined4 *)(param_1 + 0x3c),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 8 & 1) != 0) {
    FUN_1806f0aa0(10,*(undefined8 *)(param_1 + 0x48),param_2);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1806f3910(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_2);
  }
  return;
}

