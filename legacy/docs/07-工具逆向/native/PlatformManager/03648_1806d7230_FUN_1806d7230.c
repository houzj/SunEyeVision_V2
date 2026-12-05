
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d7230(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  undefined8 uVar1;
  undefined1 auStack_98 [32];
  undefined8 uStack_78;
  undefined *puStack_70;
  code *pcStack_68;
  undefined1 uStack_60;
  longlong *plStack_58;
  longlong lStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined8 auStack_38 [3];
  ulonglong uStack_20;
  ulonglong uStack_18;
  
  uStack_40 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  lStack_50 = param_1;
  uStack_48 = param_3;
  if (*(longlong *)(param_1 + 0x180) != 2) {
    puStack_70 = &UNK_180767a08;
    pcStack_68 = FUN_1806ccc20;
    uStack_60 = 0;
    plStack_58 = &lStack_50;
    FUN_1806c0250((longlong *)(param_1 + 0x180),&puStack_70);
    puStack_70 = &UNK_180767a08;
    func_0x0001806e5570(&puStack_70);
  }
  uVar1 = FUN_1806c2250(auStack_38,param_2,&UNK_1807db468);
  FUN_1806e3b20(param_1 + 0x188,&uStack_78,uVar1);
  if (0xf < uStack_20) {
    func_0x000180745cac(auStack_38[0]);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_98);
  return;
}

