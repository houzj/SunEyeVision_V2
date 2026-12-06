
void Unwind_1801ec250(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x20) & 1) != 0) {
    *(uint *)(param_2 + 0x20) = *(uint *)(param_2 + 0x20) & 0xfffffffe;
    FUN_18003eec0(*(undefined8 *)(param_2 + 0x50));
  }
  return;
}

