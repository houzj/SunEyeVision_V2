
void * FUN_180159f50(void *param_1,uint param_2)

{
  if (0xf < *(ulonglong *)((longlong)param_1 + 0x30)) {
    operator_delete(*(void **)((longlong)param_1 + 0x18));
  }
  *(undefined8 *)((longlong)param_1 + 0x30) = 0xf;
  *(undefined8 *)((longlong)param_1 + 0x28) = 0;
  *(undefined1 *)((longlong)param_1 + 0x18) = 0;
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

