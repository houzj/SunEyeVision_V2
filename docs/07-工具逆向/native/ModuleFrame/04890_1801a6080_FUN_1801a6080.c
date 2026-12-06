
void FUN_1801a6080(longlong param_1,undefined4 param_2)

{
  int iVar1;
  int *piVar2;
  
  *(undefined4 *)(param_1 + 0x28) = param_2;
  *(longlong *)(param_1 + 8) = *(longlong *)(param_1 + 8) + (longlong)*(int *)(param_1 + 0x2c);
  piVar2 = (int *)(param_1 + 0x28);
  if (*(int *)(param_1 + 0x30) < *(int *)(param_1 + 0x28)) {
    piVar2 = (int *)(param_1 + 0x30);
  }
  iVar1 = *piVar2;
  *(undefined1 *)(param_1 + 0x24) = 0;
  if (iVar1 < *(int *)(param_1 + 0x18)) {
    iVar1 = *(int *)(param_1 + 0x18) - iVar1;
    *(int *)(param_1 + 0x2c) = iVar1;
    *(longlong *)(param_1 + 8) = *(longlong *)(param_1 + 8) - (longlong)iVar1;
    return;
  }
  *(undefined4 *)(param_1 + 0x2c) = 0;
  return;
}

