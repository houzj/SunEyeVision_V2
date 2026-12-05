
int FUN_180574a70(longlong param_1)

{
  int iVar1;
  int iVar2;
  int iVar3;
  longlong lVar4;
  ulonglong uVar5;
  int iVar6;
  int iVar7;
  int iVar8;
  int iVar9;
  int iVar10;
  uint uVar11;
  int iVar12;
  int iVar13;
  
  if ((~*(uint *)(param_1 + 0x10) & 0x7f) == 0) {
    iVar12 = 1;
    if ((uint)(*(int *)(param_1 + 0x18) >> 0x1f ^ *(int *)(param_1 + 0x18) * 2) < 0x80) {
      iVar13 = 1;
    }
    else {
      iVar13 = func_0x0001806f88b0();
    }
    if ((uint)(*(int *)(param_1 + 0x1c) >> 0x1f ^ *(int *)(param_1 + 0x1c) * 2) < 0x80) {
      iVar6 = 1;
    }
    else {
      iVar6 = func_0x0001806f88b0();
    }
    lVar4 = *(longlong *)(param_1 + 0x20);
    uVar5 = *(ulonglong *)(lVar4 + 0x10);
    if ((uint)uVar5 < 0x80) {
      iVar7 = 1;
    }
    else {
      iVar7 = func_0x0001806f88b0(uVar5 & 0xffffffff);
    }
    iVar1 = *(int *)(lVar4 + 0x10);
    lVar4 = *(longlong *)(param_1 + 0x28);
    uVar5 = *(ulonglong *)(lVar4 + 0x10);
    if ((uint)uVar5 < 0x80) {
      iVar8 = 1;
    }
    else {
      iVar8 = func_0x0001806f88b0(uVar5 & 0xffffffff);
    }
    iVar2 = *(int *)(lVar4 + 0x10);
    lVar4 = *(longlong *)(param_1 + 0x30);
    uVar5 = *(ulonglong *)(lVar4 + 0x10);
    if ((uint)uVar5 < 0x80) {
      iVar9 = 1;
    }
    else {
      iVar9 = func_0x0001806f88b0(uVar5 & 0xffffffff);
    }
    iVar3 = *(int *)(lVar4 + 0x10);
    if ((uint)(*(int *)(param_1 + 0x40) >> 0x1f ^ *(int *)(param_1 + 0x40) * 2) < 0x80) {
      iVar10 = 1;
    }
    else {
      iVar10 = func_0x0001806f88b0();
    }
    uVar11 = FUN_1805730d0(*(undefined8 *)(param_1 + 0x38));
    if (0x7f < uVar11) {
      iVar12 = func_0x0001806f88b0(uVar11);
    }
    iVar12 = iVar12 + uVar11 +
             iVar10 + iVar3 + iVar9 + iVar6 + iVar13 + 7 + iVar1 + iVar7 + iVar2 + iVar8;
  }
  else {
    iVar12 = FUN_1805748f0();
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar13 = FUN_1806f0fc0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar12 = iVar12 + iVar13;
  }
  *(int *)(param_1 + 0x14) = iVar12;
  return iVar12;
}

