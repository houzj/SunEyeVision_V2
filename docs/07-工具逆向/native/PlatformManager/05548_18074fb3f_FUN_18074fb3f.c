
void FUN_18074fb3f(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 2) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xfffffffd;
    FUN_1805819f0(param_2 + 0x1160);
  }
  return;
}

