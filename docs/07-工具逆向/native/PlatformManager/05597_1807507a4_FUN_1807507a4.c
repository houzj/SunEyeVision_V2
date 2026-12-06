
void FUN_1807507a4(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x40000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xfffbffff;
    FUN_1805819f0(param_2 + 0xa78);
  }
  return;
}

