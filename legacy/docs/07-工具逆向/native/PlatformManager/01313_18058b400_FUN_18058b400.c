
void FUN_18058b400(longlong *param_1,longlong *param_2)

{
  if (*param_2 != 0) {
    UnmapViewOfFile();
    *param_2 = 0;
  }
  if (*param_1 != 0) {
    CloseHandle();
    *param_1 = 0;
  }
  return;
}

