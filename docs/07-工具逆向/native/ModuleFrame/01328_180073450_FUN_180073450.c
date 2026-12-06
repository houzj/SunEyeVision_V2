
void FUN_180073450(undefined8 param_1,void *param_2)

{
  if (0xf < *(ulonglong *)((longlong)param_2 + 0x38)) {
    operator_delete(*(void **)((longlong)param_2 + 0x20));
  }
  *(undefined8 *)((longlong)param_2 + 0x38) = 0xf;
  *(undefined8 *)((longlong)param_2 + 0x30) = 0;
  *(undefined1 *)((longlong)param_2 + 0x20) = 0;
                    /* WARNING: Could not recover jumptable at 0x000180073486. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(param_2);
  return;
}

