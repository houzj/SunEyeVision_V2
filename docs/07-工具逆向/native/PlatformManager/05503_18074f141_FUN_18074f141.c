
void FUN_18074f141(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x100000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xffefffff;
    FUN_1805819f0(param_2 + 0x488);
  }
  return;
}

