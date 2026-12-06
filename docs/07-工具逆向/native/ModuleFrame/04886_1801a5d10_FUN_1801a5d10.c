
undefined1 FUN_1801a5d10(longlong param_1,int param_2)

{
  undefined1 uVar1;
  int iVar2;
  int *piVar3;
  
  uVar1 = *(undefined1 *)(param_1 + 0x24);
  *(longlong *)(param_1 + 8) = *(longlong *)(param_1 + 8) + (longlong)*(int *)(param_1 + 0x2c);
  *(int *)(param_1 + 0x28) = param_2;
  piVar3 = (int *)(param_1 + 0x28);
  if (*(int *)(param_1 + 0x30) < param_2) {
    piVar3 = (int *)(param_1 + 0x30);
  }
  iVar2 = *piVar3;
  *(undefined1 *)(param_1 + 0x24) = 0;
  if (iVar2 < *(int *)(param_1 + 0x18)) {
    iVar2 = *(int *)(param_1 + 0x18) - iVar2;
    *(int *)(param_1 + 0x2c) = iVar2;
    *(longlong *)(param_1 + 8) = *(longlong *)(param_1 + 8) - (longlong)iVar2;
    return uVar1;
  }
  *(undefined4 *)(param_1 + 0x2c) = 0;
  return uVar1;
}

