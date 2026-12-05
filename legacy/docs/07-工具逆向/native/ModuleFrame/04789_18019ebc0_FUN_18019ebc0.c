
void FUN_18019ebc0(uint param_1,longlong param_2)

{
  byte *pbVar1;
  byte *pbVar2;
  int iVar3;
  
  if ((int)param_1 < 0) {
    FUN_1801a7350(param_2,(longlong)(int)param_1);
    return;
  }
  if (4 < *(int *)(param_2 + 0x10)) {
    pbVar1 = *(byte **)(param_2 + 8);
    pbVar2 = pbVar1;
    for (; 0x7f < param_1; param_1 = param_1 >> 7) {
      *pbVar2 = (byte)param_1 | 0x80;
      pbVar2 = pbVar2 + 1;
    }
    *pbVar2 = (byte)param_1;
    iVar3 = ((int)pbVar2 - (int)pbVar1) + 1;
    *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + (longlong)iVar3;
    *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) - iVar3;
    return;
  }
  FUN_1801a72e0(param_2,param_1);
  return;
}

