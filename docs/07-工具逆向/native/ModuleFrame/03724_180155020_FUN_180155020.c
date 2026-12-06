
void * FUN_180155020(void *param_1,uint param_2)

{
  FUN_18015a970((longlong)param_1 + 0x78);
  if (0xf < *(ulonglong *)((longlong)param_1 + 0x40)) {
    operator_delete(*(void **)((longlong)param_1 + 0x28));
  }
  *(undefined8 *)((longlong)param_1 + 0x40) = 0xf;
  *(undefined8 *)((longlong)param_1 + 0x38) = 0;
  *(undefined1 *)((longlong)param_1 + 0x28) = 0;
  if (0xf < *(ulonglong *)((longlong)param_1 + 0x20)) {
    operator_delete(*(void **)((longlong)param_1 + 8));
  }
  *(undefined8 *)((longlong)param_1 + 0x20) = 0xf;
  *(undefined8 *)((longlong)param_1 + 0x18) = 0;
  *(undefined1 *)((longlong)param_1 + 8) = 0;
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

