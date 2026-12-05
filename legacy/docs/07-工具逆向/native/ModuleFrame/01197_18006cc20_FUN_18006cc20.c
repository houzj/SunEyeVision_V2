
void FUN_18006cc20(longlong param_1)

{
  FUN_18001ee90(param_1 + 0x30);
  operator_delete(*(void **)(param_1 + 0x30));
  if (0xf < *(ulonglong *)(param_1 + 0x28)) {
    operator_delete(*(void **)(param_1 + 0x10));
  }
  *(undefined8 *)(param_1 + 0x28) = 0xf;
  *(undefined8 *)(param_1 + 0x20) = 0;
  *(undefined1 *)(param_1 + 0x10) = 0;
  return;
}

