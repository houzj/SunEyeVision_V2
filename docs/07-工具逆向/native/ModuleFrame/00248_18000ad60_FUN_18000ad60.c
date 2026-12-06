
void FUN_18000ad60(longlong param_1,longlong param_2)

{
  longlong lVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  int iVar5;
  
  if (param_2 == param_1) {
    FUN_18019de30("..\\..\\..\\public\\include\\AlgorithmPlatformProto\\VmModule.pb.cc",0xaa1);
  }
  FUN_18000ed90(param_1 + 0x28,param_2 + 0x28);
  FUN_18000df50(param_1 + 0x40,param_2 + 0x40);
  iVar5 = *(int *)(param_2 + 0x58);
  if (iVar5 != 0) {
    lVar1 = *(longlong *)(param_2 + 0x60);
    uVar3 = FUN_1801a3d40(param_1 + 0x50,iVar5);
    FUN_18000f490(param_1 + 0x50,uVar3,lVar1 + 8,iVar5,
                  **(int **)(param_1 + 0x60) - *(int *)(param_1 + 0x58));
    iVar5 = *(int *)(param_1 + 0x58) + iVar5;
    *(int *)(param_1 + 0x58) = iVar5;
    if (**(int **)(param_1 + 0x60) < iVar5) {
      **(int **)(param_1 + 0x60) = iVar5;
    }
  }
  FUN_18000df50(param_1 + 0x68,param_2 + 0x68);
  FUN_18000e040(param_1 + 0x78,param_2 + 0x78);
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

