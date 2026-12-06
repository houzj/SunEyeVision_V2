
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806bc220(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  undefined1 auStack_88 [32];
  undefined1 auStack_68 [4];
  undefined4 uStack_64;
  undefined8 uStack_60;
  undefined1 auStack_58 [56];
  ulonglong uStack_20;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  uStack_64 = 0;
  auStack_68[0] = 0;
  uVar1 = func_0x0001806e5510(auStack_58,3,&UNK_180762470,0x107);
  uVar1 = FUN_1806e5700(uVar1,&UNK_180762598);
  func_0x0001806e5630(auStack_68,uVar1);
  FUN_1806e55d0(auStack_58);
  FUN_1806babb0(param_2,param_3,param_4);
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_88);
  return;
}

