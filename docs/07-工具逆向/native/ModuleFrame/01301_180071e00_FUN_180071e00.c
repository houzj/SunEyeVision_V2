
void FUN_180071e00(longlong param_1)

{
  if (*(void **)(param_1 + 0x20) != (void *)0x0) {
    operator_delete(*(void **)(param_1 + 0x20));
    *(undefined8 *)(param_1 + 0x20) = 0;
    *(undefined8 *)(param_1 + 0x28) = 0;
    *(undefined8 *)(param_1 + 0x30) = 0;
  }
  FUN_180070380((undefined8 *)(param_1 + 0x10));
                    /* WARNING: Could not recover jumptable at 0x000180071e37. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(*(void **)(param_1 + 0x10));
  return;
}

