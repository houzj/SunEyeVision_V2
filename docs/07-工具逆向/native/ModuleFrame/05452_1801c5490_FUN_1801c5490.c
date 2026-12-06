
void FUN_1801c5490(longlong param_1,undefined8 param_2)

{
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    FUN_18019f200(1,*(undefined8 *)(param_1 + 0x18),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    FUN_18019f200(2,*(undefined8 *)(param_1 + 0x20),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    FUN_18019f200(3,*(undefined8 *)(param_1 + 0x28),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
    FUN_18019ed00(4,*(undefined8 *)(param_1 + 0x30),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) {
    FUN_18019e460(5,*(undefined1 *)(param_1 + 0x38),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 5 & 1) != 0) {
    FUN_18019e460(6,*(undefined1 *)(param_1 + 0x39),param_2);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1801a20a0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_2);
  }
  return;
}

