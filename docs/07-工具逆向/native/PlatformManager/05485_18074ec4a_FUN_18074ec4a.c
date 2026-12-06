
void FUN_18074ec4a(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 4) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xfffffffb;
    FUN_1805819f0(param_2 + 0xce0);
  }
  return;
}

