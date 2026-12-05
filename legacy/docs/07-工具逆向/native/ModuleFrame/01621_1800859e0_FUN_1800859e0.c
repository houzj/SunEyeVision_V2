
void * FUN_1800859e0(void *param_1)

{
  if (*(void **)((longlong)param_1 + 0x20) != (void *)0x0) {
    operator_delete(*(void **)((longlong)param_1 + 0x20));
    *(undefined8 *)((longlong)param_1 + 0x20) = 0;
    *(undefined8 *)((longlong)param_1 + 0x28) = 0;
    *(undefined8 *)((longlong)param_1 + 0x30) = 0;
  }
  operator_delete(param_1);
  return param_1;
}

