
void FUN_1801bdd70(longlong param_1,longlong param_2)

{
  undefined1 uVar1;
  int iVar2;
  longlong lVar3;
  ulonglong uVar4;
  undefined8 uVar5;
  ulonglong uVar6;
  
  if (param_2 == param_1) {
    FUN_18019de30("D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.pb.cc",0x267b);
  }
  iVar2 = *(int *)(param_2 + 0x38);
  if (iVar2 != 0) {
    lVar3 = *(longlong *)(param_2 + 0x40);
    uVar5 = FUN_1801a3d40(param_1 + 0x30,iVar2);
    FUN_1801b4890(param_1 + 0x30,uVar5,lVar3 + 8,iVar2,
                  **(int **)(param_1 + 0x40) - *(int *)(param_1 + 0x38));
    *(int *)(param_1 + 0x38) = *(int *)(param_1 + 0x38) + iVar2;
    if (**(int **)(param_1 + 0x40) < *(int *)(param_1 + 0x38)) {
      **(int **)(param_1 + 0x40) = *(int *)(param_1 + 0x38);
    }
  }
  if (*(char *)(param_2 + 0x28) != '\0') {
    if ((*(byte *)(param_2 + 0x28) & 1) != 0) {
      uVar1 = *(undefined1 *)(param_2 + 0x48);
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 1;
      *(undefined1 *)(param_1 + 0x48) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x28) >> 1 & 1) != 0) {
      uVar1 = *(undefined1 *)(param_2 + 0x49);
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 2;
      *(undefined1 *)(param_1 + 0x49) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x28) >> 2 & 1) != 0) {
      uVar1 = *(undefined1 *)(param_2 + 0x4a);
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 4;
      *(undefined1 *)(param_1 + 0x4a) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x28) >> 3 & 1) != 0) {
      uVar1 = *(undefined1 *)(param_2 + 0x4b);
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 8;
      *(undefined1 *)(param_1 + 0x4b) = uVar1;
    }
  }
  FUN_1801df770(param_1 + 8,param_2 + 8);
  if ((*(byte *)(param_2 + 0x20) & 1) != 0) {
    uVar4 = *(ulonglong *)(param_2 + 0x20);
    if ((*(byte *)(param_1 + 0x20) & 1) == 0) {
      uVar6 = FUN_180001be0();
    }
    else {
      uVar6 = *(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe;
    }
    FUN_1801a5460(uVar6,uVar4 & 0xfffffffffffffffe);
  }
  return;
}

