
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d73a0(void)

{
  undefined *puVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined **ppuVar5;
  uint uVar6;
  undefined8 *puVar7;
  undefined1 auStack_108 [32];
  undefined1 uStack_e8;
  undefined8 *apuStack_d8 [2];
  undefined8 uStack_c8;
  undefined1 auStack_c0 [16];
  undefined1 uStack_b0;
  undefined7 uStack_af;
  undefined8 uStack_a0;
  ulonglong uStack_98;
  undefined1 uStack_90;
  undefined7 uStack_8f;
  undefined8 uStack_80;
  ulonglong uStack_78;
  undefined1 uStack_70;
  undefined7 uStack_6f;
  undefined8 uStack_60;
  ulonglong uStack_58;
  undefined *apuStack_50 [4];
  undefined *puStack_30;
  undefined *puStack_28;
  undefined *puStack_20;
  ulonglong uStack_18;
  
  uStack_c8 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
  puVar2 = (undefined8 *)func_0x000180745d1e(0x10);
  puVar4 = (undefined8 *)0x0;
  puVar7 = puVar4;
  apuStack_d8[0] = puVar2;
  if (puVar2 != (undefined8 *)0x0) {
    *puVar2 = 0;
    puVar2[1] = 0;
    uVar3 = FUN_1806de8e0(puVar2);
    *puVar2 = uVar3;
    puVar7 = puVar2;
  }
  apuStack_50[0] = &UNK_180765650;
  apuStack_50[1] = &UNK_180765660;
  apuStack_50[2] = &UNK_180765670;
  apuStack_50[3] = &UNK_180765680;
  puStack_30 = &UNK_180765690;
  puStack_28 = &UNK_1807656a8;
  puStack_20 = &UNK_1807656b8;
  ppuVar5 = apuStack_50;
  puRam000000018085cdb8 = puVar7;
  do {
    uStack_98 = 0xf;
    uStack_a0 = 0;
    uStack_b0 = 0;
    FUN_180577de0(&uStack_b0,&UNK_1807656c8,0x10);
    puVar1 = *ppuVar5;
    uVar3 = FUN_180583260(&uStack_90,&uStack_b0,puVar1);
    uStack_e8 = uRam000000018085cdcc;
    FUN_1806c6410(puRam000000018085cdb8,apuStack_d8,0,uVar3);
    if (0xf < uStack_78) {
      func_0x000180745cac(CONCAT71(uStack_8f,uStack_90));
    }
    uStack_78 = 0xf;
    uStack_80 = 0;
    uStack_90 = 0;
    if (0xf < uStack_98) {
      func_0x000180745cac(CONCAT71(uStack_af,uStack_b0));
    }
    uStack_98 = 0xf;
    uStack_a0 = 0;
    uStack_b0 = 0;
    FUN_180577de0(&uStack_b0,&UNK_1807656e0,5);
    uVar3 = FUN_180583260(&uStack_70,&uStack_b0,&UNK_1807656dc);
    uVar3 = FUN_180583260(&uStack_90,uVar3,puVar1);
    uStack_e8 = uRam000000018085cdcc;
    FUN_1806c6410(puRam000000018085cdb8,auStack_c0,0,uVar3);
    if (0xf < uStack_78) {
      func_0x000180745cac(CONCAT71(uStack_8f,uStack_90));
    }
    uStack_78 = 0xf;
    uStack_80 = 0;
    uStack_90 = 0;
    if (0xf < uStack_58) {
      func_0x000180745cac(CONCAT71(uStack_6f,uStack_70));
    }
    uStack_58 = 0xf;
    uStack_60 = 0;
    uStack_70 = 0;
    if (0xf < uStack_98) {
      func_0x000180745cac(CONCAT71(uStack_af,uStack_b0));
    }
    uVar6 = (int)puVar4 + 1;
    puVar4 = (undefined8 *)(ulonglong)uVar6;
    ppuVar5 = ppuVar5 + 1;
  } while (uVar6 < 7);
  FUN_1806e5a50(FUN_1806d42f0);
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_108);
  return;
}

