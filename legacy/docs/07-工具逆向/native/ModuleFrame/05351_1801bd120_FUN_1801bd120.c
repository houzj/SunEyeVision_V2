
void FUN_1801bd120(longlong param_1,longlong param_2)

{
  undefined1 uVar1;
  int iVar2;
  undefined4 uVar3;
  longlong lVar4;
  ulonglong uVar5;
  undefined8 uVar6;
  ulonglong uVar7;
  
  if (param_2 == param_1) {
    FUN_18019de30("D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.pb.cc",0x292f);
  }
  iVar2 = *(int *)(param_2 + 0x40);
  if (iVar2 != 0) {
    lVar4 = *(longlong *)(param_2 + 0x48);
    uVar6 = FUN_1801a3d40(param_1 + 0x38,iVar2);
    FUN_1801b4890(param_1 + 0x38,uVar6,lVar4 + 8,iVar2,
                  **(int **)(param_1 + 0x48) - *(int *)(param_1 + 0x40));
    *(int *)(param_1 + 0x40) = *(int *)(param_1 + 0x40) + iVar2;
    if (**(int **)(param_1 + 0x48) < *(int *)(param_1 + 0x40)) {
      **(int **)(param_1 + 0x48) = *(int *)(param_1 + 0x40);
    }
  }
  if (*(char *)(param_2 + 0x28) != '\0') {
    if ((*(byte *)(param_2 + 0x28) & 1) != 0) {
      uVar3 = *(undefined4 *)(param_2 + 0x30);
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 1;
      *(undefined4 *)(param_1 + 0x30) = uVar3;
    }
    if ((*(uint *)(param_2 + 0x28) >> 1 & 1) != 0) {
      uVar1 = *(undefined1 *)(param_2 + 0x50);
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 2;
      *(undefined1 *)(param_1 + 0x50) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x28) >> 2 & 1) != 0) {
      uVar3 = *(undefined4 *)(param_2 + 0x34);
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 4;
      *(undefined4 *)(param_1 + 0x34) = uVar3;
    }
    if ((*(uint *)(param_2 + 0x28) >> 3 & 1) != 0) {
      uVar1 = *(undefined1 *)(param_2 + 0x51);
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 8;
      *(undefined1 *)(param_1 + 0x51) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x28) >> 4 & 1) != 0) {
      uVar1 = *(undefined1 *)(param_2 + 0x52);
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x10;
      *(undefined1 *)(param_1 + 0x52) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x28) >> 5 & 1) != 0) {
      uVar1 = *(undefined1 *)(param_2 + 0x53);
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x20;
      *(undefined1 *)(param_1 + 0x53) = uVar1;
    }
  }
  FUN_1801df770(param_1 + 8,param_2 + 8);
  if ((*(byte *)(param_2 + 0x20) & 1) != 0) {
    uVar5 = *(ulonglong *)(param_2 + 0x20);
    if ((*(byte *)(param_1 + 0x20) & 1) == 0) {
      uVar7 = FUN_180001be0();
    }
    else {
      uVar7 = *(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe;
    }
    FUN_1801a5460(uVar7,uVar5 & 0xfffffffffffffffe);
  }
  return;
}

