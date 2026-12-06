
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180640f00(longlong param_1)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  undefined1 auStack_f8 [32];
  undefined8 uStack_d8;
  undefined8 *puStack_d0;
  undefined1 auStack_c8 [32];
  undefined *apuStack_a8 [3];
  undefined1 auStack_90 [16];
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined *apuStack_70 [3];
  undefined1 auStack_58 [32];
  undefined1 auStack_38 [32];
  ulonglong uStack_18;
  
  uStack_d8 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  if (*(longlong *)(param_1 + 8) == 0) {
    uVar1 = FUN_18063cf50(auStack_38,param_1 + 0x10);
    puVar2 = (undefined8 *)FUN_180596dd0(auStack_c8,&UNK_1807e3e28,uVar1);
    puStack_d0 = puVar2;
    __0exception_std__QEAA_XZ(apuStack_70);
    apuStack_70[0] = &UNK_1807e4a18;
    FUN_180581460(auStack_58,puVar2);
    if (0xf < (ulonglong)puVar2[3]) {
      __3_YAXPEAX_Z(*puVar2);
    }
    puVar2[3] = 0xf;
    puVar2[2] = 0;
    *(undefined1 *)puVar2 = 0;
    __0exception_std__QEAA_AEBV01__Z(apuStack_a8,apuStack_70);
    apuStack_a8[0] = &UNK_1807e4a18;
    uStack_78 = 0xf;
    uStack_80 = 0;
    auStack_90[0] = 0;
    FUN_180577f30(auStack_90,auStack_58,0,0xffffffffffffffff);
    func_0x0001807464e2(apuStack_a8,&UNK_18084e428);
  }
  FUN_18063cd00();
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_f8);
  return;
}

