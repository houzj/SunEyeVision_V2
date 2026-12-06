
undefined8 FUN_1801d7010(longlong param_1)

{
  byte bVar1;
  
  bVar1 = *(char *)(param_1 + 0x80) - 0x30;
  if ((bVar1 < 0x37) && ((0x7e0000007e03ffU >> ((longlong)(char)bVar1 & 0x3fU) & 1) != 0)) {
    FUN_1801d85a0();
    return 1;
  }
  return 0;
}

