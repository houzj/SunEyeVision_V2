
void Unwind_1801fc26a(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x30) & 1) != 0) {
    *(uint *)(param_2 + 0x30) = *(uint *)(param_2 + 0x30) & 0xfffffffe;
    FUN_18001d910(*(undefined8 *)(param_2 + 0xa0));
  }
  return;
}

