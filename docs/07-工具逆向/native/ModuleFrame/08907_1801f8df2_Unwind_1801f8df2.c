
void Unwind_1801f8df2(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x310) & 0x40) != 0) {
    *(uint *)(param_2 + 0x310) = *(uint *)(param_2 + 0x310) & 0xffffffbf;
    FUN_1800feab0(param_2 + 0x120);
  }
  return;
}

