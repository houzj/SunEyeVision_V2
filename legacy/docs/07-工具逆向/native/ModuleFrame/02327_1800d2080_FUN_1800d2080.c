
void FUN_1800d2080(longlong param_1)

{
  if (*(void **)(param_1 + 0x10) != (void *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x0001800d2089. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    operator_delete(*(void **)(param_1 + 0x10));
    return;
  }
  return;
}

