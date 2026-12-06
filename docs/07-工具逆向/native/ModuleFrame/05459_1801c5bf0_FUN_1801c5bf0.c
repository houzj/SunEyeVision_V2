
void FUN_1801c5bf0(longlong param_1,undefined8 param_2)

{
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    FUN_18019f200(1,*(undefined8 *)(param_1 + 0x18),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    FUN_18019e460(2,*(undefined1 *)(param_1 + 0x20),param_2);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1801a20a0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_2);
  }
  return;
}

