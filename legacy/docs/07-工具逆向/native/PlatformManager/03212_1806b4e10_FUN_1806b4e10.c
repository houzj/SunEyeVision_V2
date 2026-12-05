
void FUN_1806b4e10(longlong *param_1)

{
  if (*param_1 != 0) {
    LeaveCriticalSection(*param_1 + 0x20);
    *(undefined1 *)(*param_1 + 0x48) = 0;
  }
  *param_1 = 0;
  return;
}

