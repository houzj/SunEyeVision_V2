
void FUN_1801be960(longlong param_1,longlong param_2)

{
  longlong lVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  int iVar5;
  
  if (param_2 == param_1) {
    FUN_18019de30("D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.pb.cc",0x37bc);
  }
  FUN_18000df50(param_1 + 0x18,param_2 + 0x18);
  FUN_18000df50(param_1 + 0x30,param_2 + 0x30);
  iVar5 = *(int *)(param_2 + 0x60);
  if (iVar5 != 0) {
    lVar1 = *(longlong *)(param_2 + 0x68);
    uVar3 = FUN_1801a3d40(param_1 + 0x58,iVar5);
    FUN_18000f250(param_1 + 0x58,uVar3,lVar1 + 8,iVar5,
                  **(int **)(param_1 + 0x68) - *(int *)(param_1 + 0x60));
    iVar5 = *(int *)(param_1 + 0x60) + iVar5;
    *(int *)(param_1 + 0x60) = iVar5;
    if (**(int **)(param_1 + 0x68) < iVar5) {
      **(int **)(param_1 + 0x68) = iVar5;
    }
  }
  if ((*(uint *)(param_2 + 0x10) & 0x3fc) != 0) {
    if ((*(uint *)(param_2 + 0x10) >> 2 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
      FUN_180194800(param_1 + 0x48,DAT_1802b15e8,*(undefined8 *)(param_2 + 0x48));
    }
    if ((*(uint *)(param_2 + 0x10) >> 3 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 8;
      FUN_180194800(param_1 + 0x50,DAT_1802b15e8,*(undefined8 *)(param_2 + 0x50));
    }
  }
  if ((*(byte *)(param_2 + 8) & 1) != 0) {
    uVar2 = *(ulonglong *)(param_2 + 8);
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar4 = FUN_180001be0();
    }
    else {
      uVar4 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    FUN_1801a5460(uVar4,uVar2 & 0xfffffffffffffffe);
  }
  return;
}

