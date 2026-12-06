
int FUN_180005930(longlong param_1)

{
  int iVar1;
  longlong lVar2;
  ulonglong uVar3;
  int iVar4;
  int iVar5;
  int iVar6;
  int iVar7;
  
  if ((~*(uint *)(param_1 + 0x10) & 0xf) == 0) {
    iVar6 = 1;
    if ((uint)(*(int *)(param_1 + 0x20) >> 0x1f ^ *(int *)(param_1 + 0x20) * 2) < 0x80) {
      iVar7 = 1;
    }
    else {
      iVar7 = FUN_1801a6f90();
    }
    lVar2 = *(longlong *)(param_1 + 0x18);
    uVar3 = *(ulonglong *)(lVar2 + 0x10);
    if ((uint)uVar3 < 0x80) {
      iVar4 = 1;
    }
    else {
      iVar4 = FUN_1801a6f90(uVar3 & 0xffffffff);
    }
    iVar1 = *(int *)(lVar2 + 0x10);
    if ((uint)(*(int *)(param_1 + 0x24) >> 0x1f ^ *(int *)(param_1 + 0x24) * 2) < 0x80) {
      iVar5 = 1;
    }
    else {
      iVar5 = FUN_1801a6f90();
    }
    lVar2 = *(longlong *)(param_1 + 0x28);
    uVar3 = *(ulonglong *)(lVar2 + 0x10);
    if (0x7f < (uint)uVar3) {
      iVar6 = FUN_1801a6f90(uVar3 & 0xffffffff);
    }
    iVar6 = iVar6 + *(int *)(lVar2 + 0x10) + iVar5 + iVar1 + iVar4 + iVar7 + 4;
  }
  else {
    iVar6 = FUN_180005830();
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar7 = FUN_18019f750(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar6 = iVar6 + iVar7;
  }
  *(int *)(param_1 + 0x14) = iVar6;
  return iVar6;
}

