
void FUN_180750a60(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x10000000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xefffffff;
    FUN_1805819f0(param_2 + 0xfb0);
  }
  return;
}

