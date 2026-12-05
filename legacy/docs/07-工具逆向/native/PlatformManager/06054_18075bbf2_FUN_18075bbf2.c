
void FUN_18075bbf2(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x24) & 8) != 0) {
    *(uint *)(param_2 + 0x24) = *(uint *)(param_2 + 0x24) & 0xfffffff7;
    FUN_1806e55d0(param_2 + 0x50);
  }
  return;
}

