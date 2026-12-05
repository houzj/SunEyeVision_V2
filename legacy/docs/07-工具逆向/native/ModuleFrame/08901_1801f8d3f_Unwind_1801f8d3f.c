
void Unwind_1801f8d3f(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x310) & 8) != 0) {
    *(uint *)(param_2 + 0x310) = *(uint *)(param_2 + 0x310) & 0xfffffff7;
    FUN_1800feab0(param_2 + 0x90);
  }
  return;
}

