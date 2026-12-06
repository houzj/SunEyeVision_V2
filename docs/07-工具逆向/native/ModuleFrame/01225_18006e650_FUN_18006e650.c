
void FUN_18006e650(longlong param_1)

{
  FUN_18006eb00();
  free(*(void **)(param_1 + 0x30));
                    /* WARNING: Could not recover jumptable at 0x00018006e671. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(*(void **)(param_1 + 0x28));
  return;
}

