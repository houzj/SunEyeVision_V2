
void FUN_18074f54f(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x40) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xffffffbf;
    FUN_1805819f0(param_2 + 0x6e8);
  }
  return;
}

