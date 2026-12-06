
void Unwind_1801f9b60(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x30) & 1) != 0) {
    *(uint *)(param_2 + 0x30) = *(uint *)(param_2 + 0x30) & 0xfffffffe;
    FUN_180061590(*(undefined8 *)(param_2 + 0xb8));
  }
  return;
}

