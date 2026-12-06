
int FUN_1801b6770(longlong param_1)

{
  longlong lVar1;
  ulonglong uVar2;
  int iVar3;
  uint uVar4;
  int iVar5;
  int iVar6;
  
  iVar6 = 0;
  if ((*(byte *)(param_1 + 0x10) & 7) != 0) {
    iVar5 = 1;
    if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
      lVar1 = *(longlong *)(param_1 + 0x18);
      uVar2 = *(ulonglong *)(lVar1 + 0x10);
      if ((uint)uVar2 < 0x80) {
        iVar6 = 1;
      }
      else {
        iVar6 = FUN_1801a6f90(uVar2 & 0xffffffff);
      }
      iVar6 = *(int *)(lVar1 + 0x10) + 1 + iVar6;
    }
    if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
      if ((int)*(uint *)(param_1 + 0x28) < 0) {
        iVar3 = 10;
      }
      else if (*(uint *)(param_1 + 0x28) < 0x80) {
        iVar3 = 1;
      }
      else {
        iVar3 = FUN_1801a6f90();
      }
      iVar6 = iVar6 + 1 + iVar3;
    }
    if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
      uVar4 = FUN_1801b6850(*(undefined8 *)(param_1 + 0x20));
      if (0x7f < uVar4) {
        iVar5 = FUN_1801a6f90(uVar4);
      }
      iVar6 = iVar6 + 1 + iVar5 + uVar4;
    }
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar5 = FUN_18019f750(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar6 = iVar6 + iVar5;
  }
  *(int *)(param_1 + 0x14) = iVar6;
  return iVar6;
}

