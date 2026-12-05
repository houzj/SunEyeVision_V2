
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1807002f0(longlong param_1)

{
  undefined8 uVar1;
  undefined1 auStack_78 [32];
  undefined1 auStack_58 [8];
  undefined8 uStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  if (*(int *)(param_1 + 8) == 0) {
    auStack_58[0] = 0;
    uVar1 = func_0x0001806e5510(auStack_48,3,&UNK_18076ab40,0x71);
    uVar1 = FUN_1806e5700(uVar1,&UNK_18076ab78);
    uVar1 = FUN_1806e5700(uVar1,&UNK_18076aba0);
    uVar1 = FUN_1806e5700(uVar1,&UNK_18076abd0);
    func_0x0001806e5630(auStack_58,uVar1);
    FUN_1806e55d0(auStack_48);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

