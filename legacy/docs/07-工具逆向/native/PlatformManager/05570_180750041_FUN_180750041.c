
void FUN_180750041(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x800000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xff7fffff;
    FUN_1805819f0(param_2 + 0x16b0);
  }
  return;
}

