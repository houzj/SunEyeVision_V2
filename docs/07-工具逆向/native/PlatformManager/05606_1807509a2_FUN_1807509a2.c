
void FUN_1807509a2(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x8000000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xf7ffffff;
    FUN_1805819f0(param_2 + 0xc58);
  }
  return;
}

