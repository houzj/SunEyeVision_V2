
void FUN_180750c6e(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x40) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xffffffbf;
    FUN_1805819f0(param_2 + 0x11f0);
  }
  return;
}

