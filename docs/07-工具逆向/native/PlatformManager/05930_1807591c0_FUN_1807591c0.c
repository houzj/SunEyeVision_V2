
void FUN_1807591c0(undefined8 param_1,longlong param_2)

{
  code *pcVar1;
  
  FUN_1806df520(*(undefined8 *)(param_2 + 0x60),*(undefined8 *)(param_2 + 0x78));
  func_0x0001807464e2(0,0);
  pcVar1 = (code *)swi(3);
  (*pcVar1)();
  return;
}

