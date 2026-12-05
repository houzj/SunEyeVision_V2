
void FUN_18075026f(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x4000000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xfbffffff;
    FUN_1805819f0(param_2 + 0x4b8);
  }
  return;
}

