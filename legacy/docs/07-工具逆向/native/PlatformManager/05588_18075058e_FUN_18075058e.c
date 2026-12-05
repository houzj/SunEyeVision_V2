
void FUN_18075058e(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x200) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xfffffdff;
    FUN_1805819f0(param_2 + 0x7d8);
  }
  return;
}

