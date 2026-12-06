
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806dbf90(undefined8 param_1,undefined8 param_2,undefined4 param_3,int param_4,
                  undefined8 param_5)

{
  undefined8 uVar1;
  undefined1 auStack_78 [32];
  undefined1 auStack_58 [8];
  undefined8 uStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  if (param_4 == 7) {
    FUN_1806f6500(param_5);
  }
  else if (param_4 == 0xd) {
    FUN_1806f68c0(param_5,param_2,param_3);
  }
  else {
    auStack_58[0] = 0;
    uVar1 = func_0x0001806e5510(auStack_48,3,&UNK_1807655f8,0x185d);
    uVar1 = FUN_1806e5700(uVar1,&UNK_180767848);
    uVar1 = FUN_1806e5670(uVar1,param_4);
    func_0x0001806e5630(auStack_58,uVar1);
    FUN_1806e55d0(auStack_48);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

