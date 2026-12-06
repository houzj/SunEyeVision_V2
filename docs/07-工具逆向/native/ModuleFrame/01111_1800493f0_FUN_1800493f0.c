
void FUN_1800493f0(longlong param_1)

{
  if (7 < *(ulonglong *)(param_1 + 0x40)) {
    operator_delete(*(void **)(param_1 + 0x28));
  }
  *(undefined8 *)(param_1 + 0x40) = 7;
  *(undefined8 *)(param_1 + 0x38) = 0;
  *(undefined2 *)(param_1 + 0x28) = 0;
  return;
}

