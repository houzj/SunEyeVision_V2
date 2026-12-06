
void FUN_1801c4a50(longlong param_1,undefined8 param_2)

{
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    FUN_18019f200(1,*(undefined8 *)(param_1 + 0x18),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 5 & 1) != 0) {
    FUN_18019f200(2,*(undefined8 *)(param_1 + 0x30),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    FUN_18019e8f0(3,*(undefined4 *)(param_1 + 0x20),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    FUN_18019e8f0(4,*(undefined4 *)(param_1 + 0x24),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
    FUN_18019e8f0(5,*(undefined4 *)(param_1 + 0x38),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) {
    FUN_18019f200(6,*(undefined8 *)(param_1 + 0x28),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 6 & 1) != 0) {
    FUN_18019f200(7,*(undefined8 *)(param_1 + 0x40),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 9 & 1) != 0) {
    FUN_18019ed00(8,*(undefined8 *)(param_1 + 0x50),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 7 & 1) != 0) {
    FUN_18019e8f0(9,*(undefined4 *)(param_1 + 0x3c),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 8 & 1) != 0) {
    FUN_18019f200(10,*(undefined8 *)(param_1 + 0x48),param_2);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1801a20a0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_2);
  }
  return;
}

