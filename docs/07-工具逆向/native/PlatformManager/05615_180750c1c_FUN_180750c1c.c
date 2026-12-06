
void FUN_180750c1c(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x10) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xffffffef;
    FUN_1805819f0(param_2 + 0x11b0);
  }
  return;
}

