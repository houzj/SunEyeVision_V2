
void FUN_18075bd3c(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x28) & 2) != 0) {
    *(uint *)(param_2 + 0x28) = *(uint *)(param_2 + 0x28) & 0xfffffffd;
    FUN_1806e55d0(param_2 + 0x78);
  }
  return;
}

