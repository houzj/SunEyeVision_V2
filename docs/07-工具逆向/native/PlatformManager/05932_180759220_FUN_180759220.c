
void FUN_180759220(undefined8 param_1,longlong param_2)

{
  code *pcVar1;
  
  FUN_1806df580(*(undefined8 *)(param_2 + 0x70),*(undefined8 *)(param_2 + 0x90));
  func_0x0001807464e2(0,0);
  pcVar1 = (code *)swi(3);
  (*pcVar1)();
  return;
}

