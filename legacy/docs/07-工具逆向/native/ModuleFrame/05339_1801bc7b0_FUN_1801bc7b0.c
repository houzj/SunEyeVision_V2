
void FUN_1801bc7b0(longlong param_1,longlong param_2)

{
  undefined4 uVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  
  if (param_2 == param_1) {
    FUN_18019de30("D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.pb.cc",0xbbf);
  }
  if (*(char *)(param_2 + 0x10) != '\0') {
    if ((*(byte *)(param_2 + 0x10) & 1) != 0) {
      uVar1 = *(undefined4 *)(param_2 + 0x18);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
      *(undefined4 *)(param_1 + 0x18) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x10) >> 1 & 1) != 0) {
      uVar1 = *(undefined4 *)(param_2 + 0x1c);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
      *(undefined4 *)(param_1 + 0x1c) = uVar1;
    }
  }
  if ((*(byte *)(param_2 + 8) & 1) != 0) {
    uVar2 = *(ulonglong *)(param_2 + 8);
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar3 = FUN_180001be0();
    }
    else {
      uVar3 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    FUN_1801a5460(uVar3,uVar2 & 0xfffffffffffffffe);
  }
  return;
}

