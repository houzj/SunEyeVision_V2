
void FUN_180750ef3(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x20000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xfffdffff;
    FUN_1805819f0(param_2 + 0x1490);
  }
  return;
}

