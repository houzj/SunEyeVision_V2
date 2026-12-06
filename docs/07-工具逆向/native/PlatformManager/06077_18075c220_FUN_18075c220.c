
void FUN_18075c220(undefined8 param_1,longlong param_2)

{
  code *pcVar1;
  
  if (*(longlong *)(*(longlong *)(param_2 + 0x80) + 0x18) == 0) {
    free(*(undefined8 *)(param_2 + 0x98));
  }
  func_0x0001807464e2(0);
  func_0x0001807464e2(0,0);
  pcVar1 = (code *)swi(3);
  (*pcVar1)();
  return;
}

