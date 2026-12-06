
void FUN_18075a91d(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x38) & 2) != 0) {
    *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) & 0xfffffffd;
    FUN_1806e55d0(param_2 + 0x160);
  }
  return;
}

