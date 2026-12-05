
void FUN_180750c45(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x20) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xffffffdf;
    FUN_1805819f0(param_2 + 0x1190);
  }
  return;
}

