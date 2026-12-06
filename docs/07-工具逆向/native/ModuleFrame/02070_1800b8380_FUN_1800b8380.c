
void * FUN_1800b8380(void *param_1)

{
  if (7 < *(ulonglong *)((longlong)param_1 + 0x38)) {
    operator_delete(*(void **)((longlong)param_1 + 0x20));
  }
  *(undefined8 *)((longlong)param_1 + 0x38) = 7;
  *(undefined8 *)((longlong)param_1 + 0x30) = 0;
  *(undefined2 *)((longlong)param_1 + 0x20) = 0;
  operator_delete(param_1);
  return param_1;
}

