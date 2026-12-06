
void FUN_180149160(longlong param_1)

{
  if (*(FILE **)(param_1 + 8) != (FILE *)0x0) {
    fclose(*(FILE **)(param_1 + 8));
    *(undefined8 *)(param_1 + 8) = 0;
  }
  if (7 < *(ulonglong *)(param_1 + 0x28)) {
    operator_delete(*(void **)(param_1 + 0x10));
  }
  *(undefined8 *)(param_1 + 0x28) = 7;
  *(undefined8 *)(param_1 + 0x20) = 0;
  *(undefined2 *)(param_1 + 0x10) = 0;
  return;
}

