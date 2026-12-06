
void Unwind_1801fef4f(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x40) & 8) != 0) {
    *(uint *)(param_2 + 0x40) = *(uint *)(param_2 + 0x40) & 0xfffffff7;
    FUN_180193c40(param_2 + 0xb8);
  }
  return;
}

