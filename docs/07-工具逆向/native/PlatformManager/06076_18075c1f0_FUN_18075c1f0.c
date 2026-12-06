
void FUN_18075c1f0(undefined8 param_1,longlong param_2)

{
  code *pcVar1;
  
  if (*(longlong *)(*(longlong *)(param_2 + 0x40) + 0x10) == 0) {
    free(*(undefined8 *)(param_2 + 0x48));
  }
  func_0x0001807464e2(0,0);
  pcVar1 = (code *)swi(3);
  (*pcVar1)();
  return;
}

