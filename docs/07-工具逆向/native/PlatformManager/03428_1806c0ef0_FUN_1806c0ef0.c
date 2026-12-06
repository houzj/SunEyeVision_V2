
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806c0ef0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
                  longlong param_5)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined1 auStack_e8 [32];
  undefined8 uStack_c8;
  undefined1 uStack_b8;
  undefined7 uStack_b7;
  undefined8 uStack_a8;
  ulonglong uStack_a0;
  undefined1 uStack_98;
  undefined7 uStack_97;
  undefined8 uStack_88;
  ulonglong uStack_80;
  undefined8 uStack_78;
  longlong lStack_70;
  undefined8 auStack_68 [3];
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_c8 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  lVar1 = FUN_1806c0a90(*(undefined8 *)(param_1 + 8),0);
  uVar2 = FUN_1806f60f0(param_4,auStack_68);
  func_0x0001806f60b0(lVar1,uVar2);
  if (0xf < uStack_50) {
    func_0x000180745cac(auStack_68[0]);
  }
  *(longlong *)(param_5 + 0x20) = lVar1;
  if (0 < *(int *)(lVar1 + 0x38)) {
    uStack_a0 = 0xf;
    uStack_a8 = 0;
    uStack_b8 = 0;
    FUN_180577f30(&uStack_b8,param_2,0,0xffffffffffffffff);
    uStack_80 = 0xf;
    uStack_88 = 0;
    uStack_98 = 0;
    FUN_180577f30(&uStack_98,param_3,0,0xffffffffffffffff);
    uStack_78 = param_4;
    lStack_70 = lVar1;
    FUN_1806e4190(param_1 + 0x18,&uStack_b8);
    if (0xf < uStack_80) {
      func_0x000180745cac(CONCAT71(uStack_97,uStack_98));
    }
    uStack_80 = 0xf;
    uStack_88 = 0;
    uStack_98 = 0;
    if (0xf < uStack_a0) {
      func_0x000180745cac(CONCAT71(uStack_b7,uStack_b8));
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_e8);
  return;
}

