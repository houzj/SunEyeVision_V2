
void FUN_180750cf5(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x100) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xfffffeff;
    FUN_1805819f0(param_2 + 0x12b0);
  }
  return;
}

