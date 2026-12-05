
void FUN_18074e460(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x40) & 1) != 0) {
    *(uint *)(param_2 + 0x40) = *(uint *)(param_2 + 0x40) & 0xfffffffe;
    FUN_1805819f0(*(undefined8 *)(param_2 + 0xa8));
  }
  return;
}

