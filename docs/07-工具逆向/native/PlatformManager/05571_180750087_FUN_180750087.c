
void FUN_180750087(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x1000000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xfeffffff;
    FUN_1805819f0(param_2 + 0x1750);
  }
  return;
}

