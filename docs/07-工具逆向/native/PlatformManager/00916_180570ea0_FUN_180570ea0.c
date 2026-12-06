
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180570ea0(void)

{
  undefined8 uVar1;
  longlong lVar2;
  undefined1 auStack_78 [32];
  undefined1 uStack_58;
  undefined1 auStack_57 [15];
  undefined *puStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  undefined8 auStack_30 [3];
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  puStack_48 = &UNK_1807c90ad;
  uStack_40 = 0;
  lVar2 = FUN_1806e5ae0(&puStack_48,auStack_30);
  if (lVar2 != 0x1808521c8) {
    if (0xf < uRam00000001808521e0) {
      uVar1 = CONCAT71(uRam00000001808521c9,uRam00000001808521c8);
      func_0x000180578340(&uStack_58);
      func_0x000180571040(&uStack_58,0x1808521c8);
      func_0x000180578340(&uStack_58);
      func_0x000180745cac(uVar1);
    }
    uRam00000001808521e0 = 0xf;
    uRam00000001808521d8 = 0;
    uRam00000001808521c8 = 0;
    func_0x000180578340(&uStack_58);
    func_0x000180578340(auStack_57);
    FUN_180581c90(0x1808521c8,lVar2);
  }
  if (0xf < uStack_18) {
    func_0x000180578340(&uStack_58);
    func_0x000180571040(&uStack_58,auStack_30);
    func_0x000180578340(auStack_57);
    func_0x000180745cac(auStack_30[0]);
  }
  FUN_180745c88(FUN_18075fdb0);
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

