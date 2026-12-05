
void FUN_18075b7d0(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x20) & 1) != 0) {
    *(uint *)(param_2 + 0x20) = *(uint *)(param_2 + 0x20) & 0xfffffffe;
    FUN_1806bad00(*(undefined8 *)(param_2 + 0x48));
  }
  return;
}

