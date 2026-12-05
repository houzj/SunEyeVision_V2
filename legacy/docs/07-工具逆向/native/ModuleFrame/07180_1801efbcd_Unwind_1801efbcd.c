
void Unwind_1801efbcd(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x40) & 4) != 0) {
    *(uint *)(param_2 + 0x40) = *(uint *)(param_2 + 0x40) & 0xfffffffb;
    FUN_1800062c0(param_2 + 0xa0);
  }
  return;
}

