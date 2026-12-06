
void FUN_180748c5c(undefined8 param_1,longlong param_2)

{
  undefined8 *puVar1;
  code *pcVar2;
  
  puVar1 = (undefined8 *)**(undefined8 **)(param_2 + 0x40);
  FUN_18059fde0(*(undefined8 **)(param_2 + 0x40),param_2 + 0x50,*puVar1,puVar1);
  func_0x0001807464e2(0,0);
  pcVar2 = (code *)swi(3);
  (*pcVar2)();
  return;
}

