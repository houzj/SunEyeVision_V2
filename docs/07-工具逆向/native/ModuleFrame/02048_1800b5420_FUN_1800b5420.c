
void FUN_1800b5420(longlong param_1)

{
  void *pvVar1;
  
  pvVar1 = *(void **)(param_1 + 0x10);
  if (pvVar1 != (void *)0x0) {
    _Mtx_destroy(pvVar1);
                    /* WARNING: Could not recover jumptable at 0x0001800b5440. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    operator_delete(pvVar1);
    return;
  }
  return;
}

