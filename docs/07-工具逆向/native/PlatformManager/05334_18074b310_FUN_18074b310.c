
void FUN_18074b310(undefined8 param_1,longlong param_2)

{
  code *pcVar1;
  
  FUN_1805a1ad0(*(undefined8 *)(param_2 + 0x50),*(undefined8 *)(param_2 + 0x20));
  func_0x0001807464e2(0,0);
  pcVar1 = (code *)swi(3);
  (*pcVar1)();
  return;
}

