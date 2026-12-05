
void Unwind_180201ecb(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x24) & 0x40) != 0) {
    *(uint *)(param_2 + 0x24) = *(uint *)(param_2 + 0x24) & 0xffffffbf;
    FUN_1800062c0(param_2 + 0x98);
  }
  return;
}

