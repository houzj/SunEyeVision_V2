
void FUN_18003a260(undefined8 param_1,longlong param_2)

{
  if (*(void **)(param_2 + 0x28) != (void *)0x0) {
    operator_delete(*(void **)(param_2 + 0x28));
    *(undefined8 *)(param_2 + 0x28) = 0;
    *(undefined8 *)(param_2 + 0x30) = 0;
    *(undefined8 *)(param_2 + 0x38) = 0;
  }
  if (*(void **)(param_2 + 0x10) != (void *)0x0) {
    operator_delete(*(void **)(param_2 + 0x10));
    *(undefined8 *)(param_2 + 0x10) = 0;
    *(undefined8 *)(param_2 + 0x18) = 0;
    *(undefined8 *)(param_2 + 0x20) = 0;
  }
  return;
}

