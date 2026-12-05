
void FUN_180038fd0(undefined8 param_1,void *param_2)

{
  if (*(void **)((longlong)param_2 + 0x20) != (void *)0x0) {
    operator_delete(*(void **)((longlong)param_2 + 0x20));
    *(undefined8 *)((longlong)param_2 + 0x20) = 0;
    *(undefined8 *)((longlong)param_2 + 0x28) = 0;
    *(undefined8 *)((longlong)param_2 + 0x30) = 0;
  }
                    /* WARNING: Could not recover jumptable at 0x000180038ffe. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(param_2);
  return;
}

