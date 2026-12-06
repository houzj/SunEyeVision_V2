
void FUN_1801a8050(longlong param_1)

{
  if (*(longlong *)(param_1 + 0x20) != 0) {
    FUN_1801ad8a0();
    if (*(longlong *)(param_1 + 0x28) == 0) {
                    /* WARNING: Could not recover jumptable at 0x0001801a8075. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      free(*(void **)(param_1 + 0x20));
      return;
    }
  }
  return;
}

