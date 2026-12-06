
void FUN_180750357(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x40000000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xbfffffff;
    FUN_1805819f0(param_2 + 0x5b8);
  }
  return;
}

