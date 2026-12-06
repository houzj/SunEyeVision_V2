
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806419a0(longlong param_1,undefined8 param_2,longlong param_3)

{
  undefined **ppuVar1;
  undefined1 auStack_118 [32];
  undefined *apuStack_f8 [2];
  undefined8 uStack_e8;
  ulonglong uStack_e0;
  code *pcStack_d8;
  longlong lStack_d0;
  undefined **ppuStack_c8;
  longlong lStack_c0;
  undefined **ppuStack_b8;
  undefined8 uStack_b0;
  undefined *apuStack_a8 [3];
  undefined1 auStack_90 [16];
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined *apuStack_70 [3];
  undefined1 auStack_58 [32];
  ulonglong uStack_38;
  
  uStack_b0 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_118;
  lStack_c0 = param_1;
  FUN_1806457c0();
  *(undefined8 *)(param_1 + 0x50) = 0;
  *(undefined8 *)(param_1 + 0x58) = 0;
  *(undefined8 *)(param_1 + 0x60) = 0;
  *(undefined8 *)(param_1 + 0x80) = 0;
  if (param_3 - 1U < 1000) {
    for (; param_3 != 0; param_3 = param_3 + -1) {
      if (*(longlong *)(param_1 + 0x58) == *(longlong *)(param_1 + 0x60)) {
        FUN_1806488f0(param_1 + 0x50);
      }
      ppuVar1 = *(undefined ***)(param_1 + 0x58);
      ppuStack_c8 = ppuVar1;
      ppuStack_b8 = ppuVar1;
      if (ppuVar1 != (undefined **)0x0) {
        __0_Pad_std__QEAA_XZ(apuStack_f8);
        apuStack_f8[0] = &UNK_1807e47f8;
        pcStack_d8 = FUN_1806420e0;
        lStack_d0 = param_1;
        __Launch__Pad_std__QEAAXPEAU_Thrd_imp_t___Z(apuStack_f8,ppuVar1);
        __1_Pad_std__QEAA_XZ(apuStack_f8);
      }
      *(longlong *)(param_1 + 0x58) = *(longlong *)(param_1 + 0x58) + 0x10;
    }
  }
  else {
    uStack_e0 = 0xf;
    uStack_e8 = 0;
    apuStack_f8[0] = (undefined *)((ulonglong)apuStack_f8[0] & 0xffffffffffffff00);
    FUN_180577de0(apuStack_f8,&UNK_1807e3f10,0x46);
    ppuStack_c8 = apuStack_f8;
    __0exception_std__QEAA_XZ(apuStack_70);
    apuStack_70[0] = &UNK_1807e4a18;
    FUN_180581460(auStack_58,apuStack_f8);
    if (0xf < uStack_e0) {
      __3_YAXPEAX_Z(apuStack_f8[0]);
    }
    uStack_e0 = 0xf;
    uStack_e8 = 0;
    apuStack_f8[0] = (undefined *)((ulonglong)apuStack_f8[0] & 0xffffffffffffff00);
    __0exception_std__QEAA_AEBV01__Z(apuStack_a8,apuStack_70);
    apuStack_a8[0] = &UNK_1807e4a18;
    uStack_78 = 0xf;
    uStack_80 = 0;
    auStack_90[0] = 0;
    FUN_180577f30(auStack_90,auStack_58,0,0xffffffffffffffff);
    func_0x0001807464e2(apuStack_a8,&UNK_18084e428);
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_118);
  return;
}

