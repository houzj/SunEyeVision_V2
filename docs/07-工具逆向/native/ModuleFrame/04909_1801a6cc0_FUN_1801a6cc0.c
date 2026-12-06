
void FUN_1801a6cc0(longlong param_1)

{
  int iVar1;
  int *piVar2;
  
  *(longlong *)(param_1 + 8) = *(longlong *)(param_1 + 8) + (longlong)*(int *)(param_1 + 0x2c);
  piVar2 = (int *)(param_1 + 0x28);
  if (*(int *)(param_1 + 0x30) < *(int *)(param_1 + 0x28)) {
    piVar2 = (int *)(param_1 + 0x30);
  }
  if (*piVar2 < *(int *)(param_1 + 0x18)) {
    iVar1 = *(int *)(param_1 + 0x18) - *piVar2;
    *(int *)(param_1 + 0x2c) = iVar1;
    *(longlong *)(param_1 + 8) = *(longlong *)(param_1 + 8) - (longlong)iVar1;
    return;
  }
  *(undefined4 *)(param_1 + 0x2c) = 0;
  return;
}

