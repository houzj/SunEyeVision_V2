
void FUN_18019dda0(void)

{
  undefined8 *puVar1;
  
  puVar1 = DAT_1802b15e8;
  if (DAT_1802b15e8 != (undefined8 *)0x0) {
    if (0xf < (ulonglong)DAT_1802b15e8[3]) {
      operator_delete((void *)*DAT_1802b15e8);
    }
    puVar1[3] = 0xf;
    puVar1[2] = 0;
    *(undefined1 *)puVar1 = 0;
    operator_delete(puVar1);
    return;
  }
  return;
}

