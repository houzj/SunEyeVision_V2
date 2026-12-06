
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806bcb80(longlong param_1,longlong param_2,undefined8 param_3)

{
  undefined8 uVar1;
  undefined8 uVar2;
  undefined1 auStack_98 [32];
  undefined1 auStack_78 [4];
  undefined4 uStack_74;
  longlong lStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined1 auStack_58 [8];
  char cStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  uStack_74 = 0;
  func_0x000180149b20(param_1 + 0x48);
  lStack_70 = param_2;
  uStack_68 = param_3;
  FUN_1806ba760(param_1 + 0x50,auStack_58,&lStack_70,uRam000000018085cce5);
  if (cStack_50 == '\0') {
    auStack_78[0] = 0;
    uVar1 = func_0x0001806e5510(auStack_48,2,&UNK_180762470,0x15a);
    uVar2 = *(undefined8 *)(param_2 + 8);
    uVar1 = FUN_1806e5700(uVar1,&UNK_1807625f8);
    uVar2 = FUN_1806e5640(uVar1,uVar2);
    func_0x0001806e5630(auStack_78,uVar2);
    FUN_1806e55d0(auStack_48);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_98);
  return;
}

