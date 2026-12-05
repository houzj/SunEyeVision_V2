
void FUN_1807502f9(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x20000000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xdfffffff;
    FUN_1805819f0(param_2 + 0x4d8);
  }
  return;
}

