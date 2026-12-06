
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806bcac0(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  undefined8 uVar1;
  undefined1 auStack_98 [32];
  undefined1 auStack_78 [8];
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined1 auStack_60 [8];
  char cStack_58;
  undefined8 uStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  uStack_70 = param_2;
  uStack_68 = param_3;
  FUN_1806ba570(param_1 + 8,auStack_60,&uStack_70,uRam000000018085cce5);
  if (cStack_58 == '\0') {
    auStack_78[0] = 0;
    uVar1 = func_0x0001806e5510(auStack_48,3,&UNK_180762470,0x14b);
    uVar1 = FUN_1806e5700(uVar1,&UNK_1807625d8);
    uVar1 = FUN_1806e5700(uVar1,param_2);
    func_0x0001806e5630(auStack_78,uVar1);
    FUN_1806e55d0(auStack_48);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_98);
  return;
}

