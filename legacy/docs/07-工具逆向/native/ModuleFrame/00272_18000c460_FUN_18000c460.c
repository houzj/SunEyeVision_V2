
void FUN_18000c460(longlong param_1,longlong param_2)

{
  int iVar1;
  undefined4 uVar2;
  ulonglong uVar3;
  undefined8 uVar4;
  ulonglong uVar5;
  longlong lVar6;
  
  if (param_2 == param_1) {
    FUN_18019de30("..\\..\\..\\public\\include\\AlgorithmPlatformProto\\VmModule.pb.cc",0xf82);
  }
  iVar1 = *(int *)(param_2 + 0x40);
  if (iVar1 != 0) {
    lVar6 = *(longlong *)(param_2 + 0x48);
    uVar4 = FUN_1801a3d40(param_1 + 0x38,iVar1);
    FUN_18000f570(param_1 + 0x38,uVar4,lVar6 + 8,iVar1,
                  **(int **)(param_1 + 0x48) - *(int *)(param_1 + 0x40));
    *(int *)(param_1 + 0x40) = *(int *)(param_1 + 0x40) + iVar1;
    if (**(int **)(param_1 + 0x48) < *(int *)(param_1 + 0x40)) {
      **(int **)(param_1 + 0x48) = *(int *)(param_1 + 0x40);
    }
  }
  if (*(char *)(param_2 + 0x10) != '\0') {
    if ((*(byte *)(param_2 + 0x10) & 1) != 0) {
      uVar2 = *(undefined4 *)(param_2 + 0x18);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
      *(undefined4 *)(param_1 + 0x18) = uVar2;
    }
    if ((*(uint *)(param_2 + 0x10) >> 1 & 1) != 0) {
      uVar2 = *(undefined4 *)(param_2 + 0x1c);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
      *(undefined4 *)(param_1 + 0x1c) = uVar2;
    }
    if ((*(uint *)(param_2 + 0x10) >> 2 & 1) != 0) {
      lVar6 = *(longlong *)(param_2 + 0x20);
      if (lVar6 == 0) {
        lVar6 = *(longlong *)(DAT_1802b2080 + 0x20);
      }
      uVar4 = FUN_1800073a0(param_1);
      FUN_18000b4c0(uVar4,lVar6);
    }
    if ((*(uint *)(param_2 + 0x10) >> 3 & 1) != 0) {
      lVar6 = *(longlong *)(param_2 + 0x28);
      if (lVar6 == 0) {
        lVar6 = *(longlong *)(DAT_1802b2080 + 0x28);
      }
      uVar4 = FUN_180007410(param_1);
      FUN_180008a90(uVar4,lVar6);
    }
    if ((*(uint *)(param_2 + 0x10) >> 4 & 1) != 0) {
      lVar6 = *(longlong *)(param_2 + 0x30);
      if (lVar6 == 0) {
        lVar6 = *(longlong *)(DAT_1802b2080 + 0x30);
      }
      uVar4 = FUN_180007490(param_1);
      FUN_1800092c0(uVar4,lVar6);
    }
    if ((*(uint *)(param_2 + 0x10) >> 6 & 1) != 0) {
      lVar6 = *(longlong *)(param_2 + 0x50);
      if (lVar6 == 0) {
        lVar6 = *(longlong *)(DAT_1802b2080 + 0x50);
      }
      uVar4 = FUN_180007580(param_1);
      FUN_180009900(uVar4,lVar6);
    }
    if ((*(uint *)(param_2 + 0x10) >> 7 & 1) != 0) {
      uVar2 = *(undefined4 *)(param_2 + 0x58);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x80;
      *(undefined4 *)(param_1 + 0x58) = uVar2;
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

