
void FUN_180750e39(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x4000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xffffbfff;
    FUN_1805819f0(param_2 + 0x13f0);
  }
  return;
}

