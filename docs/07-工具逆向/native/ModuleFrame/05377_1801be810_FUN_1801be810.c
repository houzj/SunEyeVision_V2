
void FUN_1801be810(longlong param_1,longlong param_2)

{
  int iVar1;
  longlong lVar2;
  ulonglong uVar3;
  undefined8 uVar4;
  ulonglong uVar5;
  
  if (param_2 == param_1) {
    FUN_18019de30("D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.pb.cc",0x38c0);
  }
  iVar1 = *(int *)(param_2 + 0x20);
  if (iVar1 != 0) {
    lVar2 = *(longlong *)(param_2 + 0x28);
    uVar4 = FUN_1801a3d40(param_1 + 0x18,iVar1);
    FUN_1801b47c0(param_1 + 0x18,uVar4,lVar2 + 8,iVar1,
                  **(int **)(param_1 + 0x28) - *(int *)(param_1 + 0x20));
    *(int *)(param_1 + 0x20) = *(int *)(param_1 + 0x20) + iVar1;
    if (**(int **)(param_1 + 0x28) < *(int *)(param_1 + 0x20)) {
      **(int **)(param_1 + 0x28) = *(int *)(param_1 + 0x20);
    }
  }
  if ((*(byte *)(param_2 + 8) & 1) != 0) {
    uVar3 = *(ulonglong *)(param_2 + 8);
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar5 = FUN_180001be0();
    }
    else {
      uVar5 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    FUN_1801a5460(uVar5,uVar3 & 0xfffffffffffffffe);
  }
  return;
}

