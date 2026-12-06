
void FUN_18074fa2e(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x10000000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xefffffff;
    FUN_1805819f0(param_2 + 0x988);
  }
  return;
}

