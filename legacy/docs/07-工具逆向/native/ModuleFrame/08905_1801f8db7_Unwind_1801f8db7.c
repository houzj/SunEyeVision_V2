
void Unwind_1801f8db7(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x310) & 0x20) != 0) {
    *(uint *)(param_2 + 0x310) = *(uint *)(param_2 + 0x310) & 0xffffffdf;
    FUN_1800feab0(param_2 + 0xc0);
  }
  return;
}

