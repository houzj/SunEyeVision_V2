
void Unwind_180201e8a(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x24) & 0x20) != 0) {
    *(uint *)(param_2 + 0x24) = *(uint *)(param_2 + 0x24) & 0xffffffdf;
    FUN_1800062c0(param_2 + 0xf8);
  }
  return;
}

