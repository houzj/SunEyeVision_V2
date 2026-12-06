
void FUN_18074f3cb(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x80000000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0x7fffffff;
    FUN_1805819f0(param_2 + 0x17a0);
  }
  return;
}

