
undefined8 FUN_1806a92b0(void)

{
  if ((uRam00000001809768f4 & 1) == 0) {
    uRam00000001809768f4 = uRam00000001809768f4 | 1;
    uRam00000001809768f8 = 0;
    uRam0000000180976900 = 0;
    uRam0000000180976900 = CreateEventW(0,0,0,0);
    FUN_180745c88(FUN_18075f6f0);
  }
  return 0x1809768f8;
}

