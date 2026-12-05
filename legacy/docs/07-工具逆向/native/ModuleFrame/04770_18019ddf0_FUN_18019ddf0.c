
void FUN_18019ddf0(void)

{
  DAT_1802b15e8 = operator_new(0x20);
  if (DAT_1802b15e8 != (undefined1 *)0x0) {
    *(undefined8 *)(DAT_1802b15e8 + 0x18) = 0xf;
    *(undefined8 *)(DAT_1802b15e8 + 0x10) = 0;
    *DAT_1802b15e8 = 0;
  }
  FUN_1801940c0(FUN_18019dda0);
  return;
}

