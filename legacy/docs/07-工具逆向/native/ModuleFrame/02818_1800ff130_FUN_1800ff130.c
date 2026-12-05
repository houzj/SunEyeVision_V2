
void * FUN_1800ff130(void *param_1)

{
  BOOL BVar1;
  
  BVar1 = CloseHandle(*(HANDLE *)((longlong)param_1 + 0x48));
  if (BVar1 == 0) {
    GetLastError();
  }
  if (0xf < *(ulonglong *)((longlong)param_1 + 0x40)) {
    operator_delete(*(void **)((longlong)param_1 + 0x28));
  }
  *(undefined8 *)((longlong)param_1 + 0x40) = 0xf;
  *(undefined8 *)((longlong)param_1 + 0x38) = 0;
  *(undefined1 *)((longlong)param_1 + 0x28) = 0;
  operator_delete(param_1);
  return param_1;
}

