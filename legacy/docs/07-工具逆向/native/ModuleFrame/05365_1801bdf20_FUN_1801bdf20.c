
void FUN_1801bdf20(longlong param_1,longlong param_2)

{
  undefined1 uVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  longlong lVar5;
  
  if (param_2 == param_1) {
    FUN_18019de30("D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.pb.cc",0x1e10);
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
    if ((*(uint *)(param_2 + 0x10) >> 2 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
      FUN_180194800(param_1 + 0x28,DAT_1802b15e8,*(undefined8 *)(param_2 + 0x28));
    }
    if ((*(uint *)(param_2 + 0x10) >> 3 & 1) != 0) {
      lVar5 = *(longlong *)(param_2 + 0x30);
      if (lVar5 == 0) {
        lVar5 = *(longlong *)(DAT_1802b16f8 + 0x30);
      }
      uVar3 = FUN_180192420(param_1);
      FUN_1801be0e0(uVar3,lVar5);
    }
    if ((*(uint *)(param_2 + 0x10) >> 4 & 1) != 0) {
      uVar1 = *(undefined1 *)(param_2 + 0x38);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x10;
      *(undefined1 *)(param_1 + 0x38) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x10) >> 5 & 1) != 0) {
      uVar1 = *(undefined1 *)(param_2 + 0x39);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x20;
      *(undefined1 *)(param_1 + 0x39) = uVar1;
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

