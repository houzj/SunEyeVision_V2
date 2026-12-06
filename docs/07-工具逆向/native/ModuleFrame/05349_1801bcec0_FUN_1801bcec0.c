
void FUN_1801bcec0(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  undefined4 uVar1;
  ulonglong uVar2;
  void *pvVar3;
  undefined8 uVar4;
  ulonglong uVar5;
  longlong lVar6;
  
  if (param_2 == param_1) {
    FUN_18019de30("D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.pb.cc",0x130e,
                  param_3,param_4,0xfffffffffffffffe);
  }
  if (*(char *)(param_2 + 0x10) != '\0') {
    if ((*(byte *)(param_2 + 0x10) & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
      FUN_180194800(param_1 + 0x18,DAT_1802b15e8,*(undefined8 *)(param_2 + 0x18));
    }
    if ((*(uint *)(param_2 + 0x10) >> 1 & 1) != 0) {
      uVar1 = *(undefined4 *)(param_2 + 0x20);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
      *(undefined4 *)(param_1 + 0x20) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x10) >> 2 & 1) != 0) {
      uVar1 = *(undefined4 *)(param_2 + 0x24);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
      *(undefined4 *)(param_1 + 0x24) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x10) >> 3 & 1) != 0) {
      uVar1 = *(undefined4 *)(param_2 + 0x38);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 8;
      *(undefined4 *)(param_1 + 0x38) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x10) >> 4 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x10;
      FUN_180194800(param_1 + 0x28,DAT_1802b15e8,*(undefined8 *)(param_2 + 0x28));
    }
    if ((*(uint *)(param_2 + 0x10) >> 5 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x20;
      FUN_180194800(param_1 + 0x30,DAT_1802b15e8,*(undefined8 *)(param_2 + 0x30));
    }
    if ((*(uint *)(param_2 + 0x10) >> 6 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x40;
      FUN_180194800(param_1 + 0x40,DAT_1802b15e8,*(undefined8 *)(param_2 + 0x40));
    }
    if ((*(uint *)(param_2 + 0x10) >> 7 & 1) != 0) {
      uVar1 = *(undefined4 *)(param_2 + 0x3c);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x80;
      *(undefined4 *)(param_1 + 0x3c) = uVar1;
    }
  }
  if ((*(uint *)(param_2 + 0x10) & 0xff00) != 0) {
    if ((*(uint *)(param_2 + 0x10) >> 8 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x100;
      FUN_180194800(param_1 + 0x48,DAT_1802b15e8,*(undefined8 *)(param_2 + 0x48));
    }
    if ((*(uint *)(param_2 + 0x10) >> 9 & 1) != 0) {
      lVar6 = *(longlong *)(param_2 + 0x50);
      if (lVar6 == 0) {
        lVar6 = *(longlong *)(DAT_1802b18d8 + 0x50);
      }
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x200;
      if (*(longlong *)(param_1 + 0x50) == 0) {
        pvVar3 = operator_new(0x58);
        uVar4 = 0;
        if (pvVar3 != (void *)0x0) {
          uVar4 = FUN_1801b51e0(pvVar3);
        }
        *(undefined8 *)(param_1 + 0x50) = uVar4;
      }
      FUN_1801bd120(*(undefined8 *)(param_1 + 0x50),lVar6);
    }
  }
  if ((*(byte *)(param_2 + 8) & 1) != 0) {
    uVar2 = *(ulonglong *)(param_2 + 8);
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar5 = FUN_180001be0();
    }
    else {
      uVar5 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    FUN_1801a5460(uVar5,uVar2 & 0xfffffffffffffffe);
  }
  return;
}

