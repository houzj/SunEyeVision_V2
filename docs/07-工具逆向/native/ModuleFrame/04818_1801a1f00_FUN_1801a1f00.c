
void FUN_1801a1f00(longlong param_1,longlong *param_2,longlong param_3)

{
  byte *pbVar1;
  byte *pbVar2;
  uint uVar3;
  longlong *plVar4;
  ulonglong uVar5;
  int iVar6;
  byte bVar7;
  
  plVar4 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  if (*(int *)(param_3 + 0x10) < 5) {
    FUN_1801a72e0(param_3,0xb);
  }
  else {
    **(undefined1 **)(param_3 + 8) = 0xb;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + 1;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) + -1;
  }
  if (*(int *)(param_3 + 0x10) < 5) {
    FUN_1801a72e0(param_3,0x10);
  }
  else {
    **(undefined1 **)(param_3 + 8) = 0x10;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + 1;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) + -1;
  }
  uVar3 = *(uint *)(param_1 + 0x38);
  uVar5 = (ulonglong)uVar3;
  if (*(int *)(param_3 + 0x10) < 5) {
    FUN_1801a72e0(param_3);
  }
  else {
    pbVar1 = *(byte **)(param_3 + 8);
    pbVar2 = pbVar1;
    while (bVar7 = (byte)uVar5, 0x7f < uVar3) {
      uVar5 = uVar5 >> 7;
      *pbVar2 = bVar7 | 0x80;
      pbVar2 = pbVar2 + 1;
      uVar3 = (uint)uVar5;
    }
    *pbVar2 = bVar7;
    iVar6 = ((int)pbVar2 - (int)pbVar1) + 1;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar6;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar6;
  }
  if (*(int *)(param_3 + 0x10) < 5) {
    FUN_1801a72e0(param_3,0x1a);
  }
  else {
    **(undefined1 **)(param_3 + 8) = 0x1a;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + 1;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) + -1;
  }
  plVar4 = (longlong *)(**(code **)(*plVar4 + 0xd0))(plVar4,param_2,param_1,0);
  uVar5 = (**(code **)(*plVar4 + 0x70))(plVar4);
  uVar3 = (uint)uVar5;
  if (*(int *)(param_3 + 0x10) < 5) {
    FUN_1801a72e0(param_3,uVar5 & 0xffffffff);
  }
  else {
    pbVar1 = *(byte **)(param_3 + 8);
    pbVar2 = pbVar1;
    while (bVar7 = (byte)uVar5, 0x7f < uVar3) {
      uVar5 = uVar5 >> 7 & 0x1ffffff;
      *pbVar2 = bVar7 | 0x80;
      pbVar2 = pbVar2 + 1;
      uVar3 = (uint)uVar5;
    }
    *pbVar2 = bVar7;
    iVar6 = ((int)pbVar2 - (int)pbVar1) + 1;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar6;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar6;
  }
  (**(code **)(*plVar4 + 0x60))(plVar4,param_3);
  if (*(int *)(param_3 + 0x10) < 5) {
    FUN_1801a72e0(param_3,0xc);
  }
  else {
    **(undefined1 **)(param_3 + 8) = 0xc;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + 1;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) + -1;
  }
  return;
}

