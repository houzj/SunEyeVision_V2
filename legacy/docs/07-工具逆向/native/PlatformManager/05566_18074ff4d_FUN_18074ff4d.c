
void FUN_18074ff4d(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x80000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xfff7ffff;
    FUN_1805819f0(param_2 + 0x12c0);
  }
  return;
}

