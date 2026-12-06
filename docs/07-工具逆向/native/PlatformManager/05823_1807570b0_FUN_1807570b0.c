
void FUN_1807570b0(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x24) & 1) != 0) {
    *(uint *)(param_2 + 0x24) = *(uint *)(param_2 + 0x24) & 0xfffffffe;
    FUN_180577d70(*(undefined8 *)(param_2 + 0x38));
  }
  return;
}

