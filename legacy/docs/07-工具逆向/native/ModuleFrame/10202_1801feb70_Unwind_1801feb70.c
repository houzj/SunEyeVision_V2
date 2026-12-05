
void Unwind_1801feb70(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x60) & 1) != 0) {
    *(uint *)(param_2 + 0x60) = *(uint *)(param_2 + 0x60) & 0xfffffffe;
    FUN_1800062c0(*(undefined8 *)(param_2 + 0x70));
  }
  return;
}

