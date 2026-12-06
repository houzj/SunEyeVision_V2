
void FUN_180750c97(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 0x80) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xffffff7f;
    FUN_1805819f0(param_2 + 0x11d0);
  }
  return;
}

