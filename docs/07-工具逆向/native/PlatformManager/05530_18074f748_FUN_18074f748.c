
void FUN_18074f748(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x8000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xffff7fff;
    FUN_1805819f0(param_2 + 0x17c0);
  }
  return;
}

