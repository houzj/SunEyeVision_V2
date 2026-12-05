
void FUN_18075df75(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x34) & 8) != 0) {
    *(uint *)(param_2 + 0x34) = *(uint *)(param_2 + 0x34) & 0xfffffff7;
    FUN_180577d70(*(undefined8 *)(param_2 + 0x40));
  }
  return;
}

