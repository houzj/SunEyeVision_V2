
void FUN_1800060c0(longlong param_1,longlong param_2)

{
  int iVar1;
  undefined4 uVar2;
  longlong lVar3;
  ulonglong uVar4;
  undefined8 uVar5;
  ulonglong uVar6;
  
  if (param_2 == param_1) {
    FUN_18019de30("..\\..\\..\\public\\include\\AlgorithmPlatformProto\\Framework.pb.cc",0xc70);
  }
  iVar1 = *(int *)(param_2 + 0x20);
  if (iVar1 != 0) {
    lVar3 = *(longlong *)(param_2 + 0x28);
    uVar5 = FUN_1801a3d40(param_1 + 0x18,iVar1);
    FUN_180006e60(param_1 + 0x18,uVar5,lVar3 + 8,iVar1,
                  **(int **)(param_1 + 0x28) - *(int *)(param_1 + 0x20));
    *(int *)(param_1 + 0x20) = *(int *)(param_1 + 0x20) + iVar1;
    if (**(int **)(param_1 + 0x28) < *(int *)(param_1 + 0x20)) {
      **(int **)(param_1 + 0x28) = *(int *)(param_1 + 0x20);
    }
  }
  if ((*(char *)(param_2 + 0x10) != '\0') && ((*(byte *)(param_2 + 0x10) & 1) != 0)) {
    uVar2 = *(undefined4 *)(param_2 + 0x30);
    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
    *(undefined4 *)(param_1 + 0x30) = uVar2;
  }
  if ((*(byte *)(param_2 + 8) & 1) != 0) {
    uVar4 = *(ulonglong *)(param_2 + 8);
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar6 = FUN_180001be0();
    }
    else {
      uVar6 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    FUN_1801a5460(uVar6,uVar4 & 0xfffffffffffffffe);
  }
  return;
}

