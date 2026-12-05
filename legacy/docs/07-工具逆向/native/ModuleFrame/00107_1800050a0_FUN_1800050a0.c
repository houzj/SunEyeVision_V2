
void FUN_1800050a0(longlong param_1,longlong param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  
  if (param_2 == param_1) {
    FUN_18019de30("..\\..\\..\\public\\include\\AlgorithmPlatformProto\\Framework.pb.cc",0x83e);
  }
  FUN_180006a20(param_1 + 0x18,param_2 + 0x18);
  FUN_180006a20(param_1 + 0x30,param_2 + 0x30);
  if ((*(uint *)(param_2 + 0x10) & 0x3fc) != 0) {
    if ((*(uint *)(param_2 + 0x10) >> 2 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
      FUN_180194800(param_1 + 0x48,DAT_1802b15e8,*(undefined8 *)(param_2 + 0x48));
    }
    if ((*(uint *)(param_2 + 0x10) >> 3 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 8;
      FUN_180194800(param_1 + 0x50,DAT_1802b15e8,*(undefined8 *)(param_2 + 0x50));
    }
  }
  if ((*(byte *)(param_2 + 8) & 1) != 0) {
    uVar1 = *(ulonglong *)(param_2 + 8);
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar2 = FUN_180001be0();
    }
    else {
      uVar2 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    FUN_1801a5460(uVar2,uVar1 & 0xfffffffffffffffe);
  }
  return;
}

