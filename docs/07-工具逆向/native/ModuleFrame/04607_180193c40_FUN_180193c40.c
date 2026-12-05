
void FUN_180193c40(longlong param_1)

{
  if (0xf < *(ulonglong *)(param_1 + 0x30)) {
    operator_delete(*(void **)(param_1 + 0x18));
  }
  *(undefined8 *)(param_1 + 0x30) = 0xf;
  *(undefined8 *)(param_1 + 0x28) = 0;
  *(undefined1 *)(param_1 + 0x18) = 0;
  return;
}

