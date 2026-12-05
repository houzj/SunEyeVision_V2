
void FUN_180750e0b(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x2000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xffffdfff;
    FUN_1805819f0(param_2 + 0x1390);
  }
  return;
}

