
void FUN_18075e0b6(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x24) & 2) != 0) {
    *(uint *)(param_2 + 0x24) = *(uint *)(param_2 + 0x24) & 0xfffffffd;
    FUN_1806e55d0(param_2 + 0x30);
  }
  return;
}

