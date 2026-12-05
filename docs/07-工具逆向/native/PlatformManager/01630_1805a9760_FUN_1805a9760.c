
void FUN_1805a9760(longlong param_1)

{
  undefined8 uVar1;
  
  uVar1 = GetTickCount64();
  *(undefined1 *)(param_1 + 0x100) = 0;
  *(undefined8 *)(param_1 + 0x108) = uVar1;
  return;
}

