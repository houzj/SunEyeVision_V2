
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806be950(longlong param_1,undefined8 param_2,longlong param_3,undefined8 param_4)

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
  if (param_1 != param_3) {
    auStack_58[0] = 0;
    uVar1 = func_0x0001806e5510(auStack_48,3,&UNK_1807622b0,0x11f);
    uStack_54 = 1;
    uVar1 = FUN_1806e5700(uVar1,&UNK_1807622f8);
    func_0x0001806e5630(auStack_58,uVar1);
    FUN_1806e55d0(auStack_48);
  }
  FUN_1806be320(param_2,param_4);
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

