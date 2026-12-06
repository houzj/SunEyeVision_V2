
void FUN_1800ff190(longlong param_1)

{
  void *pvVar1;
  BOOL BVar2;
  
  pvVar1 = *(void **)(param_1 + 0x10);
  if (pvVar1 != (void *)0x0) {
    BVar2 = CloseHandle(*(HANDLE *)((longlong)pvVar1 + 0x48));
    if (BVar2 == 0) {
      GetLastError();
    }
    if (0xf < *(ulonglong *)((longlong)pvVar1 + 0x40)) {
      operator_delete(*(void **)((longlong)pvVar1 + 0x28));
    }
    *(undefined8 *)((longlong)pvVar1 + 0x40) = 0xf;
    *(undefined8 *)((longlong)pvVar1 + 0x38) = 0;
    *(undefined1 *)((longlong)pvVar1 + 0x28) = 0;
                    /* WARNING: Could not recover jumptable at 0x0001800ff1e0. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    operator_delete(pvVar1);
    return;
  }
  return;
}

