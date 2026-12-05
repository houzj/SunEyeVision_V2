
void FUN_1801e7930(longlong param_1)

{
  int iVar1;
  
  iVar1 = *(int *)(param_1 + 0x20);
  *(undefined4 *)(param_1 + 0x20) = 0;
  *(int *)(param_1 + 0x18) = -iVar1;
  FUN_1801e51b0();
  FUN_1801e51b0(param_1);
  return;
}

