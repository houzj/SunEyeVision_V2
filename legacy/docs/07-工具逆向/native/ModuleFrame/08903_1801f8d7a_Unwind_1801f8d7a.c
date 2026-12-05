
void Unwind_1801f8d7a(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x310) & 0x10) != 0) {
    *(uint *)(param_2 + 0x310) = *(uint *)(param_2 + 0x310) & 0xffffffef;
    FUN_1800feab0(param_2 + 0xf0);
  }
  return;
}

