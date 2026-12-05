
void FUN_1801bd2f0(longlong param_1,longlong param_2)

{
  ulonglong uVar1;
  undefined8 uVar2;
  ulonglong uVar3;
  int iVar4;
  longlong lVar5;
  
  if (param_2 == param_1) {
    FUN_18019de30("D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.pb.cc",0x752);
  }
  iVar4 = *(int *)(param_2 + 0x30);
  if (iVar4 != 0) {
    lVar5 = *(longlong *)(param_2 + 0x38);
    uVar2 = FUN_1801a3d40(param_1 + 0x28,iVar4);
    FUN_18000f250(param_1 + 0x28,uVar2,lVar5 + 8,iVar4,
                  **(int **)(param_1 + 0x38) - *(int *)(param_1 + 0x30));
    iVar4 = *(int *)(param_1 + 0x30) + iVar4;
    *(int *)(param_1 + 0x30) = iVar4;
    if (**(int **)(param_1 + 0x38) < iVar4) {
      **(int **)(param_1 + 0x38) = iVar4;
    }
  }
  FUN_18000df50(param_1 + 0x40,param_2 + 0x40);
  FUN_18000df50(param_1 + 0x50,param_2 + 0x50);
  iVar4 = *(int *)(param_2 + 0x68);
  if (iVar4 != 0) {
    lVar5 = *(longlong *)(param_2 + 0x70);
    uVar2 = FUN_1801a3d40(param_1 + 0x60,iVar4);
    FUN_1801b3ed0(param_1 + 0x60,uVar2,lVar5 + 8,iVar4,
                  **(int **)(param_1 + 0x70) - *(int *)(param_1 + 0x68));
    iVar4 = *(int *)(param_1 + 0x68) + iVar4;
    *(int *)(param_1 + 0x68) = iVar4;
    if (**(int **)(param_1 + 0x70) < iVar4) {
      **(int **)(param_1 + 0x70) = iVar4;
    }
  }
  iVar4 = *(int *)(param_2 + 0x80);
  if (iVar4 != 0) {
    lVar5 = *(longlong *)(param_2 + 0x88);
    uVar2 = FUN_1801a3d40(param_1 + 0x78,iVar4);
    FUN_1801b4140(param_1 + 0x78,uVar2,lVar5 + 8,iVar4,
                  **(int **)(param_1 + 0x88) - *(int *)(param_1 + 0x80));
    iVar4 = *(int *)(param_1 + 0x80) + iVar4;
    *(int *)(param_1 + 0x80) = iVar4;
    if (**(int **)(param_1 + 0x88) < iVar4) {
      **(int **)(param_1 + 0x88) = iVar4;
    }
  }
  iVar4 = *(int *)(param_2 + 0x98);
  if (iVar4 != 0) {
    lVar5 = *(longlong *)(param_2 + 0xa0);
    uVar2 = FUN_1801a3d40(param_1 + 0x90,iVar4);
    FUN_1801b46f0(param_1 + 0x90,uVar2,lVar5 + 8,iVar4,
                  **(int **)(param_1 + 0xa0) - *(int *)(param_1 + 0x98));
    iVar4 = *(int *)(param_1 + 0x98) + iVar4;
    *(int *)(param_1 + 0x98) = iVar4;
    if (**(int **)(param_1 + 0xa0) < iVar4) {
      **(int **)(param_1 + 0xa0) = iVar4;
    }
  }
  iVar4 = *(int *)(param_2 + 0xb0);
  if (iVar4 != 0) {
    lVar5 = *(longlong *)(param_2 + 0xb8);
    uVar2 = FUN_1801a3d40(param_1 + 0xa8,iVar4);
    FUN_1801b42e0(param_1 + 0xa8,uVar2,lVar5 + 8,iVar4,
                  **(int **)(param_1 + 0xb8) - *(int *)(param_1 + 0xb0));
    iVar4 = *(int *)(param_1 + 0xb0) + iVar4;
    *(int *)(param_1 + 0xb0) = iVar4;
    if (**(int **)(param_1 + 0xb8) < iVar4) {
      **(int **)(param_1 + 0xb8) = iVar4;
    }
  }
  if (*(char *)(param_2 + 0x10) != '\0') {
    if ((*(byte *)(param_2 + 0x10) & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
      FUN_180194800(param_1 + 0x18,DAT_1802b15e8,*(undefined8 *)(param_2 + 0x18));
    }
    if ((*(uint *)(param_2 + 0x10) >> 1 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
      FUN_180194800(param_1 + 0x20,DAT_1802b15e8,*(undefined8 *)(param_2 + 0x20));
    }
  }
  if ((*(uint *)(param_2 + 0x10) & 0x1fe00) != 0) {
    if ((*(uint *)(param_2 + 0x10) >> 9 & 1) != 0) {
      lVar5 = *(longlong *)(param_2 + 0xc0);
      if (lVar5 == 0) {
        lVar5 = *(longlong *)(DAT_1802b1708 + 0xc0);
      }
      uVar2 = FUN_1801923c0(param_1);
      FUN_1801bd7f0(uVar2,lVar5);
    }
    if ((*(uint *)(param_2 + 0x10) >> 10 & 1) != 0) {
      lVar5 = *(longlong *)(param_2 + 200);
      if (lVar5 == 0) {
        lVar5 = *(longlong *)(DAT_1802b1708 + 200);
      }
      uVar2 = FUN_180192510(param_1);
      FUN_1801be810(uVar2,lVar5);
    }
    if ((*(uint *)(param_2 + 0x10) >> 0xb & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x800;
      FUN_180194800(param_1 + 0xd0,DAT_1802b15e8,*(undefined8 *)(param_2 + 0xd0));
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

