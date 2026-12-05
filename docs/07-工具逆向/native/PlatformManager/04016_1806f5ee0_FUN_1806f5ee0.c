
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f5ee0(longlong *param_1,undefined8 param_2,undefined8 param_3)

{
  undefined4 uVar1;
  undefined8 uVar2;
  undefined1 auStack_c8 [32];
  undefined1 auStack_a8 [4];
  undefined4 uStack_a4;
  undefined8 uStack_a0;
  undefined1 auStack_98 [24];
  char cStack_80;
  undefined1 auStack_78 [32];
  undefined1 auStack_58 [56];
  ulonglong uStack_20;
  
  uStack_a0 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  uStack_a4 = 0;
  uVar1 = (**(code **)(*param_1 + 0x70))();
  func_0x00018072abe0(auStack_78,param_3,uVar1,0xffffffff);
  FUN_1806f7400(auStack_98,auStack_78);
  (**(code **)(*param_1 + 0x60))(param_1,auStack_98);
  if (cStack_80 != '\0') {
    auStack_a8[0] = 0;
    uVar2 = func_0x0001806e5510(auStack_58,3,&UNK_180769c40,0xe6);
    uStack_a4 = 1;
    uVar2 = FUN_1806e5700(uVar2,&UNK_180769ea0);
    func_0x0001806e5630(auStack_a8,uVar2);
    FUN_1806e55d0(auStack_58);
  }
  FUN_1806f7550(auStack_98);
  func_0x00018072ac40(auStack_78);
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_c8);
  return;
}

