
void FUN_180751009(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x400000) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xffbfffff;
    FUN_1805819f0(param_2 + 0x15f0);
  }
  return;
}

