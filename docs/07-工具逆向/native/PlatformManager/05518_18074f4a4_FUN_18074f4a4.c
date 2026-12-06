
void FUN_18074f4a4(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 8) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xfffffff7;
    FUN_1805819f0(param_2 + 0x1680);
  }
  return;
}

