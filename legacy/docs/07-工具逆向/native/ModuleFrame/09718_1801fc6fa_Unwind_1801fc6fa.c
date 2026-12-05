
void Unwind_1801fc6fa(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x20) & 1) != 0) {
    *(uint *)(param_2 + 0x20) = *(uint *)(param_2 + 0x20) & 0xfffffffe;
    FUN_18001d910(*(undefined8 *)(param_2 + 0x90));
  }
  return;
}

