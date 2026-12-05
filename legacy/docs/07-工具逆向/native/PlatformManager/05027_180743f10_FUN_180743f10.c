
void FUN_180743f10(void)

{
  code *pcVar1;
  
  FUN_180745360(2);
  pcVar1 = (code *)swi(3);
  (*pcVar1)();
  return;
}

