
void Unwind_180201d9a(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x24) & 2) != 0) {
    *(uint *)(param_2 + 0x24) = *(uint *)(param_2 + 0x24) & 0xfffffffd;
    FUN_180193c40(param_2 + 0xf8);
  }
  return;
}

