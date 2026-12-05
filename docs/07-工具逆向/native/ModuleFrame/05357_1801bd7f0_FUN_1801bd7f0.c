
void FUN_1801bd7f0(longlong param_1,longlong param_2)

{
  undefined1 uVar1;
  undefined4 uVar2;
  longlong lVar3;
  ulonglong uVar4;
  undefined8 uVar5;
  ulonglong uVar6;
  int iVar7;
  
  if (param_2 == param_1) {
    FUN_18019de30("D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.pb.cc",0x2292);
  }
  iVar7 = *(int *)(param_2 + 0x68);
  if (iVar7 != 0) {
    lVar3 = *(longlong *)(param_2 + 0x70);
    uVar5 = FUN_1801a3d40(param_1 + 0x60,iVar7);
    FUN_1801b4890(param_1 + 0x60,uVar5,lVar3 + 8,iVar7,
                  **(int **)(param_1 + 0x70) - *(int *)(param_1 + 0x68));
    iVar7 = *(int *)(param_1 + 0x68) + iVar7;
    *(int *)(param_1 + 0x68) = iVar7;
    if (**(int **)(param_1 + 0x70) < iVar7) {
      **(int **)(param_1 + 0x70) = iVar7;
    }
  }
  if (*(char *)(param_2 + 0x28) != '\0') {
    if ((*(byte *)(param_2 + 0x28) & 1) != 0) {
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 1;
      FUN_180194800(param_1 + 0x30,DAT_1802b15e8,*(undefined8 *)(param_2 + 0x30));
    }
    if ((*(uint *)(param_2 + 0x28) >> 1 & 1) != 0) {
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 2;
      FUN_180194800(param_1 + 0x38,DAT_1802b15e8,*(undefined8 *)(param_2 + 0x38));
    }
    if ((*(uint *)(param_2 + 0x28) >> 2 & 1) != 0) {
      uVar1 = *(undefined1 *)(param_2 + 0x40);
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 4;
      *(undefined1 *)(param_1 + 0x40) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x28) >> 3 & 1) != 0) {
      uVar1 = *(undefined1 *)(param_2 + 0x41);
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 8;
      *(undefined1 *)(param_1 + 0x41) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x28) >> 4 & 1) != 0) {
      uVar1 = *(undefined1 *)(param_2 + 0x42);
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x10;
      *(undefined1 *)(param_1 + 0x42) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x28) >> 5 & 1) != 0) {
      uVar2 = *(undefined4 *)(param_2 + 0x44);
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x20;
      *(undefined4 *)(param_1 + 0x44) = uVar2;
    }
    if ((*(uint *)(param_2 + 0x28) >> 6 & 1) != 0) {
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x40;
      FUN_180194800(param_1 + 0x48,DAT_1802b15e8,*(undefined8 *)(param_2 + 0x48));
    }
    if ((*(uint *)(param_2 + 0x28) >> 7 & 1) != 0) {
      uVar1 = *(undefined1 *)(param_2 + 0x43);
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x80;
      *(undefined1 *)(param_1 + 0x43) = uVar1;
    }
  }
  if ((*(uint *)(param_2 + 0x28) & 0xff00) != 0) {
    if ((*(uint *)(param_2 + 0x28) >> 8 & 1) != 0) {
      uVar1 = *(undefined1 *)(param_2 + 0x78);
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x100;
      *(undefined1 *)(param_1 + 0x78) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x28) >> 9 & 1) != 0) {
      uVar1 = *(undefined1 *)(param_2 + 0x79);
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x200;
      *(undefined1 *)(param_1 + 0x79) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x28) >> 10 & 1) != 0) {
      uVar1 = *(undefined1 *)(param_2 + 0x7a);
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x400;
      *(undefined1 *)(param_1 + 0x7a) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x28) >> 0xb & 1) != 0) {
      uVar1 = *(undefined1 *)(param_2 + 0x7b);
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x800;
      *(undefined1 *)(param_1 + 0x7b) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x28) >> 0xc & 1) != 0) {
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x1000;
      FUN_180194800(param_1 + 0x50,DAT_1802b15e8,*(undefined8 *)(param_2 + 0x50));
    }
    if ((*(uint *)(param_2 + 0x28) >> 0xd & 1) != 0) {
      *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x2000;
      FUN_180194800(param_1 + 0x58,DAT_1802b15e8,*(undefined8 *)(param_2 + 0x58));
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

