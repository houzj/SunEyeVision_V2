
void FUN_18015245c(longlong param_1,longlong param_2)

{
  int *piVar1;
  uint uVar2;
  uint uVar3;
  
  func_0x0001801486c8(param_2);
  closesocket(*(undefined8 *)(param_2 + 0x40));
  if (((*(byte *)(param_2 + 0x38) & 0x40) == 0) || ((*(byte *)(param_2 + 0x38) & 0x20) == 0)) {
    piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
    *piVar1 = *piVar1 + 1;
  }
  uVar2 = *(uint *)(param_2 + 0x38);
  uVar3 = uVar2 & 0xffffffbf;
  *(uint *)(param_2 + 0x38) = uVar3 | 1;
  if ((*(int *)(param_2 + 0x48) == 0) && ((uVar2 & 4) == 0)) {
    *(uint *)(param_2 + 0x38) = uVar3 | 5;
    *(undefined8 *)(param_2 + 0x30) = *(undefined8 *)(param_1 + 0x58);
    *(longlong *)(param_1 + 0x58) = param_2;
  }
  return;
}

