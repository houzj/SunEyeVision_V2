
void FUN_18075e0dc(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x24) & 4) != 0) {
    *(uint *)(param_2 + 0x24) = *(uint *)(param_2 + 0x24) & 0xfffffffb;
    FUN_1806e55d0(param_2 + 0x30);
  }
  return;
}

