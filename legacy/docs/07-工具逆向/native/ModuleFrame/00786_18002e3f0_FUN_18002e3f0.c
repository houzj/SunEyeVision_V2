
void FUN_18002e3f0(longlong param_1)

{
  if (*(longlong *)(param_1 + 0x20) != 0) {
    FUN_180038f10(*(longlong *)(param_1 + 0x20),*(undefined8 *)(param_1 + 0x28));
    operator_delete(*(void **)(param_1 + 0x20));
    *(undefined8 *)(param_1 + 0x20) = 0;
    *(undefined8 *)(param_1 + 0x28) = 0;
    *(undefined8 *)(param_1 + 0x30) = 0;
  }
  return;
}

