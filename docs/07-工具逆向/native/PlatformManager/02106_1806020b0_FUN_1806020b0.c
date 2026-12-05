
void FUN_1806020b0(longlong *param_1)

{
  if (*param_1 != 0) {
    WaitForSingleObject(*param_1,0xffffffff);
    CloseHandle(*param_1);
    *param_1 = 0;
  }
  return;
}

