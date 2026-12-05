
void FUN_18019e530(char param_1,longlong param_2)

{
  byte *pbVar1;
  int iVar2;
  byte *pbVar3;
  bool bVar4;
  
  bVar4 = param_1 != '\0';
  if (*(int *)(param_2 + 0x10) < 5) {
    FUN_1801a72e0(param_2);
    return;
  }
  pbVar1 = *(byte **)(param_2 + 8);
  pbVar3 = pbVar1;
  if (0x7fU < bVar4) {
    pbVar3 = pbVar1 + 1;
    *pbVar1 = bVar4 | 0x80;
  }
  *pbVar3 = 0x7fU >= bVar4 && bVar4;
  iVar2 = ((int)pbVar3 - (int)pbVar1) + 1;
  *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + (longlong)iVar2;
  *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) - iVar2;
  return;
}

