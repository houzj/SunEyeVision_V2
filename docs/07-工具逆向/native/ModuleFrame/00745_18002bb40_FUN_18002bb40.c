
void FUN_18002bb40(longlong param_1)

{
  *(longlong *)(param_1 + 0x28) =
       (*(longlong *)(param_1 + 0x68) - *(longlong *)(param_1 + 0x60)) + 0xc;
  return;
}

