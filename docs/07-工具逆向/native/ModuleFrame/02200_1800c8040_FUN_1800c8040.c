
void FUN_1800c8040(undefined8 param_1,void *param_2)

{
  if (7 < *(ulonglong *)((longlong)param_2 + 0x58)) {
    operator_delete(*(void **)((longlong)param_2 + 0x40));
  }
  *(undefined8 *)((longlong)param_2 + 0x58) = 7;
  *(undefined8 *)((longlong)param_2 + 0x50) = 0;
  *(undefined2 *)((longlong)param_2 + 0x40) = 0;
  if (7 < *(ulonglong *)((longlong)param_2 + 0x38)) {
    operator_delete(*(void **)((longlong)param_2 + 0x20));
  }
  *(undefined8 *)((longlong)param_2 + 0x38) = 7;
  *(undefined8 *)((longlong)param_2 + 0x30) = 0;
  *(undefined2 *)((longlong)param_2 + 0x20) = 0;
                    /* WARNING: Could not recover jumptable at 0x0001800c809e. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(param_2);
  return;
}

