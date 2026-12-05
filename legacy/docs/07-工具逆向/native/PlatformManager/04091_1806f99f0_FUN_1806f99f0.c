
void FUN_1806f99f0(longlong param_1)

{
  if (*(longlong *)(param_1 + 0x20) != 0) {
    FUN_1806ff240();
    if (*(longlong *)(param_1 + 0x28) == 0) {
                    /* WARNING: Could not recover jumptable at 0x0001806f9a15. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      free(*(undefined8 *)(param_1 + 0x20));
      return;
    }
  }
  return;
}

