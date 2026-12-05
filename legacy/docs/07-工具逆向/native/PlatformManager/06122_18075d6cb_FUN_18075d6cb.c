
void FUN_18075d6cb(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x24) & 0x40) != 0) {
    *(uint *)(param_2 + 0x24) = *(uint *)(param_2 + 0x24) & 0xffffffbf;
    FUN_180577d70(param_2 + 0x98);
  }
  return;
}

