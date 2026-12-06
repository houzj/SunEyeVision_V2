
void FUN_1801d5aa0(undefined8 param_1,void *param_2)

{
  if (*(void **)((longlong)param_2 + 0x28) != (void *)0x0) {
    operator_delete(*(void **)((longlong)param_2 + 0x28));
    *(undefined8 *)((longlong)param_2 + 0x28) = 0;
    *(undefined8 *)((longlong)param_2 + 0x30) = 0;
    *(undefined8 *)((longlong)param_2 + 0x38) = 0;
  }
  operator_delete(param_2);
  return;
}

