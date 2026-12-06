
void FUN_180085ab0(longlong param_1)

{
  void *pvVar1;
  
  pvVar1 = *(void **)(param_1 + 0x10);
  if (pvVar1 != (void *)0x0) {
    _eh_vector_destructor_iterator_(pvVar1,0x40,*(int *)((longlong)pvVar1 + -8),FUN_180083950);
                    /* WARNING: Could not recover jumptable at 0x000180085ae7. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    operator_delete__((void *)((longlong)pvVar1 + -8));
    return;
  }
  return;
}

