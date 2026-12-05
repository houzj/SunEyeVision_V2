
void FUN_180750013(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x400000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xffbfffff;
    FUN_1805819f0(param_2 + 0x16d0);
  }
  return;
}

