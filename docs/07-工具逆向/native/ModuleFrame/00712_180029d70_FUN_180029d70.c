
void FUN_180029d70(longlong param_1)

{
  *(longlong *)(param_1 + 0x28) =
       (*(longlong *)(param_1 + 0x78) - *(longlong *)(param_1 + 0x70) >> 3) * 4 + 0x10;
  return;
}

