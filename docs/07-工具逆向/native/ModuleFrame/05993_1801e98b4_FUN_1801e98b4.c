
void FUN_1801e98b4(void)

{
  undefined8 *puVar1;
  
  for (puVar1 = &DAT_180252f80; puVar1 < &DAT_180252f80; puVar1 = puVar1 + 1) {
    if ((code *)*puVar1 != (code *)0x0) {
      (*(code *)*puVar1)();
    }
  }
  return;
}

