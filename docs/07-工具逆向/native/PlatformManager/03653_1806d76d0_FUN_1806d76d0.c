
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d76d0(undefined8 param_1,undefined4 param_2)

{
  char cVar1;
  undefined8 uVar2;
  uint uVar3;
  undefined1 auStack_98 [32];
  undefined1 auStack_78 [4];
  uint uStack_74;
  undefined *puStack_70;
  code *pcStack_68;
  undefined1 uStack_60;
  undefined8 uStack_58;
  undefined1 auStack_50 [56];
  ulonglong uStack_18;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  uStack_74 = 0;
  if (lRam000000018085cdb0 != 2) {
    puStack_70 = &UNK_180761e68;
    pcStack_68 = FUN_1806d7650;
    uStack_60 = 0;
    FUN_1806c0250(0x18085cdb0,&puStack_70);
    func_0x0001806e5570(&puStack_70);
  }
  cVar1 = FUN_180703ae0(uRam000000018085cda0,param_1,param_2);
  uVar3 = uStack_74;
  if (cVar1 == '\0') {
    auStack_78[0] = 0;
    uVar2 = func_0x0001806e5510(auStack_50,3,&UNK_1807655f8,0x48c);
    uStack_74 = 1;
    uVar2 = FUN_1806e5700(uVar2,&UNK_180765710);
    func_0x0001806e5630(auStack_78,uVar2);
    uVar3 = 1;
  }
  if ((uVar3 & 1) != 0) {
    FUN_1806e55d0(auStack_50);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_98);
  return;
}

