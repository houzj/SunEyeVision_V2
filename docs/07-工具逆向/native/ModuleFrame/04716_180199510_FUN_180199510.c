
bool FUN_180199510(longlong param_1,longlong param_2,longlong param_3)

{
  return *(int *)(*(int *)(param_1 + 0x2c) + param_2 +
                 (longlong)
                 (int)((param_3 - *(longlong *)(*(longlong *)(param_3 + 0x10) + 0x40)) / 0x30) * 4)
         != 0;
}

