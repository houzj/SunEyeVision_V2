
void FUN_18074f632(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x400) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xfffffbff;
    FUN_1805819f0(param_2 + 0x768);
  }
  return;
}

