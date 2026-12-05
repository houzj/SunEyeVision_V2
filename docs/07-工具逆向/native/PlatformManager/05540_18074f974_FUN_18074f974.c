
void FUN_18074f974(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x2000000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xfdffffff;
    FUN_1805819f0(param_2 + 0x10e0);
  }
  return;
}

