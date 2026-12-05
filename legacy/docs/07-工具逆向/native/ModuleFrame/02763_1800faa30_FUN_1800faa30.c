
void FUN_1800faa30(undefined8 param_1,void *param_2)

{
  FUN_18001ee90((longlong)param_2 + 0x40);
  operator_delete(*(void **)((longlong)param_2 + 0x40));
  if (0xf < *(ulonglong *)((longlong)param_2 + 0x38)) {
    operator_delete(*(void **)((longlong)param_2 + 0x20));
  }
  *(undefined8 *)((longlong)param_2 + 0x38) = 0xf;
  *(undefined8 *)((longlong)param_2 + 0x30) = 0;
  *(undefined1 *)((longlong)param_2 + 0x20) = 0;
                    /* WARNING: Could not recover jumptable at 0x0001800faa82. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(param_2);
  return;
}

