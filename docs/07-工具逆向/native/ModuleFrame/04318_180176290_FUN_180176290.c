
void * FUN_180176290(void *param_1,uint param_2)

{
  if (0xf < *(ulonglong *)((longlong)param_1 + 0x20)) {
    operator_delete(*(void **)((longlong)param_1 + 8));
  }
  *(undefined8 *)((longlong)param_1 + 0x20) = 0xf;
  *(undefined8 *)((longlong)param_1 + 0x18) = 0;
  *(undefined1 *)((longlong)param_1 + 8) = 0;
  FUN_1801d70f0(param_1);
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

