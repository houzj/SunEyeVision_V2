
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806c8bf0(longlong *param_1,longlong param_2,int param_3)

{
  undefined8 uVar1;
  undefined1 *puVar2;
  undefined1 auStack_d8 [32];
  undefined1 *puStack_b8;
  undefined4 uStack_a8;
  undefined8 uStack_a0;
  undefined1 uStack_98;
  undefined7 uStack_97;
  undefined8 uStack_88;
  ulonglong uStack_80;
  undefined1 uStack_78;
  undefined7 uStack_77;
  undefined8 uStack_68;
  ulonglong uStack_60;
  undefined8 auStack_58 [3];
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_a0 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  uStack_a8 = 0;
  uStack_80 = 0xf;
  uStack_88 = 0;
  uStack_98 = 0;
  uVar1 = *(undefined8 *)(*(longlong *)(param_2 + 0x38) + 8 + (longlong)param_3 * 8);
  if (*(longlong *)(*param_1 + 8) == 0) {
    uVar1 = FUN_1805fb7b0(auStack_58,&UNK_180765ce8,uVar1);
    puVar2 = (undefined1 *)FUN_180583260(&uStack_78,uVar1,&UNK_180765cf8);
    if (&uStack_98 != puVar2) {
      if (0xf < uStack_80) {
        func_0x000180745cac(CONCAT71(uStack_97,uStack_98));
      }
      uStack_80 = 0xf;
      uStack_88 = 0;
      uStack_98 = 0;
      FUN_180581c90(&uStack_98,puVar2);
    }
    if (0xf < uStack_60) {
      func_0x000180745cac(CONCAT71(uStack_77,uStack_78));
    }
  }
  else {
    uVar1 = FUN_1805fb7b0(auStack_58,&UNK_180765ce8,uVar1);
    puVar2 = (undefined1 *)FUN_180583260(&uStack_78,uVar1,&UNK_180765d10);
    if (&uStack_98 != puVar2) {
      if (0xf < uStack_80) {
        func_0x000180745cac(CONCAT71(uStack_97,uStack_98));
      }
      uStack_80 = 0xf;
      uStack_88 = 0;
      uStack_98 = 0;
      FUN_180581c90(&uStack_98,puVar2);
    }
    if (0xf < uStack_60) {
      func_0x000180745cac(CONCAT71(uStack_77,uStack_78));
    }
  }
  uStack_60 = 0xf;
  uStack_68 = 0;
  uStack_78 = 0;
  if (0xf < uStack_40) {
    func_0x000180745cac(auStack_58[0]);
  }
  puStack_b8 = &uStack_98;
  FUN_1806c8710(param_1,*(undefined8 *)(param_2 + 0x18),param_2,9);
  if (0xf < uStack_80) {
    func_0x000180745cac(CONCAT71(uStack_97,uStack_98));
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_d8);
  return;
}

