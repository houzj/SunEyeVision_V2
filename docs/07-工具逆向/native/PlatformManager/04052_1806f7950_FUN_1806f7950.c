
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f7950(longlong param_1)

{
  undefined8 uVar1;
  undefined1 auStack_78 [32];
  undefined1 auStack_58 [8];
  undefined8 uStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  auStack_58[0] = 0;
  uVar1 = func_0x0001806e5510(auStack_48,2,&UNK_18076a0c0,0xcf);
  uVar1 = FUN_1806e5700(uVar1,&UNK_18076a130);
  uVar1 = FUN_1806e5670(uVar1,*(undefined4 *)(param_1 + 0x30));
  uVar1 = FUN_1806e5700(uVar1,&UNK_18076a180);
  func_0x0001806e5630(auStack_58,uVar1);
  FUN_1806e55d0(auStack_48);
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

