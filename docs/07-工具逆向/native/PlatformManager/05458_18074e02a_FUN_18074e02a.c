
void FUN_18074e02a(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x40) & 2) != 0) {
    *(uint *)(param_2 + 0x40) = *(uint *)(param_2 + 0x40) & 0xfffffffd;
    FUN_1805819f0(param_2 + 0xa0);
  }
  return;
}

