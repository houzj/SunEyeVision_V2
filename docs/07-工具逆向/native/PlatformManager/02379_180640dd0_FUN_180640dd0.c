
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180640dd0(longlong param_1)

{
  undefined1 auStack_d8 [32];
  undefined1 uStack_b8;
  undefined7 uStack_b7;
  undefined8 uStack_a8;
  ulonglong uStack_a0;
  undefined8 uStack_98;
  undefined1 *puStack_90;
  undefined *apuStack_88 [3];
  undefined1 auStack_70 [16];
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined *apuStack_50 [3];
  undefined1 auStack_38 [32];
  ulonglong uStack_18;
  
  uStack_98 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  if (*(longlong *)(param_1 + 0x20) == 0) {
    uStack_a0 = 0xf;
    uStack_a8 = 0;
    uStack_b8 = 0;
    FUN_180577de0(&uStack_b8,&UNK_1807e3e80,0x2e);
    puStack_90 = &uStack_b8;
    __0exception_std__QEAA_XZ(apuStack_50);
    apuStack_50[0] = &UNK_1807e4a18;
    FUN_180581460(auStack_38,&uStack_b8);
    if (0xf < uStack_a0) {
      __3_YAXPEAX_Z(CONCAT71(uStack_b7,uStack_b8));
    }
    uStack_a0 = 0xf;
    uStack_a8 = 0;
    uStack_b8 = 0;
    __0exception_std__QEAA_AEBV01__Z(apuStack_88,apuStack_50);
    apuStack_88[0] = &UNK_1807e4a18;
    uStack_58 = 0xf;
    uStack_60 = 0;
    auStack_70[0] = 0;
    FUN_180577f30(auStack_70,auStack_38,0,0xffffffffffffffff);
    func_0x0001807464e2(apuStack_88,&UNK_18084e428);
  }
  FUN_180640c10();
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_d8);
  return;
}

