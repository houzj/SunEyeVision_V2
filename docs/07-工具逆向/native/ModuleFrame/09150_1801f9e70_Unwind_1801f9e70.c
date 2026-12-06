
void Unwind_1801f9e70(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x30) & 1) != 0) {
    *(uint *)(param_2 + 0x30) = *(uint *)(param_2 + 0x30) & 0xfffffffe;
    FUN_18001ede0(*(undefined8 *)(param_2 + 0xe8));
  }
  return;
}

