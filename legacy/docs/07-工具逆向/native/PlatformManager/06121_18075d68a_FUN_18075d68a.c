
void FUN_18075d68a(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x24) & 0x20) != 0) {
    *(uint *)(param_2 + 0x24) = *(uint *)(param_2 + 0x24) & 0xffffffdf;
    FUN_180577d70(param_2 + 0xf8);
  }
  return;
}

