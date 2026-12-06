
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d4f30(longlong param_1,longlong param_2)

{
  undefined8 uVar1;
  undefined8 uVar2;
  undefined1 auStack_168 [32];
  undefined8 uStack_148;
  undefined1 uStack_140;
  undefined7 uStack_13f;
  undefined8 uStack_130;
  ulonglong uStack_128;
  undefined1 uStack_120;
  undefined7 uStack_11f;
  undefined8 uStack_110;
  ulonglong uStack_108;
  undefined1 auStack_f8 [224];
  ulonglong uStack_18;
  
  uStack_148 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_168;
  FUN_180706c70(auStack_f8);
  FUN_1806cf290(param_1,auStack_f8);
  if ((*(int *)(param_1 + 0x7c) == 2) && ((*(uint *)(param_2 + 0x10) >> 0xb & 1) != 0)) {
    uVar1 = FUN_1806dc150();
    FUN_1806e5300(auStack_f8,uVar1);
  }
  uVar1 = FUN_1806f60f0(param_2,&uStack_120);
  uVar2 = FUN_1806f60f0(auStack_f8,&uStack_140);
  FUN_1805b2b90(uVar2,uVar1);
  if (0xf < uStack_128) {
    func_0x000180745cac(CONCAT71(uStack_13f,uStack_140));
  }
  uStack_128 = 0xf;
  uStack_130 = 0;
  uStack_140 = 0;
  if (0xf < uStack_108) {
    func_0x000180745cac(CONCAT71(uStack_11f,uStack_120));
  }
  uStack_108 = 0xf;
  uStack_110 = 0;
  uStack_120 = 0;
  FUN_1807070b0(auStack_f8);
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_168);
  return;
}

