
void FUN_1806f0180(int param_1,undefined4 param_2,longlong param_3)

{
  byte *pbVar1;
  byte *pbVar2;
  undefined4 *puVar3;
  int iVar4;
  byte bVar5;
  uint uVar6;
  bool bVar8;
  undefined4 auStackX_10 [6];
  ulonglong uVar7;
  
  uVar6 = param_1 * 8 | 5;
  uVar7 = (ulonglong)uVar6;
  if (*(int *)(param_3 + 0x10) < 5) {
    FUN_1806f8c00(param_3);
  }
  else {
    pbVar1 = *(byte **)(param_3 + 8);
    pbVar2 = pbVar1;
    while (bVar5 = (byte)uVar7, 0x7f < uVar6) {
      uVar7 = uVar7 >> 7;
      *pbVar2 = bVar5 | 0x80;
      pbVar2 = pbVar2 + 1;
      uVar6 = (uint)uVar7;
    }
    *pbVar2 = bVar5;
    iVar4 = ((int)pbVar2 - (int)pbVar1) + 1;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar4;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar4;
  }
  bVar8 = *(uint *)(param_3 + 0x10) < 4;
  if (bVar8) {
    puVar3 = auStackX_10;
  }
  else {
    puVar3 = *(undefined4 **)(param_3 + 8);
  }
  *puVar3 = param_2;
  if (bVar8) {
    FUN_1806f8ae0(param_3,auStackX_10,4);
    return;
  }
  *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + 4;
  *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) + -4;
  return;
}

