
void FUN_180746938(void)

{
  undefined8 *puVar1;
  
  for (puVar1 = (undefined8 *)&UNK_180801a58; puVar1 < &UNK_180801a58; puVar1 = puVar1 + 1) {
    if ((code *)*puVar1 != (code *)0x0) {
      (*(code *)*puVar1)();
    }
  }
  return;
}

