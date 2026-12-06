
void FUN_18074f71a(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x4000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xffffbfff;
    FUN_1805819f0(param_2 + 0x7e8);
  }
  return;
}

