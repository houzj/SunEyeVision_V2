
void Unwind_1801f8cea(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x310) & 4) != 0) {
    *(uint *)(param_2 + 0x310) = *(uint *)(param_2 + 0x310) & 0xfffffffb;
    FUN_1800feab0(param_2 + 0x150);
  }
  return;
}

