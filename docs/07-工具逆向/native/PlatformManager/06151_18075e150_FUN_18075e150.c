
void FUN_18075e150(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x60) & 1) != 0) {
    *(uint *)(param_2 + 0x60) = *(uint *)(param_2 + 0x60) & 0xfffffffe;
    FUN_180577d70(*(undefined8 *)(param_2 + 0x80));
  }
  return;
}

