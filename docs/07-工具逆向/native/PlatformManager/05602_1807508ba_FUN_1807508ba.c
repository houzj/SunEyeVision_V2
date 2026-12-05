
void FUN_1807508ba(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x800000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xff7fffff;
    FUN_1805819f0(param_2 + 0xb58);
  }
  return;
}

