
void FUN_18074f88c(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x200000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xffdfffff;
    FUN_1805819f0(param_2 + 0x10a0);
  }
  return;
}

