
void FUN_18002aa00(longlong param_1)

{
  *(longlong *)(param_1 + 0x28) =
       ((*(longlong *)(param_1 + 0x60) - *(longlong *)(param_1 + 0x58) >> 3) + 1) * 6;
  return;
}

