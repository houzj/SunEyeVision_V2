
undefined8 FUN_180728c40(longlong param_1)

{
  byte bVar1;
  
  bVar1 = *(char *)(param_1 + 0x80) - 0x30;
  if ((bVar1 < 0x37) && ((0x7e0000007e03ffU >> ((longlong)(char)bVar1 & 0x3fU) & 1) != 0)) {
    func_0x00018072a1d0();
    return 1;
  }
  return 0;
}

