
void FUN_18018d300(undefined8 param_1,void *param_2)

{
  if (0xf < *(ulonglong *)((longlong)param_2 + 0x38)) {
    operator_delete(*(void **)((longlong)param_2 + 0x20));
  }
  *(undefined8 *)((longlong)param_2 + 0x38) = 0xf;
  *(undefined8 *)((longlong)param_2 + 0x30) = 0;
  *(undefined1 *)((longlong)param_2 + 0x20) = 0;
  operator_delete(param_2);
  return;
}

