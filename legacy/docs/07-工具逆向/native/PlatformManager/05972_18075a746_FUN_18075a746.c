
void FUN_18075a746(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x40) & 4) != 0) {
    *(uint *)(param_2 + 0x40) = *(uint *)(param_2 + 0x40) & 0xfffffffb;
    FUN_1806e55d0(param_2 + 0xb8);
  }
  return;
}

