
void FUN_180031300(longlong param_1)

{
  if (*(longlong *)(param_1 + 0x90) != 0) {
                    /* WARNING: Could not recover jumptable at 0x00018003130c. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    _unlock_file();
    return;
  }
  return;
}

