
void FUN_180750d7f(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x800) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xfffff7ff;
    FUN_1805819f0(param_2 + 0x12d0);
  }
  return;
}

