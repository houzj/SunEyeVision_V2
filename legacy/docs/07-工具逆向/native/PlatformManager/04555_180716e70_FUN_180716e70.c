
void FUN_180716e70(longlong param_1,undefined8 param_2)

{
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    FUN_1806f0aa0(1,*(undefined8 *)(param_1 + 0x18),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    FUN_1806f0aa0(2,*(undefined8 *)(param_1 + 0x20),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    FUN_1806f0aa0(3,*(undefined8 *)(param_1 + 0x28),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
    FUN_1806f0620(4,*(undefined8 *)(param_1 + 0x30),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) {
    FUN_1806efc80(5,*(undefined1 *)(param_1 + 0x38),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 5 & 1) != 0) {
    FUN_1806efc80(6,*(undefined1 *)(param_1 + 0x39),param_2);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1806f3910(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_2);
  }
  return;
}

