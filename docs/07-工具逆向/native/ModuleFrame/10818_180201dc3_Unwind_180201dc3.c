
void Unwind_180201dc3(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x24) & 4) != 0) {
    *(uint *)(param_2 + 0x24) = *(uint *)(param_2 + 0x24) & 0xfffffffb;
    FUN_1800062c0(param_2 + 0x98);
  }
  return;
}

