
void FUN_180640bc0(longlong param_1)

{
  if (*(longlong *)(param_1 + 8) != 0) {
    fclose();
    *(undefined8 *)(param_1 + 8) = 0;
  }
  if (7 < *(ulonglong *)(param_1 + 0x28)) {
    __3_YAXPEAX_Z(*(undefined8 *)(param_1 + 0x10));
  }
  *(undefined8 *)(param_1 + 0x28) = 7;
  *(undefined8 *)(param_1 + 0x20) = 0;
  *(undefined2 *)(param_1 + 0x10) = 0;
  return;
}

