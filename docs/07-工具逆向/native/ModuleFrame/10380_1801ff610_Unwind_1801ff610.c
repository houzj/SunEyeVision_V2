
void Unwind_1801ff610(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x20) & 1) != 0) {
    *(uint *)(param_2 + 0x20) = *(uint *)(param_2 + 0x20) & 0xfffffffe;
    thunk_FUN_18008d790(*(undefined8 *)(param_2 + 0x40));
  }
  return;
}

