
void FUN_18074e3f0(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x70) & 1) != 0) {
    *(uint *)(param_2 + 0x70) = *(uint *)(param_2 + 0x70) & 0xfffffffe;
    FUN_1805819f0(*(undefined8 *)(param_2 + 0xe8));
  }
  return;
}

