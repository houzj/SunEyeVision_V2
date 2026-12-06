
void FUN_1801756a0(longlong param_1)

{
  if (0xf < *(ulonglong *)(param_1 + 0x20)) {
    operator_delete(*(void **)(param_1 + 8));
  }
  *(undefined8 *)(param_1 + 0x20) = 0xf;
  *(undefined8 *)(param_1 + 0x18) = 0;
  *(undefined1 *)(param_1 + 8) = 0;
  FUN_1801d70f0(param_1);
  return;
}

