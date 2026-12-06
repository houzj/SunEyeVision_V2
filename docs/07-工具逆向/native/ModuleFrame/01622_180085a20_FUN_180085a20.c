
void FUN_180085a20(longlong param_1)

{
  void *pvVar1;
  
  pvVar1 = *(void **)(param_1 + 0x10);
  if (pvVar1 != (void *)0x0) {
    if (*(void **)((longlong)pvVar1 + 0x20) != (void *)0x0) {
      operator_delete(*(void **)((longlong)pvVar1 + 0x20));
      *(undefined8 *)((longlong)pvVar1 + 0x20) = 0;
      *(undefined8 *)((longlong)pvVar1 + 0x28) = 0;
      *(undefined8 *)((longlong)pvVar1 + 0x30) = 0;
    }
                    /* WARNING: Could not recover jumptable at 0x000180085a54. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    operator_delete(pvVar1);
    return;
  }
  return;
}

