
void Unwind_1801f9ba0(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x20) & 1) != 0) {
    *(uint *)(param_2 + 0x20) = *(uint *)(param_2 + 0x20) & 0xfffffffe;
    FUN_180061590(*(undefined8 *)(param_2 + 0x78));
  }
  return;
}

