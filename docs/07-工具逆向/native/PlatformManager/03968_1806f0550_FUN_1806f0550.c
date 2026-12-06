
void FUN_1806f0550(int param_1,longlong *param_2,longlong param_3)

{
  byte *pbVar1;
  byte *pbVar2;
  ulonglong uVar3;
  int iVar4;
  byte bVar5;
  uint uVar6;
  
  uVar6 = param_1 * 8 | 2;
  uVar3 = (ulonglong)uVar6;
  if (*(int *)(param_3 + 0x10) < 5) {
    FUN_1806f8c00(param_3);
  }
  else {
    pbVar1 = *(byte **)(param_3 + 8);
    pbVar2 = pbVar1;
    while (bVar5 = (byte)uVar3, 0x7f < uVar6) {
      uVar3 = uVar3 >> 7;
      *pbVar2 = bVar5 | 0x80;
      pbVar2 = pbVar2 + 1;
      uVar6 = (uint)uVar3;
    }
    *pbVar2 = bVar5;
    iVar4 = ((int)pbVar2 - (int)pbVar1) + 1;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar4;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar4;
  }
  uVar3 = (**(code **)(*param_2 + 0x70))(param_2);
  uVar6 = (uint)uVar3;
  if (*(int *)(param_3 + 0x10) < 5) {
    FUN_1806f8c00(param_3,uVar3 & 0xffffffff);
  }
  else {
    pbVar1 = *(byte **)(param_3 + 8);
    pbVar2 = pbVar1;
    while (bVar5 = (byte)uVar3, 0x7f < uVar6) {
      uVar3 = uVar3 >> 7 & 0x1ffffff;
      *pbVar2 = bVar5 | 0x80;
      pbVar2 = pbVar2 + 1;
      uVar6 = (uint)uVar3;
    }
    *pbVar2 = bVar5;
    iVar4 = ((int)pbVar2 - (int)pbVar1) + 1;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar4;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar4;
  }
                    /* WARNING: Could not recover jumptable at 0x0001806f0616. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_2 + 0x60))(param_2,param_3);
  return;
}

