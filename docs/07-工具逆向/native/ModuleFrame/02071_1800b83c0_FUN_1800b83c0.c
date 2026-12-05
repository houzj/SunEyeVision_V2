
void FUN_1800b83c0(longlong param_1)

{
  void *pvVar1;
  
  pvVar1 = *(void **)(param_1 + 0x10);
  if (pvVar1 != (void *)0x0) {
    if (7 < *(ulonglong *)((longlong)pvVar1 + 0x38)) {
      operator_delete(*(void **)((longlong)pvVar1 + 0x20));
    }
    *(undefined8 *)((longlong)pvVar1 + 0x38) = 7;
    *(undefined8 *)((longlong)pvVar1 + 0x30) = 0;
    *(undefined2 *)((longlong)pvVar1 + 0x20) = 0;
                    /* WARNING: Could not recover jumptable at 0x0001800b83fa. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    operator_delete(pvVar1);
    return;
  }
  return;
}

