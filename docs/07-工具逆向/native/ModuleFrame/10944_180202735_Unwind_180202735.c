
void Unwind_180202735(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x34) & 8) != 0) {
    *(uint *)(param_2 + 0x34) = *(uint *)(param_2 + 0x34) & 0xfffffff7;
    FUN_1800062c0(*(undefined8 *)(param_2 + 0x40));
  }
  return;
}

