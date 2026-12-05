
void FUN_18002bd80(longlong param_1)

{
  *(longlong *)(param_1 + 0x28) =
       (*(longlong *)(param_1 + 0x60) - *(longlong *)(param_1 + 0x58)) + 8;
  return;
}

