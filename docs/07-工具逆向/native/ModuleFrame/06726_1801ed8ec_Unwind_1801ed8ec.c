
void Unwind_1801ed8ec(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x68) & 1) != 0) {
    *(uint *)(param_2 + 0x68) = *(uint *)(param_2 + 0x68) & 0xfffffffe;
    FUN_18003eec0(*(undefined8 *)(param_2 + 0xf0));
  }
  return;
}

