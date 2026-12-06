
void FUN_1801bc8c0(longlong param_1,longlong param_2)

{
  ulonglong uVar1;
  undefined8 uVar2;
  ulonglong uVar3;
  int iVar4;
  longlong lVar5;
  
  if (param_2 == param_1) {
    FUN_18019de30("D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.pb.cc",0x17d2);
  }
  iVar4 = *(int *)(param_2 + 0x28);
  if (iVar4 != 0) {
    lVar5 = *(longlong *)(param_2 + 0x30);
    uVar2 = FUN_1801a3d40(param_1 + 0x20,iVar4);
    FUN_1801b4210(param_1 + 0x20,uVar2,lVar5 + 8,iVar4,
                  **(int **)(param_1 + 0x30) - *(int *)(param_1 + 0x28));
    iVar4 = *(int *)(param_1 + 0x28) + iVar4;
    *(int *)(param_1 + 0x28) = iVar4;
    if (**(int **)(param_1 + 0x30) < iVar4) {
      **(int **)(param_1 + 0x30) = iVar4;
    }
  }
  if (*(char *)(param_2 + 0x10) != '\0') {
    if ((*(byte *)(param_2 + 0x10) & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
      FUN_180194800(param_1 + 0x18,DAT_1802b15e8,*(undefined8 *)(param_2 + 0x18));
    }
    if ((*(uint *)(param_2 + 0x10) >> 2 & 1) != 0) {
      lVar5 = *(longlong *)(param_2 + 0x38);
      if (lVar5 == 0) {
        lVar5 = *(longlong *)(DAT_1802b1690 + 0x38);
      }
      uVar2 = FUN_1801922d0(param_1);
      FUN_1801bca70(uVar2,lVar5);
    }
  }
  if ((*(byte *)(param_2 + 8) & 1) != 0) {
    uVar1 = *(ulonglong *)(param_2 + 8);
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar3 = FUN_180001be0();
    }
    else {
      uVar3 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    FUN_1801a5460(uVar3,uVar1 & 0xfffffffffffffffe);
  }
  return;
}

