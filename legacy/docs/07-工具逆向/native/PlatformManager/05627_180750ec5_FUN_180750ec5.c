
void FUN_180750ec5(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x10000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xfffeffff;
    FUN_1805819f0(param_2 + 0x14b0);
  }
  return;
}

