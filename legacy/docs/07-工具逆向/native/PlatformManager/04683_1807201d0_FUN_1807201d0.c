
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1807201d0(longlong param_1,undefined8 param_2)

{
  int iVar1;
  undefined8 uVar2;
  undefined1 auStack_b8 [32];
  undefined8 uStack_98;
  undefined1 uStack_90;
  undefined7 uStack_8f;
  undefined8 uStack_80;
  ulonglong uStack_78;
  undefined1 uStack_70;
  undefined7 uStack_6f;
  undefined8 uStack_60;
  ulonglong uStack_58;
  undefined1 uStack_50;
  undefined7 uStack_4f;
  undefined8 uStack_40;
  ulonglong uStack_38;
  undefined8 auStack_30 [3];
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_98 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  iVar1 = FUN_1805b2b90(param_1 + 0x30);
  if (iVar1 == 0) {
    FUN_180729cb0(param_1 + 0x28);
  }
  else {
    uVar2 = FUN_1805fb7b0(auStack_30,&UNK_180770908,param_2);
    uVar2 = FUN_180583260(&uStack_70,uVar2,&UNK_1807708f8);
    uVar2 = FUN_1806c0350(&uStack_90,uVar2,param_1 + 0x30);
    uVar2 = FUN_180583260(&uStack_50,uVar2,&UNK_180765bd0);
    FUN_180726130(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar2);
    if (0xf < uStack_38) {
      func_0x000180745cac(CONCAT71(uStack_4f,uStack_50));
    }
    uStack_38 = 0xf;
    uStack_40 = 0;
    uStack_50 = 0;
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
    if (0xf < uStack_18) {
      func_0x000180745cac(auStack_30[0]);
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_b8);
  return;
}

