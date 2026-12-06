
void FUN_18075c2a0(undefined8 param_1,longlong param_2)

{
  undefined8 *puVar1;
  code *pcVar2;
  
  puVar1 = *(undefined8 **)(param_2 + 0x50);
  if (0xf < (ulonglong)puVar1[3]) {
    func_0x000180745cac(*puVar1);
  }
  puVar1[3] = 0xf;
  puVar1[2] = 0;
  *(undefined1 *)puVar1 = 0;
  func_0x0001807464e2(0,0);
  pcVar2 = (code *)swi(3);
  (*pcVar2)();
  return;
}

