
void Unwind_1801f8c66(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x310) & 1) != 0) {
    *(uint *)(param_2 + 0x310) = *(uint *)(param_2 + 0x310) & 0xfffffffe;
    FUN_1800feab0(param_2 + 0xb0);
  }
  return;
}

