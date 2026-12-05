
void Unwind_1801f8ca1(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x310) & 2) != 0) {
    *(uint *)(param_2 + 0x310) = *(uint *)(param_2 + 0x310) & 0xfffffffd;
    FUN_1800feab0(param_2 + 0x110);
  }
  return;
}

