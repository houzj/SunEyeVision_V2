
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18072b4a0(longlong param_1,int param_2)

{
  undefined8 uVar1;
  undefined1 auStack_78 [32];
  undefined1 auStack_58 [4];
  undefined4 uStack_54;
  undefined8 uStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uStack_54 = 0;
  if (param_2 < 0) {
    auStack_58[0] = 0;
    uVar1 = func_0x0001806e5510(auStack_48,3,&UNK_180771270,0x5e);
    uStack_54 = 1;
    uVar1 = FUN_1806e5700(uVar1,&UNK_180771368);
    func_0x0001806e5630(auStack_58,uVar1);
    FUN_1806e55d0(auStack_48);
  }
  *(undefined4 *)(param_1 + 0x1c) = 0;
  if (*(int *)(param_1 + 0x10) - *(int *)(param_1 + 0x18) < param_2) {
    *(int *)(param_1 + 0x18) = *(int *)(param_1 + 0x10);
  }
  else {
    *(int *)(param_1 + 0x18) = *(int *)(param_1 + 0x18) + param_2;
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

