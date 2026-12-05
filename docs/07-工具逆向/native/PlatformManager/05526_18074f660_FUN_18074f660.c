
void FUN_18074f660(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x800) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xfffff7ff;
    FUN_1805819f0(param_2 + 0x16a0);
  }
  return;
}

