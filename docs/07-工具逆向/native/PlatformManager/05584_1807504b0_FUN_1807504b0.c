
void FUN_1807504b0(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x20) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xffffffdf;
    FUN_1805819f0(param_2 + 0x6d8);
  }
  return;
}

