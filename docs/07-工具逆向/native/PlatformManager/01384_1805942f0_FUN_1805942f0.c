
void FUN_1805942f0(longlong *param_1)

{
  (**(code **)(*param_1 + 0x50))();
  if (param_1[0x26] != 0) {
    CloseHandle();
    param_1[0x26] = 0;
  }
  if (param_1[0x28] != 0) {
    CloseHandle();
    param_1[0x28] = 0;
  }
  return;
}

