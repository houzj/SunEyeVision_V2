
void FUN_18006eb80(longlong param_1)

{
  free(*(void **)(param_1 + 0x10));
                    /* WARNING: Could not recover jumptable at 0x00018006eb9c. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(*(void **)(param_1 + 8));
  return;
}

