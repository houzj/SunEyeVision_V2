
void FUN_1800312e0(longlong param_1)

{
  if (*(longlong *)(param_1 + 0x90) != 0) {
                    /* WARNING: Could not recover jumptable at 0x0001800312ec. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    _lock_file();
    return;
  }
  return;
}

