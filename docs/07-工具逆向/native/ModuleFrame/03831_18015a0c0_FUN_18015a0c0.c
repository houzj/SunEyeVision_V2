
void FUN_18015a0c0(undefined8 *param_1)

{
  void *pvVar1;
  
  pvVar1 = (void *)*param_1;
  if (pvVar1 != (void *)0x0) {
    if (0xf < *(ulonglong *)((longlong)pvVar1 + 0x30)) {
      operator_delete(*(void **)((longlong)pvVar1 + 0x18));
    }
    *(undefined8 *)((longlong)pvVar1 + 0x30) = 0xf;
    *(undefined8 *)((longlong)pvVar1 + 0x28) = 0;
    *(undefined1 *)((longlong)pvVar1 + 0x18) = 0;
                    /* WARNING: Could not recover jumptable at 0x00018015a0fb. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    operator_delete(pvVar1);
    return;
  }
  return;
}

