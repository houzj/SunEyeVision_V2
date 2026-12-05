
void FUN_18015a9e0(undefined8 *param_1)

{
  void *pvVar1;
  
  pvVar1 = (void *)*param_1;
  if (pvVar1 != (void *)0x0) {
    FUN_18015a970((longlong)pvVar1 + 0x78);
    if (0xf < *(ulonglong *)((longlong)pvVar1 + 0x40)) {
      operator_delete(*(void **)((longlong)pvVar1 + 0x28));
    }
    *(undefined8 *)((longlong)pvVar1 + 0x40) = 0xf;
    *(undefined8 *)((longlong)pvVar1 + 0x38) = 0;
    *(undefined1 *)((longlong)pvVar1 + 0x28) = 0;
    if (0xf < *(ulonglong *)((longlong)pvVar1 + 0x20)) {
      operator_delete(*(void **)((longlong)pvVar1 + 8));
    }
    *(undefined8 *)((longlong)pvVar1 + 0x20) = 0xf;
    *(undefined8 *)((longlong)pvVar1 + 0x18) = 0;
    *(undefined1 *)((longlong)pvVar1 + 8) = 0;
                    /* WARNING: Could not recover jumptable at 0x00018015aa49. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    operator_delete(pvVar1);
    return;
  }
  return;
}

