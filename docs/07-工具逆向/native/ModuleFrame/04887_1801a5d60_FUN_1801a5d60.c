
undefined1 FUN_1801a5d60(longlong param_1,int param_2)

{
  undefined1 uVar1;
  int iVar2;
  int *piVar3;
  
  piVar3 = (int *)(param_1 + 0x28);
  uVar1 = *(undefined1 *)(param_1 + 0x24);
  *(longlong *)(param_1 + 8) = *(longlong *)(param_1 + 8) + (longlong)*(int *)(param_1 + 0x2c);
  *piVar3 = param_2;
  if (*(int *)(param_1 + 0x30) < *piVar3) {
    piVar3 = (int *)(param_1 + 0x30);
  }
  if (*piVar3 < *(int *)(param_1 + 0x18)) {
    iVar2 = *(int *)(param_1 + 0x18) - *piVar3;
    *(undefined1 *)(param_1 + 0x24) = 0;
    *(int *)(param_1 + 0x2c) = iVar2;
    *(longlong *)(param_1 + 8) = *(longlong *)(param_1 + 8) - (longlong)iVar2;
    *(int *)(param_1 + 0x38) = *(int *)(param_1 + 0x38) + 1;
    return uVar1;
  }
  *(int *)(param_1 + 0x38) = *(int *)(param_1 + 0x38) + 1;
  *(undefined4 *)(param_1 + 0x2c) = 0;
  *(undefined1 *)(param_1 + 0x24) = 0;
  return uVar1;
}

